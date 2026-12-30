using System.Collections.Generic;
using System.Linq;
using DatabaseMigration.v1.Enums;
using DatabaseMigration.v1.Serializable;

namespace DatabaseMigration.v1
{
    public partial class DatabaseUpgrader
    {
		partial void Migrate_7_8()
		{
            GameDiagnostics.Trace.LogWarning("Database migration: v1.7 -> v1.8");

            var marketExclusions = new HashSet<int>();
            var ruinsExclusions = new HashSet<int>();

            foreach (var satellite in Content.SatelliteList)
                CollectExclusions(satellite, marketExclusions, ruinsExclusions);

            if (Content.DatabaseSettings == null || !Content.DatabaseSettings.UnloadOriginalDatabase)
                CollectInheritedExclusions(marketExclusions, ruinsExclusions);

            UpsertSettings(ItemType.BlackMarketSettings, marketExclusions);
            UpsertSettings(ItemType.RuinsSettings, ruinsExclusions);

            foreach (var ship in Content.ShipList)
                AddDefaultMountPoints(ship);

            foreach (var ship in Content.ShipList)
                SetMobility(ship);

            foreach (var build in Content.ShipBuildList)
                ConvertSatelliteBuilds(build);

            foreach (var ammunition in Content.AmmunitionList)
                MoveWeightToInertia(ammunition);

            foreach (var fleet in Content.FleetList)
                ConvertFleet(fleet);
		}

        // Ship.Mobility and Features.TeleportImmunity replace the rules that used ShipType and
        // the combat prefab. A starbase spun at 10 deg/s on a fixed position. A combat prefab
        // replaces the model image with the same name, and five of them lock the body. Outposts
        // and turrets need no rule here: the game builds them Static whatever their hull.
        private static void SetMobility(ShipSerializable ship)
        {
            if (ship.Disabled) return;

            if (ship.ShipType == ShipType.Starbase || ship.ShipType == ShipType.Special)
            {
                ship.Features ??= new ShipFeaturesSerializable();
                ship.Features.TeleportImmunity = true;
            }

            if (ship.Mobility != null && ship.Mobility.Type != ShipMobilityType.Mobile) return;

            var type = ship.ShipType == ShipType.Starbase ? ShipMobilityType.Spinning : PrefabMobility(ship.ModelImage);
            if (type != ShipMobilityType.Mobile)
                ship.Mobility = new ShipMobilitySerializable { Type = type, RotationSpeed = StarbaseRotationSpeed };
        }

        private static ShipMobilityType PrefabMobility(string modelImage)
        {
            switch (modelImage?.ToLowerInvariant())
            {
                case "hive":
                case "outpost1":
                case "turret_platform_1":
                    return ShipMobilityType.Static;
                case "starbase":
                case "starbase_red":
                    return ShipMobilityType.Anchored;
                default:
                    return ShipMobilityType.Mobile;
            }
        }

        private const float StarbaseRotationSpeed = 10f;

        // Factions, NoRandomShips and SpecificShips become a node tree that the fleet factory
        // evaluates the same way: random common ships of the factions, suitable for the level,
        // plus the specific ships, all shuffled together.
        private static void ConvertFleet(FleetSerializable fleet)
        {
            if (fleet.Root != null && fleet.Root.Type != FleetNodeType.Empty) return;

            var builds = fleet.SpecificShips ?? new int[0];
            var specificShips = new FleetNodeSerializable { Type = FleetNodeType.SpecificShips, Builds = builds };

            if (fleet.NoRandomShips)
            {
                specificShips.Shuffle = true;
                fleet.Root = specificShips;
            }
            else
            {
                var randomShips = new FleetNodeSerializable
                {
                    Type = FleetNodeType.RandomShips,
                    Requirement = new BuildRequirementSerializable
                    {
                        Type = BuildRequirementType.All,
                        Requirements = new[]
                        {
                            new BuildRequirementSerializable { Type = BuildRequirementType.Faction, Factions = fleet.Factions },
                            new BuildRequirementSerializable { Type = BuildRequirementType.ShipType, ShipType = ShipType.Common },
                            new BuildRequirementSerializable { Type = BuildRequirementType.ShipRarity, Rarity = ShipRarity.Normal },
                            new BuildRequirementSerializable { Type = BuildRequirementType.SuitableForLevel },
                        }
                    }
                };

                // RandomShips shuffles its own ships, so it needs no group without specific ships.
                fleet.Root = builds.Length == 0 ? randomShips : new FleetNodeSerializable
                {
                    Type = FleetNodeType.Group,
                    Shuffle = true,
                    Nodes = new[] { randomShips, specificShips },
                };
            }

            fleet.Factions = null;
            fleet.NoRandomShips = false;
            fleet.SpecificShips = null;
        }

        // Body.Weight moved to the controller as Inertia. Only homing and rocket bullets
        // (turn rate and acceleration) and harpoons (hook mass) read it.
        private static void MoveWeightToInertia(AmmunitionSerializable ammunition)
        {
            if (ammunition.Body == null || ammunition.Controller == null) return;

            var type = ammunition.Controller.Type;
            if (type == BulletControllerType.Homing || type == BulletControllerType.Rocket || type == BulletControllerType.Harpoon)
                ammunition.Controller.Inertia = ammunition.Body.Weight;

            ammunition.Body.Weight = 0;
        }

        // A 1.7 mod cannot ship the new settings records, so the migration always
        // writes them: the mod's own exclusions plus, for a partial mod, the
        // exclusions the built-in satellites had under the old rules.
        private static void CollectExclusions(SatelliteSerializable satellite, HashSet<int> market, HashSet<int> ruins)
        {
            if (satellite.Disabled) return;

            if (satellite.SizeClass == SizeClass.Titan)
            {
                market.Add(satellite.Id);
                ruins.Add(satellite.Id);
            }
            else if (satellite.NotAvailableInBlackMarket)
            {
                market.Add(satellite.Id);
            }
        }

        private void CollectInheritedExclusions(HashSet<int> market, HashSet<int> ruins)
        {
            if (DatabaseMigration.MigrationResources.Serializer == null)
                throw new System.InvalidOperationException("MigrationResources.Serializer is not set, cannot read the built-in catalog");

            var overridden = new HashSet<int>(Content.SatelliteList.Select(item => item.Id));

            foreach (var satellite in BuiltinContent.SatelliteList)
            {
                if (overridden.Contains(satellite.Id)) continue;
                CollectExclusions(satellite, market, ruins);
            }
        }

        private Storage.DatabaseContent BuiltinContent => _builtinContent ??= new Storage.DatabaseContent(
            DatabaseMigration.MigrationResources.Serializer,
            DatabaseMigration.MigrationResources.GetStorage("Database"));

        private Storage.DatabaseContent _builtinContent;

        // Satellite mount points replace the fixed left and right satellite slots. Every
        // ship except a starbase gets the two legacy slots. Main's legacy combat uses only
        // the index, and the new simulator uses the position and the arc. Position
        // (-0.75, +-1.5) * (ship scale + satellite scale) / 2 is close to the legacy position
        // (-0.5 * ship scale, +-(0.5 * ship scale + 1.5 * satellite scale)). The arc is
        // centered on the slot direction (about +-117 degrees), so a limit of 127 degrees
        // keeps the legacy forward edge at -10 degrees and widens the rear edge.
        private static void AddDefaultMountPoints(ShipSerializable ship)
        {
            if (ship.Disabled || ship.ShipType == ShipType.Starbase) return;
            if (ship.Satellites != null && ship.Satellites.Length > 0) return;

            // A hull without a size class (drones) keeps the satellites it could fit before.
            var maxSizeClass = ship.SizeClass == SizeClass.Undefined ? SizeClass.Frigate : ship.SizeClass;

            ship.Satellites = new[]
            {
                CreateMountPoint(1, maxSizeClass),
                CreateMountPoint(-1, maxSizeClass),
            };
        }

        private static SatelliteMountPointSerializable CreateMountPoint(float side, SizeClass maxSizeClass)
        {
            return new SatelliteMountPointSerializable
            {
                Position = new GameDatabase.Model.Vector2Data(DefaultMountPointX, side * DefaultMountPointY),
                Direction = 0,
                RotationLimit = DefaultRotationLimit,
                MinSizeClass = SizeClass.Undefined,
                MaxSizeClass = maxSizeClass,
            };
        }

        // The left build becomes index 0 and the right build index 1. A reference list
        // cannot hold an empty slot or a missing build (the loader throws), so empty slots
        // and builds that are missing or disabled are dropped. A lone right build moves to
        // index 0.
        private void ConvertSatelliteBuilds(ShipBuildSerializable build)
        {
            if (build.Satellites != null && build.Satellites.Length > 0) return;

            var satellites = new List<int>();
            foreach (var id in new[] { build.LeftSatelliteBuild, build.RightSatelliteBuild })
            {
                if (id <= 0) continue;
                if (SatelliteBuildExists(id))
                    satellites.Add(id);
                else
                    GameDiagnostics.Trace.LogWarning($"Database migration: ship build {build.Id} refers to missing satellite build {id}, removed");
            }

            build.Satellites = satellites.ToArray();
            build.LeftSatelliteBuild = 0;
            build.RightSatelliteBuild = 0;
        }

        private bool SatelliteBuildExists(int id)
        {
            var own = Content.SatelliteBuildList.FirstOrDefault(item => item.Id == id);
            if (own != null) return !own.Disabled;
            if (Content.DatabaseSettings != null && Content.DatabaseSettings.UnloadOriginalDatabase) return false;
            return BuiltinContent.SatelliteBuildList.Any(item => item.Id == id && !item.Disabled);
        }

        private const float DefaultMountPointX = -0.75f;
        private const float DefaultMountPointY = 1.5f;
        private const float DefaultRotationLimit = 127f;

        private void UpsertSettings(ItemType type, IEnumerable<int> satellites)
        {
            var ids = string.Join(",", satellites.OrderBy(item => item));
            var json = "{\"ItemType\":" + (int)type + ",\"ExcludedSatellites\":[" + ids + "]}";
            Content.LoadJson(type + ".json", json);
        }
    }
}

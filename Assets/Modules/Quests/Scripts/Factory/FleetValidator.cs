using System.Collections.Generic;
using System.Linq;
using GameDatabase;
using GameDatabase.DataModel;
using GameDatabase.Enums;
using GameDatabase.Query;

namespace Domain.Quests
{
    // Static checks of the fleet node trees. The game logs the results for editable databases.
    public class FleetValidator
    {
        public FleetValidator(IDatabase database)
        {
            _database = database;
            _pool = ShipBuildQuery.EnemyShips(database).All.ToList();
        }

        public IEnumerable<string> Validate()
        {
            foreach (var fleet in _database.FleetList)
            {
                var loop = FindImportLoop(fleet);
                if (loop != null)
                    yield return $"fleet {fleet.Id.Value}: import loop " + string.Join(" -> ", loop.Select(item => item.Id.Value));

                foreach (var shipType in UnmatchedShipTypes(fleet.Root))
                    yield return $"fleet {fleet.Id.Value}: requirement ShipType {shipType} never matches, random ships are Common or Flagship";

                if (!CanProduceShips(fleet.Root, new HashSet<Fleet> { fleet }))
                    yield return $"fleet {fleet.Id.Value}: produces no ships";
            }
        }

        // The fleets on a path from the fleet back to itself, or null.
        private static List<Fleet> FindImportLoop(Fleet fleet)
        {
            var path = new List<Fleet> { fleet };
            var visited = new HashSet<Fleet>();
            return Search(fleet) ? path : null;

            bool Search(Fleet current)
            {
                foreach (var imported in Imports(current.Root))
                {
                    if (imported == fleet)
                    {
                        path.Add(fleet);
                        return true;
                    }

                    if (!visited.Add(imported)) continue;

                    path.Add(imported);
                    if (Search(imported)) return true;
                    path.RemoveAt(path.Count - 1);
                }

                return false;
            }
        }

        // The fleets that Fleet nodes import directly, without the nodes of the imported fleets.
        private static IEnumerable<Fleet> Imports(FleetNode node)
        {
            switch (node)
            {
                case FleetNode_Group group:
                    return group.Nodes.SelectMany(Imports);
                case FleetNode_Fleet fleet when fleet.Fleet != null:
                    return Enumerable.Repeat(fleet.Fleet, 1);
                default:
                    return Enumerable.Empty<Fleet>();
            }
        }

        private static IEnumerable<ShipType> UnmatchedShipTypes(FleetNode node)
        {
            switch (node)
            {
                case FleetNode_Group group:
                    return group.Nodes.SelectMany(UnmatchedShipTypes);
                case FleetNode_RandomShips randomShips:
                    return UnmatchedShipTypes(randomShips.Requirement);
                default:
                    return Enumerable.Empty<ShipType>();
            }
        }

        private static IEnumerable<ShipType> UnmatchedShipTypes(BuildRequirement requirement)
        {
            switch (requirement)
            {
                case BuildRequirement_Any any:
                    return any.Requirements.SelectMany(UnmatchedShipTypes);
                case BuildRequirement_All all:
                    return all.Requirements.SelectMany(UnmatchedShipTypes);
                case BuildRequirement_None none:
                    return none.Requirements.SelectMany(UnmatchedShipTypes);
                case BuildRequirement_ShipType shipType when shipType.ShipType != ShipType.Common && shipType.ShipType != ShipType.Flagship:
                    return Enumerable.Repeat(shipType.ShipType, 1);
                default:
                    return Enumerable.Empty<ShipType>();
            }
        }

        // False when no level and no star faction lets the node add a ship. Amount is not checked.
        private bool CanProduceShips(FleetNode node, HashSet<Fleet> visited)
        {
            switch (node)
            {
                case FleetNode_Group group:
                    return group.Nodes.Any(item => CanProduceShips(item, visited));
                case FleetNode_RandomShips randomShips:
                    return _pool.Any(build => Match(randomShips.Requirement, build) != false);
                case FleetNode_SpecificShips specificShips:
                    return specificShips.Builds.Count > 0;
                case FleetNode_Fleet fleet:
                    return fleet.Fleet != null && visited.Add(fleet.Fleet) && CanProduceShips(fleet.Fleet.Root, visited);
                default:
                    return false;
            }
        }

        // True or false when the result does not depend on the level or the star faction, null when it does.
        private static bool? Match(BuildRequirement requirement, ShipBuild build)
        {
            switch (requirement)
            {
                case BuildRequirement_Any any:
                    return Or(any.Requirements.Select(item => Match(item, build)));
                case BuildRequirement_All all:
                    return !Or(all.Requirements.Select(item => !Match(item, build)));
                case BuildRequirement_None none:
                    return !Or(none.Requirements.Select(item => Match(item, build)));
                case BuildRequirement_Faction faction:
                    return MatchFaction(faction.Factions, build.Faction);
                case BuildRequirement_ShipType shipType:
                    return build.Ship.ShipType == shipType.ShipType;
                case BuildRequirement_ShipRarity rarity:
                    return build.Ship.ShipRarity == rarity.Rarity;
                case BuildRequirement_SuitableForLevel:
                    return null;
                default:
                    return true;
            }
        }

        private static bool? Or(IEnumerable<bool?> values)
        {
            bool? result = false;
            foreach (var value in values)
            {
                if (value == true) return true;
                if (value == null) result = null;
            }

            return result;
        }

        // The same cases as FactionFilter.IsSuitableForFleet.
        private static bool? MatchFaction(RequiredFactions factions, Faction faction)
        {
            var inList = factions.List.Contains(faction);
            switch (factions.Type)
            {
                case FactionFilterType.ListOnly:
                    return inList;
                case FactionFilterType.AllButList:
                    return !inList;
                case FactionFilterType.StarOwnersAndList:
                    return inList ? true : null;
                case FactionFilterType.AllAvailable:
                    return inList || faction.NoWanderingShips ? false : null;
                default:
                    return null;
            }
        }

        private readonly IDatabase _database;
        private readonly List<ShipBuild> _pool;
    }
}

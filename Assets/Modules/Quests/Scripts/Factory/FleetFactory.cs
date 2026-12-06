using System;
using System.Collections.Generic;
using System.Linq;
using CodeWriter.ExpressionParser;
using GameDatabase;
using GameDatabase.DataModel;
using GameDatabase.Query;

namespace Domain.Quests
{
    public readonly struct QuestEnemyShip
    {
        public QuestEnemyShip(ShipBuild build, int level)
        {
            Build = build;
            Level = level;
        }

        public readonly ShipBuild Build;
        public readonly int Level;
    }

    public struct QuestEnemyData
    {
        public IReadOnlyList<QuestEnemyShip> EnemyFleet;
        public CombatRules Rules;
        public int StarLevel;
        public int EnemyLevel;
        public int Seed;
        public QuestBattleContext Quest;
    }

    public class FleetFactory
    {
        // A Fleet node may import a fleet that imports it back. The validator reports the loop, this limit stops it.
        public const int MaxImportDepth = 16;

        private readonly IDatabase _database;

        public FleetFactory(IDatabase database)
        {
            _database = database;
        }

        public QuestEnemyData CreateCombatPlan(Fleet enemy, QuestInfo questInfo, IRequirementCache requirementCache)
        {
            var enemyLevel = Math.Max(0, questInfo.Level + enemy.LevelBonus);

            return new QuestEnemyData
            {
                EnemyFleet = CreateFleet(enemy, questInfo),
                Rules = enemy.CombatRules,
                StarLevel = questInfo.Level,
                EnemyLevel = enemyLevel,
                Seed = questInfo.Seed,
                Quest = new QuestBattleContext(questInfo, requirementCache)
            };
        }

        private IReadOnlyList<QuestEnemyShip> CreateFleet(Fleet enemy, QuestInfo questInfo)
        {
            var random = new Random(questInfo.Seed);
            var ships = new List<QuestEnemyShip>();

            // RANDOM and RANDOM_INT in Amount draw from the quest seed.
            using (RandomSourceScope.Begin(new SystemRandomSource(random)))
                AddShips(enemy.Root, questInfo.Level + enemy.LevelBonus, 0, questInfo.Faction, random, ships);

            return ships;
        }

        // Nodes run depth-first, in list order. The level is the sum of the bonuses on the path; a ship gets it clamped at 0.
        private void AddShips(FleetNode node, int level, int depth, Faction starFaction, Random random, List<QuestEnemyShip> ships)
        {
            level += node.LevelBonus;
            var shipLevel = Math.Max(0, level);
            var first = ships.Count;

            switch (node)
            {
                case FleetNode_Group group:
                    foreach (var child in group.Nodes)
                        AddShips(child, level, depth, starFaction, random, ships);
                    if (group.Shuffle)
                        Shuffle(ships, first, random);
                    break;

                case FleetNode_RandomShips randomShips:
                    var amount = randomShips.Amount(shipLevel);
                    var pool = ShipBuildQuery.EnemyShips(_database).Where(CreateFilter(randomShips.Requirement, shipLevel, starFaction));
                    var selected = randomShips.Unique ? pool.SelectUniqueRandom(amount, random) : pool.SelectRandom(amount, random);
                    foreach (var build in selected.All)
                        ships.Add(new QuestEnemyShip(build, shipLevel));
                    // The picks come in pool order, with repeats next to each other.
                    Shuffle(ships, first, random);
                    break;

                case FleetNode_SpecificShips specificShips:
                    foreach (var build in specificShips.Builds)
                        ships.Add(new QuestEnemyShip(build, shipLevel));
                    if (specificShips.Shuffle)
                        Shuffle(ships, first, random);
                    break;

                case FleetNode_Fleet fleet:
                    if (fleet.Fleet == null) break;
                    if (depth >= MaxImportDepth)
                    {
                        GameDiagnostics.Trace.LogError($"FleetFactory: fleet imports nested deeper than {MaxImportDepth}, fleet {fleet.Fleet.Id} skipped");
                        break;
                    }

                    // Only the root of the imported fleet counts, not its LevelBonus or CombatRules.
                    AddShips(fleet.Fleet.Root, level, depth + 1, starFaction, random, ships);
                    break;
            }
        }

        private Func<ShipBuild, bool> CreateFilter(BuildRequirement requirement, int level, Faction starFaction)
        {
            switch (requirement)
            {
                case BuildRequirement_Any any:
                    var anyOf = CreateFilters(any.Requirements, level, starFaction);
                    return build => anyOf.Any(filter => filter(build));
                case BuildRequirement_All all:
                    var allOf = CreateFilters(all.Requirements, level, starFaction);
                    return build => allOf.All(filter => filter(build));
                case BuildRequirement_None none:
                    var noneOf = CreateFilters(none.Requirements, level, starFaction);
                    return build => !noneOf.Any(filter => filter(build));
                case BuildRequirement_Faction faction:
                    var factionFilter = new FactionFilter(faction.Factions, level, starFaction);
                    return build => factionFilter.IsSuitableForFleet(build.Faction);
                case BuildRequirement_ShipType shipType:
                    return build => build.Ship.ShipType == shipType.ShipType;
                case BuildRequirement_ShipRarity rarity:
                    return build => build.Ship.ShipRarity == rarity.Rarity;
                case BuildRequirement_SuitableForLevel:
                    return ShipBuildQuery.StarDistanceFilter(_database, level, ShipBuildQuery.FilterMode.SizeAndDifficulty);
                default:
                    return _ => true;
            }
        }

        private Func<ShipBuild, bool>[] CreateFilters(IEnumerable<BuildRequirement> requirements, int level, Faction starFaction) =>
            requirements.Select(item => CreateFilter(item, level, starFaction)).ToArray();

        // Shuffles the ships that a node added, from index first to the end.
        private static void Shuffle(List<QuestEnemyShip> ships, int first, Random random)
        {
            for (var i = ships.Count - 1; i > first; --i)
            {
                var j = random.Next(first, i + 1);
                (ships[i], ships[j]) = (ships[j], ships[i]);
            }
        }
    }
}

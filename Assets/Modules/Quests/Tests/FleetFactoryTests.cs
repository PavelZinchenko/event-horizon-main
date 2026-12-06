using System.Linq;
using Domain.Quests;
using GameDatabase.DataModel;
using GameDatabase.Enums;
using GameDatabase.Model;
using NUnit.Framework;

namespace Quests.Tests
{
    public class FleetFactoryTests
    {
        private const string Ship = @"{ ""ItemType"": ""Ship"", ""Id"": 1, ""ShipType"": ""Common"", ""SizeClass"": ""Frigate"" }";
        private const string Build1 = @"{ ""ItemType"": ""ShipBuild"", ""Id"": 1, ""ShipId"": 1, ""AvailableForEnemy"": true }";
        private const string Build2 = @"{ ""ItemType"": ""ShipBuild"", ""Id"": 2, ""ShipId"": 1, ""AvailableForEnemy"": true }";

        private static QuestEnemyData Create(GameDatabase.Database database, int fleetId, int level, int seed = 1) =>
            new FleetFactory(database).CreateCombatPlan(database.GetFleet(new ItemId<Fleet>(fleetId)), new QuestInfo(0, level, Faction.Empty, seed), null);

        [Test]
        public void LevelIsTheSumOfTheBonusesClampedAtZero()
        {
            var database = QuestTestData.Load(Ship, Build1, @"{ ""ItemType"": ""Fleet"", ""Id"": 1, ""LevelBonus"": 10, ""Root"": {
                ""Type"": ""Group"", ""LevelBonus"": 5, ""Nodes"": [
                    { ""Type"": ""SpecificShips"", ""LevelBonus"": -20, ""Builds"": [1] },
                    { ""Type"": ""SpecificShips"", ""Builds"": [1] } ] } }");

            var data = Create(database, 1, 3);

            Assert.That(data.EnemyFleet.Select(item => item.Level), Is.EqualTo(new[] { 0, 18 }));
            Assert.AreEqual(13, data.EnemyLevel);
        }

        [Test]
        public void ImportedFleetGivesOnlyItsRoot()
        {
            var database = QuestTestData.Load(Ship, Build1,
                @"{ ""ItemType"": ""Fleet"", ""Id"": 1, ""Root"": { ""Type"": ""Fleet"", ""LevelBonus"": 1, ""Fleet"": 2 } }",
                @"{ ""ItemType"": ""Fleet"", ""Id"": 2, ""LevelBonus"": 100, ""Root"": { ""Type"": ""SpecificShips"", ""Builds"": [1] } }");

            var data = Create(database, 1, 10);

            Assert.That(data.EnemyFleet.Select(item => item.Level), Is.EqualTo(new[] { 11 }));
        }

        [Test]
        public void ImportLoopStopsAtTheDepthLimit()
        {
            var database = QuestTestData.Load(Ship, Build1, @"{ ""ItemType"": ""Fleet"", ""Id"": 1, ""Root"": {
                ""Type"": ""Group"", ""Nodes"": [ { ""Type"": ""SpecificShips"", ""Builds"": [1] }, { ""Type"": ""Fleet"", ""Fleet"": 1 } ] } }");

            using var log = new LogCapture();
            var data = Create(database, 1, 10);

            Assert.AreEqual(FleetFactory.MaxImportDepth + 1, data.EnemyFleet.Count);
            Assert.That(log.Errors, Has.Count.EqualTo(1));
            Assert.That(new FleetValidator(database).Validate(), Has.Some.Contains("import loop 1 -> 1"));
        }

        [Test]
        public void UniqueRandomShipsDoNotRepeat()
        {
            var database = QuestTestData.Load(Ship, Build1, Build2,
                @"{ ""ItemType"": ""Fleet"", ""Id"": 1, ""Root"": { ""Type"": ""RandomShips"", ""Amount"": ""5"", ""Unique"": true } }");

            var data = Create(database, 1, 10);

            Assert.That(data.EnemyFleet.Select(item => item.Build.Id.Value), Is.EquivalentTo(new[] { 1, 2 }));
        }

        [Test]
        public void AmountRandomFollowsTheSeed()
        {
            var database = QuestTestData.Load(Ship, Build1,
                @"{ ""ItemType"": ""Fleet"", ""Id"": 1, ""Root"": { ""Type"": ""RandomShips"", ""Amount"": ""RANDOM_INT(1, 100)"" } }");

            for (var seed = 0; seed < 5; ++seed)
                Assert.AreEqual(Create(database, 1, 10, seed).EnemyFleet.Count, Create(database, 1, 10, seed).EnemyFleet.Count);
        }

        [Test]
        public void RequirementFiltersThePool()
        {
            var database = QuestTestData.Load(Ship, Build1,
                @"{ ""ItemType"": ""Fleet"", ""Id"": 1, ""Root"": { ""Type"": ""RandomShips"", ""Amount"": ""3"",
                    ""Requirement"": { ""Type"": ""ShipRarity"", ""Rarity"": ""Rare"" } } }");

            Assert.That(Create(database, 1, 10).EnemyFleet, Is.Empty);
            Assert.That(new FleetValidator(database).Validate(), Has.Some.Contains("produces no ships"));
        }

        [Test]
        public void ValidatorReportsUnmatchedShipType()
        {
            var database = QuestTestData.Load(Ship, Build1,
                @"{ ""ItemType"": ""Fleet"", ""Id"": 1, ""Root"": { ""Type"": ""RandomShips"",
                    ""Requirement"": { ""Type"": ""Any"", ""Requirements"": [ { ""Type"": ""ShipType"", ""ShipType"": ""Starbase"" }, { ""Type"": ""Empty"" } ] } } }");

            var errors = new FleetValidator(database).Validate().ToList();

            Assert.That(errors, Has.Some.Contains("ShipType Starbase never matches"));
            Assert.That(errors, Has.None.Contains("produces no ships"));
        }

        [Test]
        public void MigrationConvertsFactionsAndSpecificShips()
        {
            var database = QuestTestData.Load(7, Ship, Build1,
                @"{ ""ItemType"": ""DatabaseSettings"", ""UnloadOriginalDatabase"": true }",
                @"{ ""ItemType"": ""Fleet"", ""Id"": 1, ""Factions"": { ""Type"": ""ListOnly"" }, ""SpecificShips"": [1] }",
                @"{ ""ItemType"": ""Fleet"", ""Id"": 2, ""NoRandomShips"": true, ""SpecificShips"": [1] }",
                @"{ ""ItemType"": ""Fleet"", ""Id"": 3, ""Factions"": { ""Type"": ""ListOnly"" } }");

            var root = (FleetNode_Group)database.GetFleet(new ItemId<Fleet>(1)).Root;
            Assert.IsTrue(root.Shuffle);
            var random = (FleetNode_RandomShips)root.Nodes[0];
            var all = (BuildRequirement_All)random.Requirement;
            Assert.That(all.Requirements.Select(item => item.Type), Is.EqualTo(new[] {
                BuildRequirementType.Faction, BuildRequirementType.ShipType, BuildRequirementType.ShipRarity, BuildRequirementType.SuitableForLevel }));
            Assert.AreEqual(FactionFilterType.ListOnly, ((BuildRequirement_Faction)all.Requirements[0]).Factions.Type);
            Assert.That(((FleetNode_SpecificShips)root.Nodes[1]).Builds.Select(item => item.Id.Value), Is.EqualTo(new[] { 1 }));

            var specific = (FleetNode_SpecificShips)database.GetFleet(new ItemId<Fleet>(2)).Root;
            Assert.IsTrue(specific.Shuffle);
            Assert.That(specific.Builds.Select(item => item.Id.Value), Is.EqualTo(new[] { 1 }));

            Assert.IsInstanceOf<FleetNode_RandomShips>(database.GetFleet(new ItemId<Fleet>(3)).Root);
        }

        [Test]
        public void BuiltInFleetsAreValid()
        {
            var database = QuestTestData.LoadBuiltIn();
            Assert.That(new FleetValidator(database).Validate(), Is.Empty);

            foreach (var fleet in database.FleetList)
                Assert.That(Create(database, fleet.Id.Value, 30).EnemyFleet, Is.Not.Empty, $"fleet {fleet.Id.Value}");
        }
    }
}

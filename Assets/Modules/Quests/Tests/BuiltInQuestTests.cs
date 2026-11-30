using System.Collections.Generic;
using System.Linq;
using Domain.Quests;
using GameDatabase;
using GameDatabase.DataModel;
using NUnit.Framework;

namespace Quests.Tests
{
    // Builds every quest of the built-in database in the fake world. A build runs the start nodes up to the first
    // node that waits, so these tests also cover the first steps of each graph.
    public class BuiltInQuestTests
    {
        private static GameDatabase.Database _database;

        private static GameDatabase.Database BuiltIn => _database ??= QuestTestData.LoadBuiltIn();

        private static IEnumerable<TestCaseData> Quests() =>
            BuiltIn.QuestList.OrderBy(item => item.Id.Value).Select(item => new TestCaseData(item.Id.Value));

        [Test]
        public void DatabaseHasQuests()
        {
            Assert.That(BuiltIn.QuestList.Count(), Is.GreaterThan(0));
        }

        [TestCaseSource(nameof(Quests))]
        public void BuildsWithoutErrors(int questId)
        {
            var model = BuiltIn.GetQuest(new GameDatabase.Model.ItemId<QuestModel>(questId));
            var world = new QuestTestWorld(BuiltIn);
            world.AddStar(5, level: 10);
            world.CurrentStarId = 5;

            Quest quest;
            using (var log = new LogCapture())
            {
                quest = world.Factory.Create(model, 5);
                Assert.That(log.Errors, Is.Empty);
            }

            Assert.IsNotNull(quest);
            Assert.AreNotEqual(QuestStatus.Error, quest.Status, $"Quest {questId} stopped at node {quest.NodeId}");
        }

        [TestCaseSource(nameof(Quests))]
        public void StartRequirementBuildsWithoutErrors(int questId)
        {
            var model = BuiltIn.GetQuest(new GameDatabase.Model.ItemId<QuestModel>(questId));
            var world = new QuestTestWorld(BuiltIn);

            using var log = new LogCapture();
            var requirement = world.RequirementsFactory.CreateForQuest(model.Requirement, 1);
            requirement.CanStart(0, 1);
            Assert.That(log.Errors, Is.Empty);
        }
    }
}

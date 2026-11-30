using System;
using System.Linq;
using Domain.Quests;
using GameDatabase.DataModel;
using GameDatabase.Model;
using NUnit.Framework;

namespace Quests.Tests
{
    public class QuestManagerTests
    {
        private const int DialogQuest = 1;
        private const int BattleQuest = 2;
        private const int WaitQuest = 3;
        private const int RewardQuest = 4;
        private const int SingletonQuest = 5;

        // Two buttons: accept completes the quest, decline fails it.
        private const string DialogQuestJson = @"{
            ""ItemType"": ""Quest"", ""Id"": 1, ""Name"": ""$Dialog"", ""QuestType"": ""Common"", ""StartCondition"": ""Manual"",
            ""Nodes"": [
                { ""Id"": 1, ""Type"": ""ShowDialog"", ""Message"": ""$Offer"", ""Actions"": [
                    { ""TargetNode"": 2, ""ButtonText"": ""$Accept"" },
                    { ""TargetNode"": 3, ""ButtonText"": ""$Decline"" } ] },
                { ""Id"": 2, ""Type"": ""CompleteQuest"" },
                { ""Id"": 3, ""Type"": ""FailQuest"" } ] }";

        private const string BattleQuestJson = @"{
            ""ItemType"": ""Quest"", ""Id"": 2, ""Name"": ""$Battle"", ""QuestType"": ""Common"", ""StartCondition"": ""Manual"",
            ""Nodes"": [
                { ""Id"": 1, ""Type"": ""AttackOccupants"", ""DefaultTransition"": 2, ""FailureTransition"": 3 },
                { ""Id"": 2, ""Type"": ""CompleteQuest"" },
                { ""Id"": 3, ""Type"": ""FailQuest"" } ] }";

        // Waits until the reputation of the quest region reaches 50.
        private const string WaitQuestJson = @"{
            ""ItemType"": ""Quest"", ""Id"": 3, ""Name"": ""$Wait"", ""QuestType"": ""Common"", ""StartCondition"": ""Manual"",
            ""Nodes"": [
                { ""Id"": 1, ""Type"": ""Condition"", ""Message"": ""$Waiting"", ""Transitions"": [
                    { ""TargetNode"": 2, ""Requirement"": { ""Type"": ""FactionRelations"", ""MinValue"": 50 } } ] },
                { ""Id"": 2, ""Type"": ""CompleteQuest"" } ] }";

        private const string RewardQuestJson = @"{
            ""ItemType"": ""Quest"", ""Id"": 4, ""Name"": ""$Reward"", ""QuestType"": ""Common"", ""StartCondition"": ""Manual"",
            ""Nodes"": [
                { ""Id"": 1, ""Type"": ""ReceiveItem"", ""Loot"": 1, ""DefaultTransition"": 2 },
                { ""Id"": 2, ""Type"": ""CompleteQuest"" } ] }";

        private const string RewardLootJson = @"{
            ""ItemType"": ""Loot"", ""Id"": 1, ""Loot"": { ""Type"": ""Money"", ""MinAmount"": 250, ""MaxAmount"": 250 } }";

        private const string SingletonQuestJson = @"{
            ""ItemType"": ""Quest"", ""Id"": 5, ""Name"": ""$Singleton"", ""QuestType"": ""Singleton"", ""StartCondition"": ""Manual"",
            ""Nodes"": [
                { ""Id"": 1, ""Type"": ""ShowDialog"", ""Message"": ""$Offer"", ""Actions"": [ { ""TargetNode"": 2, ""ButtonText"": ""$Ok"" } ] },
                { ""Id"": 2, ""Type"": ""CompleteQuest"" } ] }";

        private LogCapture _log;
        private QuestTestWorld _world;

        [SetUp]
        public void SetUp()
        {
            _log = new LogCapture();
            var database = QuestTestData.Load(DialogQuestJson, BattleQuestJson, WaitQuestJson, RewardQuestJson,
                RewardLootJson, SingletonQuestJson);
            _world = new QuestTestWorld(database);
            _world.AddStar(5, level: 10);
            _world.CurrentStarId = 5;
            _world.StartSession();
        }

        [TearDown]
        public void TearDown()
        {
            _log.Dispose();
            Assert.That(_log.Errors, Is.Empty, "Errors were logged");
        }

        [Test]
        public void DialogShowsAndAcceptCompletesQuest()
        {
            Start(DialogQuest);

            // Showing the dialog is the action, so the quest waits for a button as InProgress.
            Assert.AreEqual(QuestStatus.InProgress, _world.Quest(DialogQuest).Status);
            Assert.AreEqual("dialog", _world.Processor.OpenScreen);
            CollectionAssert.AreEqual(new[] { "$Accept", "$Decline" }, _world.Processor.OpenDialog.Actions.Select(item => item.Text));

            _world.PressButton("$Accept");
            _world.Frame();

            Assert.IsNull(_world.Quest(DialogQuest));
            CollectionAssert.AreEqual(new[] { $"completed {DialogQuest}" }, _world.Storage.Results);
            Assert.IsTrue(_world.Storage.HasBeenCompleted(DialogQuest));
        }

        [Test]
        public void DeclineFailsQuest()
        {
            Start(DialogQuest);
            _world.PressButton("$Decline");
            _world.Frame();

            Assert.IsNull(_world.Quest(DialogQuest));
            CollectionAssert.AreEqual(new[] { $"failed {DialogQuest}" }, _world.Storage.Results);
        }

        [Test]
        public void BattleResultSelectsBranch([Values] bool victory)
        {
            Start(BattleQuest);

            CollectionAssert.AreEqual(new[] { "attack occupants 5" }, _world.Processor.Calls);

            _world.FinishCombat(victory);
            _world.Frame();

            Assert.IsNull(_world.Quest(BattleQuest));
            CollectionAssert.AreEqual(new[] { (victory ? "completed " : "failed ") + BattleQuest }, _world.Storage.Results);
        }

        [Test]
        public void ConditionWaitsForTimerAfterStateChange()
        {
            Start(WaitQuest);
            Assert.AreEqual(QuestStatus.InProgress, _world.Quest(WaitQuest).Status);

            _world.Stars[5].RegionData.Relations = 50;
            _world.Frame(TimeSpan.TicksPerSecond);
            Assert.IsNotNull(_world.Quest(WaitQuest), "A waiting node sees the change only at the next event");

            _world.Frame(10 * TimeSpan.TicksPerSecond);
            _world.Frame();

            Assert.IsNull(_world.Quest(WaitQuest));
            CollectionAssert.AreEqual(new[] { $"completed {WaitQuest}" }, _world.Storage.Results);
        }

        [Test]
        public void ReceiveItemGivesLoot()
        {
            Start(RewardQuest);
            _world.Frame();

            CollectionAssert.AreEqual(new[] { "money x250" }, _world.Loot.Consumed);
            CollectionAssert.AreEqual(new[] { $"completed {RewardQuest}" }, _world.Storage.Results);
        }

        [Test]
        public void ProgressIsSavedAndRestoredAtTheSameNode()
        {
            Start(DialogQuest);
            var seed = ((Quest)_world.Quest(DialogQuest)).Seed;
            Assert.AreEqual(1, _world.Storage.SavedNode(DialogQuest, 5));

            // A new manager on the same history, as after a reload.
            var reloaded = new QuestTestWorld(_world.Database);
            reloaded.AddStar(5, level: 10);
            reloaded.CurrentStarId = 5;
            foreach (var item in _world.Storage.GetActiveQuests())
                reloaded.Storage.SetQuestProgress(item);

            reloaded.StartSession();
            reloaded.Frame();

            var restored = reloaded.Quest(DialogQuest);
            Assert.IsNotNull(restored);
            Assert.AreEqual(seed, ((Quest)restored).Seed);
            Assert.AreEqual(1, ((Quest)restored).NodeId);
            Assert.AreEqual("dialog $Offer", reloaded.Processor.Calls.Single());
        }

        [Test]
        public void SingletonCannotStartTwice()
        {
            Start(SingletonQuest);
            _world.AddStar(6);
            _world.CurrentStarId = 6;

            using (var log = new LogCapture())
            {
                _world.Manager.StartQuest(Model(SingletonQuest));
                Assert.AreEqual(1, log.Errors.Count, "The refused start is logged");
            }

            Assert.AreEqual(1, _world.Manager.Quests.Count());
        }

        [Test]
        public void AbandonCancelsQuest()
        {
            Start(WaitQuest);

            _world.Manager.AbandonQuest(_world.Quest(WaitQuest));

            Assert.IsNull(_world.Quest(WaitQuest));
            CollectionAssert.AreEqual(new[] { $"cancelled {WaitQuest}" }, _world.Storage.Results);
            Assert.IsFalse(_world.Storage.IsActive(WaitQuest));
        }

        private void Start(int questId)
        {
            _world.Manager.StartQuest(Model(questId));
            _world.Frame();
        }

        private QuestModel Model(int questId) => _world.Database.GetQuest(new ItemId<QuestModel>(questId));
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using Domain.Quests;
using Economy;
using Economy.ItemType;
using GameDatabase;
using GameDatabase.DataModel;
using GameDatabase.Model;
using LootItem = Domain.Quests.LootItem;

namespace Quests.Tests
{
    // A fake game for the quest module: a small star map, an in-memory quest history, a play clock, and recorders for
    // the module's output. The rules here are simplified copies of the application adapters, not the real ones.
    internal sealed class QuestTestWorld : IQuestBuilderContext, IQuestManagerContext, IQuestManagerEventProvider,
        IPlayerDataProvider, IStarMapDataProvider, IGameDataProvider, ICharacterDataProvider, IInventoryDataProvider
    {
        public QuestTestWorld(IDatabase database)
        {
            Database = database;
            Storage = new FakeQuestStorage(this);
            Loot = new FakeLootItemFactory();
            Processor = new RecordingActionProcessor();
            RequirementsFactory = new RequirementsFactory(this);
            Factory = new QuestFactory(database, this);
            Manager = new QuestManager(database, Factory, RequirementsFactory, this);

            ButtonSignal = new QuestEventSignal();
            ButtonSignal.Event += FireQuestEvent;
            ButtonTrigger = new QuestEventSignal.Trigger(ButtonSignal);

            AddStar(0, level: 1);
        }

        public IDatabase Database { get; }
        public FakeQuestStorage Storage { get; }
        public FakeLootItemFactory Loot { get; }
        public RecordingActionProcessor Processor { get; }
        public RequirementsFactory RequirementsFactory { get; }
        public QuestFactory Factory { get; }
        public QuestManager Manager { get; }

        public Dictionary<int, FakeStar> Stars { get; } = new();
        public Dictionary<int, int> CharacterAttitudes { get; } = new();
        public Dictionary<int, int> QuestItems { get; } = new();
        public int CurrentStarId { get; set; }

        public int ActionRequiredEvents { get; private set; }
        public int QuestListEvents { get; private set; }

        public FakeStar AddStar(int id, int level = 1, FakeRegion region = null)
        {
            var star = new FakeStar(id, level, region ?? new FakeRegion(id));
            Stars[id] = star;
            return star;
        }

        // Fires SessionLoaded and SessionCreated, as the session does for a new or a loaded game.
        public void StartSession()
        {
            Manager.Initialize();
            SessionLoaded?.Invoke();
            SessionCreated?.Invoke();
        }

        public void FireQuestEvent(IQuestEventData data) => QuestEventOccured?.Invoke(data);

        // Runs one frame of play time: the manager update with its timer.
        public void Frame(long elapsedTicks = 0)
        {
            TotalPlayTime += elapsedTicks;
            Manager.Tick();
        }

        // Presses a button of the open dialog, by its localization key. As in QuestState, the button fires its event,
        // then the dialog closes and the star map becomes active again.
        public void PressButton(string buttonText)
        {
            var dialog = Processor.OpenDialog ?? throw new InvalidOperationException("No dialog is open");
            var action = dialog.Actions.FirstOrDefault(item => item.Text == buttonText)
                ?? throw new InvalidOperationException("No button " + buttonText);
            action.Invoke(ButtonTrigger);
            CloseScreen();
        }

        // Ends the open battle. As in StarMapState, the combat callback fires the event, then the star map activates.
        public void FinishCombat(bool isVictory)
        {
            if (Processor.OpenScreen != "combat") throw new InvalidOperationException("No battle is open");
            FireQuestEvent(new CombatEventData(isVictory));
            CloseScreen();
        }

        public void CloseScreen()
        {
            Processor.CloseScreen();
            UpdateQuests();
        }

        // StarMapState.UpdateQuests: runs the action of the active quest while the star map is the active screen.
        private void UpdateQuests()
        {
            if (Processor.OpenScreen == null && Manager.ActionRequired)
                Manager.InvokeAction(Processor);
        }

        public IQuest Quest(int questId) => Manager.Quests.FirstOrDefault(item => item.Model.Id.Value == questId);

        private QuestEventSignal ButtonSignal { get; }
        private QuestEventSignal.Trigger ButtonTrigger { get; }

        #region IQuestBuilderContext, IQuestManagerContext

        public IPlayerDataProvider PlayerDataProvider => this;
        public IInventoryDataProvider InventoryDataProvider => this;
        public IStarMapDataProvider StarMapDataProvider => this;
        public ICharacterDataProvider CharacterDataProvider => this;
        public IQuestDataProvider QuestDataProvider => Storage;
        public IGameDataProvider GameDataProvider => this;
        public ILootItemFactory LootItemFactory => Loot;
        public IQuestManagerEventProvider EventProvider => this;
        public IQuestDataStorage QuestDataStorage => Storage;

        #endregion

        #region IQuestManagerEventProvider

        public event Action SessionCreated;
        public event Action SessionLoaded;
        public event Action<IQuestEventData> QuestEventOccured;

        public void FireBeaconUpdatedEvent(int starId) {}
        public void FireQuestsUpdatedEvent() => QuestListEvents++;
        public void FireActionRequiredEvent()
        {
            ActionRequiredEvents++;
            UpdateQuests();
        }

        #endregion

        #region Star map, game, characters, inventory

        public IStarDataProvider CurrentStar => Stars[CurrentStarId];
        public IStarDataProvider GetStarData(int id) => Stars.TryGetValue(id, out var star) ? star : AddStar(id);

        // Not the real galaxy layout: the star ID is the center plus the distance.
        public int RandomStarAtDistance(int centerStarId, int distance, Random random) => centerStarId + distance;

        public IEnumerable<IRegionDataProvider> GetRegionsNearby(int centerStarId, int minDistance, int maxDistance) =>
            Stars.Values.Select(item => item.Region).Distinct();

        public bool IsGameStarted { get; set; } = true;
        public long TotalPlayTime { get; set; }
        public int GameSeed { get; set; } = 12345;
        public int Counter { get; set; }

        public int GetCharacterAttitude(ItemId<Character> id) => CharacterAttitudes.TryGetValue(id.Value, out var value) ? value : 0;
        public int GetQuantity(ItemId<QuestItem> id) => QuestItems.TryGetValue(id.Value, out var value) ? value : 0;

        #endregion
    }

    internal sealed class FakeStar : IStarDataProvider
    {
        public FakeStar(int id, int level, FakeRegion region)
        {
            Id = id;
            Level = level;
            RegionData = region;
        }

        public int Id { get; }
        public int Level { get; set; }
        public bool IsSecured { get; set; } = true;
        public FakeRegion RegionData { get; }
        public IRegionDataProvider Region => RegionData;
    }

    internal sealed class FakeRegion : IRegionDataProvider
    {
        public FakeRegion(int homeStarId) => HomeStarId = homeStarId;

        public int HomeStarId { get; }
        public Faction Faction { get; set; } = Faction.Empty;
        public int Relations { get; set; }
        public int StarbasePower { get; set; }
        public bool IsCaptured { get; set; }
        public bool IsVisited { get; set; } = true;
        public bool IsHome { get; set; }
    }

    // Quest history in memory. Mirrors the session QuestData rules that the module reads.
    internal sealed class FakeQuestStorage : IQuestDataStorage
    {
        public FakeQuestStorage(IGameDataProvider game) => _game = game;

        public List<string> Results { get; } = new();

        public bool IsActive(int id) => _progress.Keys.Any(key => key.QuestId == id);
        public bool IsActive(int id, int starId) => _progress.ContainsKey((id, starId));
        public bool IsActiveOrCompleted(int id) => IsActive(id) || HasBeenCompleted(id);
        public bool HasBeenCompleted(int id) => Statistics(id).Completed > 0;
        public long LastStartTime(int id) => Statistics(id).LastStart;
        public long LastCompletionTime(int id) => Statistics(id).LastCompletion;
        public long QuestStartTime(int id, int starId) => _progress.TryGetValue((id, starId), out var item) ? item.StartTime : 0;
        public int TotalQuestCount() => _progress.Count + _statistics.Values.Sum(item => item.Completed + item.Failed);

        // Not the real formula (QuestDataProvider.GenerateSeed): a fixed value per quest, star, and start count.
        public int GenerateSeed(QuestModel quest, int starId)
        {
            var id = quest.Id.Value;
            var statistics = Statistics(id);
            return _game.GameSeed + (id + starId + 1) * (statistics.Completed + statistics.Failed + 1);
        }

        public IEnumerable<QuestProgress> GetActiveQuests() =>
            _progress.Select(item => new QuestProgress(item.Key.QuestId, item.Key.StarId, item.Value.Node, item.Value.Seed)).ToList();

        public void SetQuestProgress(QuestProgress data)
        {
            var key = (data.QuestId.Value, data.StarId);
            var startTime = _game.TotalPlayTime;
            if (_progress.TryGetValue(key, out var old))
                startTime = old.StartTime;
            else
                Statistics(key.Value).LastStart = startTime;

            _progress[key] = (data.ActiveNode, data.Seed, startTime);
        }

        public void SetQuestCompleted(int questId, int starId)
        {
            _progress.Remove((questId, starId));
            var statistics = Statistics(questId);
            statistics.Completed++;
            statistics.LastCompletion = _game.TotalPlayTime;
            Results.Add($"completed {questId}");
        }

        public void SetQuestFailed(int questId, int starId)
        {
            _progress.Remove((questId, starId));
            var statistics = Statistics(questId);
            statistics.Failed++;
            statistics.LastCompletion = _game.TotalPlayTime;
            Results.Add($"failed {questId}");
        }

        public void SetQuestCancelled(int questId, int starId)
        {
            _progress.Remove((questId, starId));
            Results.Add($"cancelled {questId}");
        }

        public int SavedNode(int questId, int starId) => _progress.TryGetValue((questId, starId), out var item) ? item.Node : -1;

        private QuestStatistics Statistics(int id)
        {
            if (!_statistics.TryGetValue(id, out var item))
                _statistics.Add(id, item = new QuestStatistics());
            return item;
        }

        private sealed class QuestStatistics
        {
            public int Completed;
            public int Failed;
            public long LastStart;
            public long LastCompletion;
        }

        private readonly IGameDataProvider _game;
        private readonly Dictionary<(int QuestId, int StarId), (int Node, int Seed, long StartTime)> _progress = new();
        private readonly Dictionary<int, QuestStatistics> _statistics = new();
    }

    // Records every IQuestActionProcessor call as one line of text. Calls that load a game state in StarMapState
    // open a screen; while a screen is open, the star map is not active and runs no quest action.
    internal sealed class RecordingActionProcessor : IQuestActionProcessor
    {
        public List<string> Calls { get; } = new();
        public string OpenScreen { get; private set; }
        public IUserInteraction OpenDialog { get; private set; }

        public void CloseScreen()
        {
            OpenScreen = null;
            OpenDialog = null;
        }

        public void ShowUiDialog(IUserInteraction userInteraction)
        {
            Open("dialog");
            OpenDialog = userInteraction;
            Calls.Add("dialog " + userInteraction.Message);
        }

        public void StartCombat(QuestEnemyData enemyData, ILoot specialLoot) => Open("combat", "combat");
        public void AttackStarbase(int starId, QuestBattleContext quest) => Open("combat", $"attack starbase {starId}");
        public void AttackOccupants(int starId, QuestBattleContext quest) => Open("combat", $"attack occupants {starId}");
        public void SuppressOccupants(int starId, bool destroy) => Calls.Add($"suppress occupants {starId} {destroy}");
        public void StartTrading(ILoot merchantItems) => Open("market", "trade");
        public void Retreat() => Open("retreat", "retreat");
        public void SetCharacterRelations(int characterId, int value, bool additive) => Calls.Add($"character relations {characterId} {value} {additive}");
        public void SetFactionRelations(int starId, int value, bool additive) => Calls.Add($"faction relations {starId} {value} {additive}");
        public void SetFactionStarbasePower(int starId, int value, bool additive) => Calls.Add($"starbase power {starId} {value} {additive}");
        public void StartQuest(QuestModel quest, int seed) => Calls.Add($"start quest {quest.Id.Value}");
        public void OpenShipyard(Faction faction, int level) => Open("shipyard", $"shipyard {level}");
        public void OpenWorkshop(Faction faction, int level) => Open("workshop", $"workshop {level}");
        public void CaptureStarBase(int starId, bool capture) => Calls.Add($"capture starbase {starId} {capture}");
        public void ChangeFaction(int starId, Faction faction) => Calls.Add($"change faction {starId}");

        // The state machine throws when a second state loads while one is loading; the test treats any overlap as a bug.
        private void Open(string screen, string call = null)
        {
            if (OpenScreen != null) throw new InvalidOperationException($"{screen} opened over {OpenScreen}");
            OpenScreen = screen;
            if (call != null) Calls.Add(call);
        }
    }

    // Creates named items that record what the quest gives and takes.
    internal sealed class FakeLootItemFactory : ILootItemFactory
    {
        public List<string> Consumed { get; } = new();
        public List<string> Withdrawn { get; } = new();

        public LootItem CreateStars(int amount) => Item("stars", amount);
        public LootItem CreateMoney(int amount) => Item("money", amount);
        public LootItem CreateRandomMoney(int starLevel, Random random) => Item("money", random.Next(1, 100 * starLevel + 2));
        public LootItem CreateFuel(int amount) => Item("fuel", amount);
        public LootItem CreateStarMap(int starId) => Item("starmap " + starId, 1);
        public LootItem CreateResearchPoints(Faction faction, int amount) => Item("research", amount);
        public LootItem CreateQuestItem(QuestItem questItem, int amount) => Item("questitem " + questItem.Id.Value, amount);
        public LootItem CreateShip(ShipBuild shipBuild) => Item("ship " + shipBuild.Id.Value, 1);
        public LootItem CreateShip(Ship ship) => Item("ship " + ship.Id.Value, 1);
        public LootItem CreateComponent(Component component, int amount) => Item("component " + component.Id.Value, amount);
        public LootItem CreateBlueprint(Technology technology) => Item("blueprint " + technology.Id.Value, 1);
        public LootItem CreateSatellite(Satellite satellite, int amount) => Item("satellite " + satellite.Id.Value, amount);

        public IEnumerable<LootItem> CreateRandomComponents(IEnumerable<Component> components, int amount, int level, Random random) =>
            components.Take(amount).Select(item => CreateComponent(item, 1));

        private LootItem Item(string name, int amount) => new(new FakeItem(name, this), amount);

        private sealed class FakeItem : IItemType
        {
            public FakeItem(string name, FakeLootItemFactory owner)
            {
                Id = name;
                _owner = owner;
            }

            public string Id { get; }
            public string Name => Id;
            public string Description => string.Empty;
            public SpriteId Icon => SpriteId.Empty;
            public ColorData Color => ColorData.White;
            public Price Price => new();
            public ItemQuality Quality => ItemQuality.Common;
            public int MaxItemsToConsume => int.MaxValue;
            public int MaxItemsToWithdraw => int.MaxValue;

            public void Consume(int amount) => _owner.Consumed.Add($"{Id} x{amount}");
            public void Withdraw(int amount) => _owner.Withdrawn.Add($"{Id} x{amount}");

            private readonly FakeLootItemFactory _owner;
        }
    }
}

namespace Domain.Quests
{
    // The quest that started a battle. Ship build loot checks its item requirements against this quest.
    public sealed class QuestBattleContext
    {
        public QuestBattleContext(QuestInfo questInfo, IRequirementCache requirements)
        {
            QuestInfo = questInfo;
            Requirements = requirements;
        }

        public QuestInfo QuestInfo { get; }
        public IRequirementCache Requirements { get; }
    }
}

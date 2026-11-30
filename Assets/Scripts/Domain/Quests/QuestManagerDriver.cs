using System;
using Zenject;

namespace Domain.Quests
{
    // Connects the engine-free QuestManager to the Zenject lifecycle.
    public class QuestManagerDriver : IInitializable, ITickable, IDisposable
    {
        private readonly QuestManager _questManager;

        public QuestManagerDriver(QuestManager questManager)
        {
            _questManager = questManager;
        }

        public void Initialize() => _questManager.Initialize();
        public void Tick() => _questManager.Tick();
        public void Dispose() => _questManager.Dispose();
    }
}

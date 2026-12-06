using System.Collections.Generic;
using System.Linq;
using Constructor.Extensions;
using Constructor.Ships;
using Domain.Quests;
using GameDatabase;
using GameDatabase.DataModel;

namespace Model
{
    namespace Military
    {
        public class QuestFleet : IFleet
        {
            // Each ship has its own level. The AI level comes from the fleet level (quest level + Fleet.LevelBonus).
            public QuestFleet(IDatabase database, IEnumerable<QuestEnemyShip> ships, int level, int seed)
            {
                _builds = ships;
                _seed = seed;
                _database = database;
                AiLevel = Maths.Distance.AiLevel(level);
            }

            public IEnumerable<IShip> Ships
            {
                get
                {
                    if (_ships == null)
                        _ships = CreateShips();

                    return _ships;
                }
            }

            public int AiLevel { get; private set; }

            public float Power
            {
                get
                {
                    if (_power < 0)
                        _power = Maths.Threat.GetShipsPower(Ships);
                    return _power;
                }
            }

            private List<IShip> CreateShips()
            {
                var random = new System.Random(_seed);
                var ships = new List<IShip>();
                foreach (var item in _builds)
                {
                    if (item.Build == null || item.Build.Ship == null)
                    {
                        GameDiagnostics.Trace.LogError($"Invalid build: {item.Build?.Id} {item.Build?.Ship?.Id}");
                        continue;
                    }

                    ships.Add(item.Build.Create(item.Level, random, _database));
                }

                return ships;
            }

            private float _power = -1;
            private List<IShip> _ships;
            private readonly IEnumerable<QuestEnemyShip> _builds;
            private readonly int _seed;
            private readonly IDatabase _database;
        }
    }
}

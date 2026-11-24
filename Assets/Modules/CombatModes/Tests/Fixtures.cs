using System;
using System.Collections.Generic;
using CombatSimulation.Core;
using CombatSimulation.Physics;

namespace CombatModes.Tests
{
    // The part of the core test fixtures (CombatSimulation.Core.Tests) that the mode tests use. The driver reads core
    // internals, which shared Core opens to this assembly.
    internal static class Fixtures
    {
        public const float Degrees = (float)(Math.PI / 180.0);

        // 20 u/s² propulsion, 10 u/s, 300°/s² turn rate, 120°/s.
        public static readonly EngineDefinition Engine = new EngineDefinition(20f, 10f, 300f * Degrees, 120f * Degrees);

        // The B4 acceptance ship: 1000 armor, 500 shield, 300 energy.
        public static readonly ResourceDefinition Shield = new ResourceDefinition(500f, 10f, 1f);
        public static readonly ResourceDefinition Energy = new ResourceDefinition(300f, 20f, 0.5f);

        public static readonly ShipDefinition Ship = ShipWith();

        public static ShipDefinition ShipWith() => new ShipDefinition(1f, 1f, Engine, 1000f, Shield, Energy);
    }

    // Submits roster commands with increasing command IDs, targeted at the next tick by default.
    internal sealed class Driver
    {
        private ulong _nextCommandId = 1;

        public Driver(BattleSetup setup) => Battle = new Battle(setup) { ThrowOnDefect = true };

        public Battle Battle { get; }
        public long Tick => Battle.Tick;
        public BattleId BattleId => Battle.BattleId;

        public bool Deploy(uint rosterId, long? tick = null) =>
            Battle.Submit(UnitCommand.Deploy(BattleId, _nextCommandId++, tick ?? Tick, new UnitId(rosterId)));

        // Controls for the active ship of a slot.
        public bool Control(uint rosterId, float? course = null, float throttle = 0f, ulong systems = 0, long? tick = null) =>
            Battle.Submit(ControlFrame.Create(BattleId, _nextCommandId++, tick ?? Tick, Entity(rosterId), course, throttle,
                systems));

        public void Kill(uint rosterId) => Battle.QueueDeath(Entity(rosterId));

        public void Step(long count = 1)
        {
            for (var i = 0; i < count; ++i) Battle.Step();
        }

        public Unit Slot(uint rosterId) => Battle.Units.Find(new UnitId(rosterId));
        public UnitStatus Status(uint rosterId) => Slot(rosterId).Status;
        public EntityId Entity(uint rosterId) => Slot(rosterId).ActiveShip?.Id ?? default;
        public ShipEntity Ship(uint rosterId) => Slot(rosterId).ActiveShip;

        // Teleports the active ship of a slot, without spin.
        public void Place(uint rosterId, Vec2 position, Vec2 velocity, float angle = 0f)
        {
            var body = Ship(rosterId).Body;
            Battle.World.SetPose(body, position, angle);
            Battle.World.SetLinearVelocity(body, velocity);
            Battle.World.SetAngularVelocity(body, 0f);
        }

        // Steps and collects the events of every step.
        public List<BattleEvent> StepCollecting(long count = 1)
        {
            var events = new List<BattleEvent>();
            for (var i = 0; i < count; ++i)
            {
                Battle.Step();
                foreach (var item in Battle.Snapshot.Events) events.Add(item);
            }
            return events;
        }
    }
}

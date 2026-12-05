using CodeWriter.ExpressionParser;
using Combat.Component.Collider;
using Combat.Component.Unit;
using GameDatabase.DataModel;
using UnityEngine;

namespace Combat.Component.Controller
{
    /// <summary>
    /// Controller that directly manipulates object body via parametric functions
    /// </summary>
    public class ParametricController : IController
    {
        public ParametricController(IUnit unit, BulletController_Parametric controller)
        {
            _unit = unit;
            _controller = controller;
            _rayCollider = _unit.Collider as RayCastCollider;
            _seed = unchecked(++_lastSeed);
            _unit.Body.ApplyAcceleration(-_unit.Body.Velocity);
            _anchored = false;
        }

        public void Dispose() { }

        public void UpdatePhysics(float elapsedTime)
        {
            _lifetime += elapsedTime;
            var body = _unit.Body;
            // Calculate initial stats on the first tick instead of during
            // construction to interact nicely when wrapped in another
            // controller (like MovingBeamController)
            if (!_anchored)
            {
                _anchorPosition = body.Position;
                _anchorRotation = body.Rotation;
                _anchorScale = body.Scale;
                _anchored = true;
                _lifetime = 0;
            }
            
            var t = _lifetime;

            // RANDOM_ONCE gives this bullet the same values on every tick. Each formula takes its own number, so
            // formulas with the same text are independent.
            float angle, x, y, size;
            using (RandomOnceScope.Begin(_seed, 0)) x = _controller.X(t);
            using (RandomOnceScope.Begin(_seed, 1)) y = _controller.Y(t);
            using (RandomOnceScope.Begin(_seed, 2)) angle = _controller.Rotation(t);
            using (RandomOnceScope.Begin(_seed, 3)) size = _controller.Size(t);
            body.Move(_anchorPosition + RotationHelpers.Transform(new Vector2(x, y), _anchorRotation));
            body.Turn(_anchorRotation + angle);
            body.SetSize(_anchorScale * size);

            if (_rayCollider != null)
            {
                using (RandomOnceScope.Begin(_seed, 4))
                    _rayCollider.MaxRange = _controller.Length(t);
            }
        }

        // Starts from the tick count, so the bullets of a new session do not repeat the last session's values.
        private static uint _lastSeed = (uint)System.Environment.TickCount;

        private float _lifetime;
        private Vector2 _anchorPosition;
        private float _anchorRotation;
        private float _anchorScale;
        private bool _anchored;
        private readonly uint _seed;
        private readonly BulletController_Parametric _controller;
        private readonly IUnit _unit;
        private readonly RayCastCollider _rayCollider;
    }
}

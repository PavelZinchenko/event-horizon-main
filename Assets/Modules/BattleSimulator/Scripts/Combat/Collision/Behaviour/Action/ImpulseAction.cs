using Combat.Collision.Manager;
using Combat.Component.Unit;
using GameDatabase.Enums;

namespace Combat.Collision.Behaviour.Action
{
    // The bullet momentum hit of the obsolete StrikeAction: p = bullet world velocity × momentum, pushed at the contact
    // point, plus |p| × damage factor. Once on the first new contact, or once per new contact for HitAllTargets.
    public class ImpulseAction : ICollisionAction
    {
        public ImpulseAction(float momentum, DamageType damageType, float damageFactor, BulletImpactType impactType)
        {
            _momentum = momentum;
            _damageType = damageType;
            _damageFactor = damageFactor;
            _impactType = impactType;
        }

        public void Invoke(IUnit self, IUnit target, CollisionData collisionData, ref Impact selfImpact, ref Impact targetImpact)
        {
            if (!collisionData.IsNew || !_isAlive)
                return;

            var impulse = self.Body.WorldVelocity() * _momentum;
            targetImpact.AddImpulse(collisionData.Position, impulse);

            var damage = impulse.magnitude * _damageFactor;
            if (damage > 0)
                targetImpact.AddDamage(_damageType, damage);

            _isAlive = _impactType == BulletImpactType.HitAllTargets;
        }

        public void Dispose() { }

        private bool _isAlive = true;
        private readonly float _momentum;
        private readonly float _damageFactor;
        private readonly DamageType _damageType;
        private readonly BulletImpactType _impactType;
    }
}

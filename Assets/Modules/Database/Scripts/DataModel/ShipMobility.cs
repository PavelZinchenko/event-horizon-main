namespace GameDatabase.DataModel
{
    public partial class ShipMobility
    {
        // Degrees per second: the turn speed of Anchored, the spin speed of Spinning, else 0.
        public virtual float TurnSpeed => 0f;
        public virtual bool FixedPosition => false;
        public virtual bool FixedRotation => false;
    }

    public partial class ShipMobility_Anchored
    {
        public override float TurnSpeed => RotationSpeed;
        public override bool FixedPosition => true;
    }

    public partial class ShipMobility_Spinning
    {
        public override float TurnSpeed => RotationSpeed;
        public override bool FixedPosition => true;
    }

    public partial class ShipMobility_Static
    {
        public override bool FixedPosition => true;
        public override bool FixedRotation => true;
    }
}

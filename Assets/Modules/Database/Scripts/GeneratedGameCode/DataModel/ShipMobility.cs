//-------------------------------------------------------------------------------
//                                                                               
//    This code was automatically generated.                                     
//    Changes to this file may cause incorrect behavior and will be lost if      
//    the code is regenerated.                                                   
//                                                                               
//-------------------------------------------------------------------------------

using System.Linq;
using GameDatabase.Enums;
using GameDatabase.Serializable;
using GameDatabase.Model;

namespace GameDatabase.DataModel
{
	public abstract partial class ShipMobility 
	{
		partial void OnDataDeserialized(ShipMobilitySerializable serializable, Database.Loader loader);

		public static ShipMobility Create(ShipMobilitySerializable serializable, Database.Loader loader)
		{
			if (serializable == null) return DefaultValue;

			switch (serializable.Type)
		    {
				case ShipMobilityType.Mobile:
					return new ShipMobility_Mobile(serializable, loader);
				case ShipMobilityType.Anchored:
					return new ShipMobility_Anchored(serializable, loader);
				case ShipMobilityType.Spinning:
					return new ShipMobility_Spinning(serializable, loader);
				case ShipMobilityType.Static:
					return new ShipMobility_Static(serializable, loader);
				default:
                    throw new DatabaseException("ShipMobility: Invalid content type - " + serializable.Type);
			}
		}

		public abstract T Create<T>(IShipMobilityFactory<T> factory);

		protected ShipMobility(ShipMobilitySerializable serializable, Database.Loader loader)
		{
			Type = serializable.Type;

			OnDataDeserialized(serializable, loader);
		}


		public ShipMobilityType Type { get; private set; }

		public static ShipMobility DefaultValue { get; private set; } = Create(new(), null);
	}

	public interface IShipMobilityFactory<T>
    {
	    T Create(ShipMobility_Mobile content);
	    T Create(ShipMobility_Anchored content);
	    T Create(ShipMobility_Spinning content);
	    T Create(ShipMobility_Static content);
    }

    public partial class ShipMobility_Mobile : ShipMobility
    {
		partial void OnDataDeserialized(ShipMobilitySerializable serializable, Database.Loader loader);

  		public ShipMobility_Mobile(ShipMobilitySerializable serializable, Database.Loader loader)
            : base(serializable, loader)
        {

            OnDataDeserialized(serializable, loader);
        }

        public override T Create<T>(IShipMobilityFactory<T> factory)
        {
            return factory.Create(this);
        }



    }
    public partial class ShipMobility_Anchored : ShipMobility
    {
		partial void OnDataDeserialized(ShipMobilitySerializable serializable, Database.Loader loader);

  		public ShipMobility_Anchored(ShipMobilitySerializable serializable, Database.Loader loader)
            : base(serializable, loader)
        {
			RotationSpeed = Utilites.MathEx.Clamp(serializable.RotationSpeed, 0f, 360f);

            OnDataDeserialized(serializable, loader);
        }

        public override T Create<T>(IShipMobilityFactory<T> factory)
        {
            return factory.Create(this);
        }

		public float RotationSpeed { get; private set; }


    }
    public partial class ShipMobility_Spinning : ShipMobility
    {
		partial void OnDataDeserialized(ShipMobilitySerializable serializable, Database.Loader loader);

  		public ShipMobility_Spinning(ShipMobilitySerializable serializable, Database.Loader loader)
            : base(serializable, loader)
        {
			RotationSpeed = Utilites.MathEx.Clamp(serializable.RotationSpeed, 0f, 360f);

            OnDataDeserialized(serializable, loader);
        }

        public override T Create<T>(IShipMobilityFactory<T> factory)
        {
            return factory.Create(this);
        }

		public float RotationSpeed { get; private set; }


    }
    public partial class ShipMobility_Static : ShipMobility
    {
		partial void OnDataDeserialized(ShipMobilitySerializable serializable, Database.Loader loader);

  		public ShipMobility_Static(ShipMobilitySerializable serializable, Database.Loader loader)
            : base(serializable, loader)
        {

            OnDataDeserialized(serializable, loader);
        }

        public override T Create<T>(IShipMobilityFactory<T> factory)
        {
            return factory.Create(this);
        }



    }

}


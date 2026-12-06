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
	public abstract partial class BuildRequirement 
	{
		partial void OnDataDeserialized(BuildRequirementSerializable serializable, Database.Loader loader);

		public static BuildRequirement Create(BuildRequirementSerializable serializable, Database.Loader loader)
		{
			if (serializable == null) return DefaultValue;

			switch (serializable.Type)
		    {
				case BuildRequirementType.Empty:
					return new BuildRequirement_Empty(serializable, loader);
				case BuildRequirementType.Any:
					return new BuildRequirement_Any(serializable, loader);
				case BuildRequirementType.All:
					return new BuildRequirement_All(serializable, loader);
				case BuildRequirementType.None:
					return new BuildRequirement_None(serializable, loader);
				case BuildRequirementType.Faction:
					return new BuildRequirement_Faction(serializable, loader);
				case BuildRequirementType.ShipType:
					return new BuildRequirement_ShipType(serializable, loader);
				case BuildRequirementType.ShipRarity:
					return new BuildRequirement_ShipRarity(serializable, loader);
				case BuildRequirementType.SuitableForLevel:
					return new BuildRequirement_SuitableForLevel(serializable, loader);
				default:
                    throw new DatabaseException("BuildRequirement: Invalid content type - " + serializable.Type);
			}
		}

		public abstract T Create<T>(IBuildRequirementFactory<T> factory);

		protected BuildRequirement(BuildRequirementSerializable serializable, Database.Loader loader)
		{
			Type = serializable.Type;

			OnDataDeserialized(serializable, loader);
		}


		public BuildRequirementType Type { get; private set; }

		public static BuildRequirement DefaultValue { get; private set; } = Create(new(), null);
	}

	public interface IBuildRequirementFactory<T>
    {
	    T Create(BuildRequirement_Empty content);
	    T Create(BuildRequirement_Any content);
	    T Create(BuildRequirement_All content);
	    T Create(BuildRequirement_None content);
	    T Create(BuildRequirement_Faction content);
	    T Create(BuildRequirement_ShipType content);
	    T Create(BuildRequirement_ShipRarity content);
	    T Create(BuildRequirement_SuitableForLevel content);
    }

    public partial class BuildRequirement_Empty : BuildRequirement
    {
		partial void OnDataDeserialized(BuildRequirementSerializable serializable, Database.Loader loader);

  		public BuildRequirement_Empty(BuildRequirementSerializable serializable, Database.Loader loader)
            : base(serializable, loader)
        {

            OnDataDeserialized(serializable, loader);
        }

        public override T Create<T>(IBuildRequirementFactory<T> factory)
        {
            return factory.Create(this);
        }



    }
    public partial class BuildRequirement_Any : BuildRequirement
    {
		partial void OnDataDeserialized(BuildRequirementSerializable serializable, Database.Loader loader);

  		public BuildRequirement_Any(BuildRequirementSerializable serializable, Database.Loader loader)
            : base(serializable, loader)
        {
			Requirements = new ImmutableCollection<BuildRequirement>(serializable.Requirements?.Select(item => BuildRequirement.Create(item, loader)));

            OnDataDeserialized(serializable, loader);
        }

        public override T Create<T>(IBuildRequirementFactory<T> factory)
        {
            return factory.Create(this);
        }

		public ImmutableCollection<BuildRequirement> Requirements { get; private set; }


    }
    public partial class BuildRequirement_All : BuildRequirement
    {
		partial void OnDataDeserialized(BuildRequirementSerializable serializable, Database.Loader loader);

  		public BuildRequirement_All(BuildRequirementSerializable serializable, Database.Loader loader)
            : base(serializable, loader)
        {
			Requirements = new ImmutableCollection<BuildRequirement>(serializable.Requirements?.Select(item => BuildRequirement.Create(item, loader)));

            OnDataDeserialized(serializable, loader);
        }

        public override T Create<T>(IBuildRequirementFactory<T> factory)
        {
            return factory.Create(this);
        }

		public ImmutableCollection<BuildRequirement> Requirements { get; private set; }


    }
    public partial class BuildRequirement_None : BuildRequirement
    {
		partial void OnDataDeserialized(BuildRequirementSerializable serializable, Database.Loader loader);

  		public BuildRequirement_None(BuildRequirementSerializable serializable, Database.Loader loader)
            : base(serializable, loader)
        {
			Requirements = new ImmutableCollection<BuildRequirement>(serializable.Requirements?.Select(item => BuildRequirement.Create(item, loader)));

            OnDataDeserialized(serializable, loader);
        }

        public override T Create<T>(IBuildRequirementFactory<T> factory)
        {
            return factory.Create(this);
        }

		public ImmutableCollection<BuildRequirement> Requirements { get; private set; }


    }
    public partial class BuildRequirement_Faction : BuildRequirement
    {
		partial void OnDataDeserialized(BuildRequirementSerializable serializable, Database.Loader loader);

  		public BuildRequirement_Faction(BuildRequirementSerializable serializable, Database.Loader loader)
            : base(serializable, loader)
        {
			Factions = RequiredFactions.Create(serializable.Factions, loader);

            OnDataDeserialized(serializable, loader);
        }

        public override T Create<T>(IBuildRequirementFactory<T> factory)
        {
            return factory.Create(this);
        }

		public RequiredFactions Factions { get; private set; }


    }
    public partial class BuildRequirement_ShipType : BuildRequirement
    {
		partial void OnDataDeserialized(BuildRequirementSerializable serializable, Database.Loader loader);

  		public BuildRequirement_ShipType(BuildRequirementSerializable serializable, Database.Loader loader)
            : base(serializable, loader)
        {
			ShipType = serializable.ShipType;

            OnDataDeserialized(serializable, loader);
        }

        public override T Create<T>(IBuildRequirementFactory<T> factory)
        {
            return factory.Create(this);
        }

		public ShipType ShipType { get; private set; }


    }
    public partial class BuildRequirement_ShipRarity : BuildRequirement
    {
		partial void OnDataDeserialized(BuildRequirementSerializable serializable, Database.Loader loader);

  		public BuildRequirement_ShipRarity(BuildRequirementSerializable serializable, Database.Loader loader)
            : base(serializable, loader)
        {
			Rarity = serializable.Rarity;

            OnDataDeserialized(serializable, loader);
        }

        public override T Create<T>(IBuildRequirementFactory<T> factory)
        {
            return factory.Create(this);
        }

		public ShipRarity Rarity { get; private set; }


    }
    public partial class BuildRequirement_SuitableForLevel : BuildRequirement
    {
		partial void OnDataDeserialized(BuildRequirementSerializable serializable, Database.Loader loader);

  		public BuildRequirement_SuitableForLevel(BuildRequirementSerializable serializable, Database.Loader loader)
            : base(serializable, loader)
        {

            OnDataDeserialized(serializable, loader);
        }

        public override T Create<T>(IBuildRequirementFactory<T> factory)
        {
            return factory.Create(this);
        }



    }

}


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
	public partial class Fleet 
	{
		partial void OnDataDeserialized(FleetSerializable serializable, Database.Loader loader);

		public static Fleet Create(FleetSerializable serializable, Database.Loader loader)
		{
			return serializable == null ? DefaultValue : new Fleet(serializable, loader);
		}

		private Fleet(FleetSerializable serializable, Database.Loader loader)
		{
			Id = new ItemId<Fleet>(serializable.Id);
			loader.AddFleet(serializable.Id, this);

			Root = FleetNode.Create(serializable.Root, loader);
			LevelBonus = Utilites.MathEx.Clamp(serializable.LevelBonus, -10000, 10000);
			CombatRules = loader?.GetCombatRules(new ItemId<CombatRules>(serializable.CombatRules)) ?? CombatRules.DefaultValue;

			OnDataDeserialized(serializable, loader);
		}

		public readonly ItemId<Fleet> Id;

		public FleetNode Root { get; private set; }
		public int LevelBonus { get; private set; }
		public CombatRules CombatRules { get; private set; }

		public static Fleet DefaultValue { get; private set; }
	}
}

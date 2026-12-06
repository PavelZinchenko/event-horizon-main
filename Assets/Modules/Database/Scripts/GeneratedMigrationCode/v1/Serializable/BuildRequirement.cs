//-------------------------------------------------------------------------------
//                                                                               
//    This code was automatically generated.                                     
//    Changes to this file may cause incorrect behavior and will be lost if      
//    the code is regenerated.                                                   
//                                                                               
//-------------------------------------------------------------------------------

using System;
using GameDatabase.Model;
using DatabaseMigration.v1.Enums;

namespace DatabaseMigration.v1.Serializable
{
	[Serializable]
	public class BuildRequirementSerializable
	{
		public BuildRequirementType Type;
		public BuildRequirementSerializable[] Requirements;
		public FactionFilterSerializable Factions;
		public ShipType ShipType;
		public ShipRarity Rarity;
	}
}

using GameDatabase.Enums;

namespace GameDatabase.Extensions 
{
	public static class DamageTypeExtension
	{
		public static string Name(this DamageType type)
		{
			switch (type)
			{
			case DamageType.Impact:
				return "$ImpactDamage";
			case DamageType.Energy:
				return "$DamageTypeEnergy";
			case DamageType.Heat:
				return "$DamageTypeHeat";
			default:
				return "-";
			}
		}
	}
}

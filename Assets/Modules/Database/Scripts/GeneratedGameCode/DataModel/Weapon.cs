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
	public partial class Weapon
	{
		public static Weapon Create(WeaponSerializable serializable, Database.Loader loader)
		{
			return new Weapon(serializable, loader);
		}

		private Weapon(WeaponSerializable serializable, Database.Loader loader)
		{
			Id = new ItemId<Weapon>(serializable.Id);
			loader.AddWeapon(serializable.Id, this);
			Stats = new WeaponStats(serializable, loader);
		}

		public readonly ItemId<Weapon> Id;
		public readonly WeaponStats Stats;

		public static Weapon DefaultValue { get; private set; }
	}

	public partial struct WeaponStats 
	{
		partial void OnDataDeserialized(WeaponSerializable serializable, Database.Loader loader);

		public WeaponStats(WeaponSerializable serializable, Database.Loader loader)
		{
			WeaponClass = serializable.WeaponClass;
			FireRate = Utilites.MathEx.Clamp(serializable.FireRate, 0f, 100f);
			Spread = Utilites.MathEx.Clamp(serializable.Spread, 0f, 360f);
			Magazine = Utilites.MathEx.Clamp(serializable.Magazine, 0, 999999999);
			MagazineFireRate = Utilites.MathEx.Clamp(serializable.MagazineFireRate, 0f, 100f);
			ActivationType = serializable.ActivationType;
			ShotSound = new AudioClipId(serializable.ShotSound);
			ChargeSound = new AudioClipId(serializable.ChargeSound);
			ShotEffectPrefab = new PrefabId(serializable.ShotEffectPrefab, PrefabId.Type.Effect);
			VisualEffect = loader?.GetVisualEffect(new ItemId<VisualEffect>(serializable.VisualEffect)) ?? VisualEffect.DefaultValue;
			EffectSize = Utilites.MathEx.Clamp(serializable.EffectSize, 0f, 100f);
			ControlButtonIcon = new SpriteId(serializable.ControlButtonIcon, SpriteId.Type.ActionButton);

			OnDataDeserialized(serializable, loader);
		}

		public WeaponClass WeaponClass;
		public float FireRate;
		public float Spread;
		public int Magazine;
		public float MagazineFireRate;
		public ActivationType ActivationType;
		public AudioClipId ShotSound;
		public AudioClipId ChargeSound;
		public PrefabId ShotEffectPrefab;
		public VisualEffect VisualEffect;
		public float EffectSize;
		public SpriteId ControlButtonIcon;
	}
}

# AmmunitionObsolete

An obsolete ammunition record is a bullet in the old format. One enum value, `AmmunitionClass`, selects fixed code for the movement, the contact effect, and the explosion. The other fields are numbers and assets for that code. The built-in catalog has no records of this format since phase 4, step 4c (see [Conversion](#conversion)); mods may still use it. A [Component](Component.md) fires it through `AmmunitionId` together with a [Weapon](Weapon.md). New content should use [Ammunition](Ammunition.md).

Back to the [schema index](index.md).

## Facts

| Fact | Value |
| --- | --- |
| Item type | `4` |
| Kind | collection, legacy (one `AmmunitionObsoleteStats` struct) |
| Folder | `Resources/Database/Ammunition/Obsolete/` until the conversion (removed) |
| Records in the built-in catalog | 0. Before the conversion (2026-10-31): 81, of which 79 fired by 80 components, 1 used only as a coupled payload, 1 unused (5). See [Classes](#classes) for the count per class. |
| Schema | [AmmunitionObsolete.xml](../../../Assets/Modules/Database/.Schema/v1/Objects/AmmunitionObsolete.xml) |
| Generated class | `GameDatabase.DataModel.AmmunitionObsolete` with the struct `AmmunitionObsoleteStats` ([generated](../../../Assets/Modules/Database/Scripts/GeneratedGameCode/DataModel/AmmunitionObsolete.cs)) |
| Runtime | [`BulletFactoryObsolete`](../../../Assets/Modules/BattleSimulator/Scripts/Combat/Factory/Bullets/BulletFactoryObsolete.cs) and the class rules in [`AmmunitionClassExtensions`](../../../Assets/Modules/BattleSimulator/Scripts/Combat/Factory/Bullets/AmmunitionClassExtensions.cs) |

`Component.AmmunitionId` points to this table and to [Ammunition](Ammunition.md) with the same number. The built-in ID ranges do not overlap. See [Shared ID field](../../database.md#shared-id-field-componentammunitionid).

## Fields

The record also has the [common fields](index.md#common-fields). *p* is the power level: the charge of a `RequiredCharging` weapon, else 1. The weapon damage, range, and energy multipliers and the modification are applied to the struct before combat ([ShipBuilder.cs:434](../../../Assets/Modules/ShipConstructor/Scripts/Builder/ShipBuilder.cs#L434), [ComponentModification.cs:152](../../../Assets/Modules/ShipConstructor/Scripts/Modification/ComponentModification.cs#L152)).

| Field | Type | Default / range | Meaning |
| --- | --- | --- | --- |
| `AmmunitionClass` | enum `AmmunitionClassObsolete` | `Common` | The behavior. See [Classes](#classes). |
| `DamageType` | enum [DamageType](enums.md#damagetype) | `Impact` | Type of all damage. An explosion of `Impact` damage is a smoke explosion. |
| `Impulse` | float | 0…10 | Bullet mass, × `(0.5 + 0.5p)`. It also sets the push of classes with a direct impulse, the turn rate of homing classes, and disarming: only bullets with less than 0.5 can be disarmed. The modification `WeaponBulletMass` multiplies it. |
| `Recoil` | float | 0…10 | Push on the launcher, × `(0.5 + 0.5p)`: `−Recoil ×` the bullet's speed relative to the ship ([BulletFactoryObsolete.cs:105](../../../Assets/Modules/BattleSimulator/Scripts/Combat/Factory/Bullets/BulletFactoryObsolete.cs#L105)). Bound classes and `IgnoresShipVelocity` bullets have no recoil. |
| `Size` | float | 0…1000 | Body scale and muzzle flash size, × `(0.5 + 0.5p)`. The hit effect is 1.5 × this size. |
| `InitialPosition` | vector | | No effect. No code reads it ([DB11](../../issues/database.md#db11-schema-fields-without-runtime-effect)). 23 built-in records set it. |
| `AreaOfEffect` | float | 0…1000 | Radius of the explosion, cloud, web, or EMP, × `(0.5 + 0.5p)`. Size of an `Aura`. Spread range of cluster fragments. `IonBeam` explodes only when it is above 0. The modification `WeaponAoe` multiplies it. |
| `Damage` | float | 0…999999999 | Damage, × *p*. Per second for damage-over-time classes. The payload of carrier and cluster classes takes this value. |
| `Range` | float | 0…1000 | With `Velocity` above 0, the lifetime is `Range / Velocity`, or 1.2 × that for homing classes ([BulletFactoryObsolete.cs:78](../../../Assets/Modules/BattleSimulator/Scripts/Combat/Factory/Bullets/BulletFactoryObsolete.cs#L78)). Beams use it as the ray length, homing classes as the search range, `BlackHole` as the gravity radius. Scaled by *p*, and 0 below *p* 0.1. |
| `Velocity` | float | 0…1000 | Launch speed. Classes with an engine launch at 10 % and accelerate. Beams ignore it. `IonBeam` uses `Velocity / 10` as its ray length. |
| `LifeTime` | float | 0…999999999 | Lifetime when `Velocity` or `Range` is 0, × `(0.5 + 0.5p)`. Beams with 0.5 or more deal damage that fades over the lifetime. Also: the flash time of beams, the duration of clouds, webs, and gravity, the slow-down strength of immobilizers, and the spin of `Singularity`. |
| `HitPoints` | int | 0…999999999 | Above 0, the bullet is a missile that other bullets can shoot down, and it detonates at the target. Hit points × the ship's armor multiplier. |
| `IgnoresShipVelocity` | bool | | The bullet does not inherit the ship's velocity and causes no recoil. 2 built-in records. |
| `EnergyCost` | float | 0…999999999 | Energy per shot. Beams: per second. `EnergySiphon` drains 4 × this value per second from the target. An EMP drains 10 × this value. |
| `CoupledAmmunitionId` | ref [AmmunitionObsolete](AmmunitionObsolete.md) | | Payload of `Carrier` and `HomingCarrier` (one bullet), and fragments of `FragBomb` and `ClusterMissile` (20 bullets). Model name `CoupledAmmunition`. The payload takes this record's `Damage` and `DamageType`. 2 built-in records set it. |
| `Color` | color | white | Bullet and explosion color. `Fireworks` mixes it 75 % with a random color per shot. |
| `FireSound` | audio | | Plays at launch. A looping clip plays while the bullet lives. |
| `HitSound` | audio | | Plays when the bullet detonates, and when it expires for classes that detonate on expiry. |
| `HitEffectPrefab` | prefab (`Effect`) | | Effect at each hit, for 0.2 s ([BulletFactoryObsolete.cs:212](../../../Assets/Modules/BattleSimulator/Scripts/Combat/Factory/Bullets/BulletFactoryObsolete.cs#L212)). |
| `BulletPrefab` | prefab (`Bullet`) | | Prefab name under `Combat/Bullets/`. A missing name uses `Laser` for beams and `Plasma2` for other classes ([BulletFactoryObsolete.cs:39](../../../Assets/Modules/BattleSimulator/Scripts/Combat/Factory/Bullets/BulletFactoryObsolete.cs#L39), [PrefabCache.cs:79](../../../Assets/Modules/BattleSimulator/Scripts/Combat/Services/PrefabCache.cs#L79)). |

## Classes

Rules come from [`AmmunitionClassExtensions`](../../../Assets/Modules/BattleSimulator/Scripts/Combat/Factory/Bullets/AmmunitionClassExtensions.cs). *Beam*: bound to the weapon, damage over time, energy per second. *Homing*: seeks a target, launches at 10 % speed. *Expiry*: the bullet also detonates when its lifetime ends.

| Class | Built-in (before 4c) | Movement | On contact | On detonation |
| --- | ---: | --- | --- | --- |
| `Common` | 18 | straight | damage, push | |
| `Fragment` | 1 | straight | damage, push | |
| `Acid` | 1 | area | damage over time | |
| `DamageOverTime` | 3 | area | damage over time | |
| `Aura` | 2 | area bound to the weapon, grows and shrinks | damage over time | |
| `Explosion` | 2 | area bound to the weapon | damage | strong explosion at once |
| `Bomb` | 5 | straight | | explosion; expiry |
| `UnguidedRocket` | 2 | rocket engine, no homing | | explosion; expiry |
| `Rocket` | 9 | homing | | explosion; expiry |
| `AcidRocket` | 3 | homing | push | acid cloud; expiry |
| `HomingTorpedo` | 0 | homing | damage | |
| `HomingImmobilizer` | 1 | homing | damage, slow-down | |
| `Immobilizer` | 3 | straight | damage, slow-down | |
| `Emp` | 2 | straight | | EMP: damage, 25 × damage to shields, energy drain; expiry |
| `EmpMissile` | 0 | homing | push | EMP; expiry |
| `Carrier` | 0 | straight | | spawns the payload; expiry |
| `HomingCarrier` | 0 | homing | | spawns the payload |
| `FragBomb` | 2 | straight | | spawns 20 fragments; expiry |
| `ClusterMissile` | 0 | homing | | spawns 20 fragments; expiry |
| `Fireworks` | 1 | straight, random color | | flash; expiry |
| `PlasmaWeb` | 2 | straight | damage | web that slows and damages; expiry |
| `Singularity` | 1 | straight | damage, push, spin | |
| `BlackHole` | 0 | straight, pulls everything in `Range` | stops a ship and detonates; destroys other bullets | strong explosion |
| `DroneControl` | 1 | straight | damage, captures drones | |
| `IonBeam` | 0 | straight, ray of `Velocity / 10` | damage when `AreaOfEffect` is 0 | explosion when `AreaOfEffect` is above 0 |
| `LaserBeam` | 12 | beam | damage | |
| `EnergyBeam` | 1 | beam that locks onto the target | damage | |
| `EnergySiphon` | 2 | beam that locks onto the target | damage, energy drain | |
| `VampiricRay` | 3 | beam that locks onto the target | damage that repairs the owner 1:1 | |
| `SmallVampiricRay` | 1 | beam that locks onto the target | damage that repairs the owner at 10 % | |
| `RepairRay` | 2 | beam that hits allies | repairs allies, damages enemies | |
| `TractorBeam` | 1 | beam that pulls the target | damage | |

Classes that are not beams or areas act on the first target only, then self-destruct, or detonate when they have hit points. Classes without damage on contact deal damage only through their detonation. A beam with `LifeTime` 0.5 or more deals damage that fades over its lifetime. Code: collision actions [BulletFactoryObsolete.cs:207](../../../Assets/Modules/BattleSimulator/Scripts/Combat/Factory/Bullets/BulletFactoryObsolete.cs#L207), detonation actions [BulletFactoryObsolete.cs:252](../../../Assets/Modules/BattleSimulator/Scripts/Combat/Factory/Bullets/BulletFactoryObsolete.cs#L252), controllers [BulletFactoryObsolete.cs:184](../../../Assets/Modules/BattleSimulator/Scripts/Combat/Factory/Bullets/BulletFactoryObsolete.cs#L184).

## Notes

### Differences from Ammunition

- The obsolete format has no triggers, no `FriendlyFire` (only `RepairRay` hits allies), and no custom visual effects.
- The muzzle flash uses `Size` and `Color` like the new format ([BulletStats.cs:219](../../../Assets/Modules/BattleSimulator/Scripts/Combat/Factory/Bullets/BulletStats.cs#L219)).
- The ship editor and the AI read the class through `GetBehaviorType` and `GetEffectType` ([AmmunitionClassExtensions.cs:31](../../../Assets/Modules/BattleSimulator/Scripts/Combat/Factory/Bullets/AmmunitionClassExtensions.cs#L31)).
- See [Weapon: Old and new ammunition](Weapon.md#old-and-new-ammunition) for which weapons use which format.

### Conversion

[`AmmunitionConverter`](../../../Assets/Modules/Database/Scripts/Migration/v1/AmmunitionConverter.cs) turns one obsolete record (and its coupled record) into [Ammunition](Ammunition.md) records plus the [BulletPrefab](BulletPrefab.md) and [VisualEffect](VisualEffect.md) records they need. It reads no files, so a migration step can call it. The aim: a converted record behaves in the old simulator as close to the original as possible. The rules follow `BulletFactoryObsolete`, `AmmunitionClassExtensions` and `SpaceObjectFactory`.

1. A converted record keeps its obsolete ID and file name. Components do not change.
2. Area objects (explosions, EMP, clouds, webs) become child area bullets that a `SpawnBullet` trigger spawns. A `FragBomb` gets its own copy of the coupled record, because legacy overrides its damage, damage type and range.
3. Child records, bullet prefabs and visual effects take the next free ID of their table in obsolete-ID order, so the same input gives the same files.
4. The classes `Carrier`, `HomingCarrier`, `HomingTorpedo`, `EmpMissile`, `IonBeam`, `BlackHole` and `ClusterMissile` have no rule; the converter rejects them.
5. Effects with power 0 are left out: a zero `Damage` effect would give the weapon the AI capability `DamageEnemy`.

#### Field rules

| Obsolete field | New field | Rule |
| --- | --- | --- |
| `Damage`, `DamageType` | `Damage` effect | Power = `Damage`. `Bomb`, `Emp`, `Fireworks`, `Rocket`, `UnguidedRocket`, `AcidRocket` and `FragBomb` get none: their child carries the damage. `Explosion` gets none either: legacy adds one, but the `Empty` prefab has no collider, so it never hits. |
| `Velocity`, `Range`, `Color`, `EnergyCost`, `HitPoints` | `Body` | Copy. |
| `LifeTime` | `Body.Lifetime` | 0 when `Velocity` and `Range` are above 0: the flight is range / speed, also for homing classes. Beams keep `LifeTime`: it sets the flash time and the start cost. Else copy. Where `LifeTime` is an effect value (slow-down, roll, cloud, web), the effect gets it too. |
| `Size` | `Body.Size` | `Size` × k, k from [Hit radius](#hit-radius). `Aura`: `AreaOfEffect`, because `AuraController` grows the body to 2 × its size argument. |
| `IgnoresShipVelocity` | `Body.ParentVelocityEffect` | true → 0, false → 1. |
| `Impulse` | `Controller.Inertia` | Homing classes and `UnguidedRocket`: copy, so the turn rate and the acceleration match legacy. |
| `Recoil` | `Body.Recoil` | Copy; 0 for bound classes and `IgnoresShipVelocity` bullets, as legacy. |
| `Impulse` (strike) | `Impulse` effect | Classes with a direct impulse (`Common`, `Fragment`, `Singularity`, `AcidRocket`, `EmpMissile`) and `Impulse` above 0: `Power` = `Impulse`, `Factor` 1, `DamageType` `Impact`. |
| `AreaOfEffect` | Child area bullet `Body.Size` | 2 × `AreaOfEffect`. |
| `CoupledAmmunitionId` | `SpawnBullet` trigger | `FragBomb` only: 20 copies of the coupled record, random factor 0.75. The copy takes the parent's `Damage` and `DamageType`, and `Range` = the parent's `AreaOfEffect`. It keeps the coupled record's colour (`UseMyOwn`; white without one). The spawn trigger plays the coupled `FireSound`, and the copy has none: 20 fragments would play it at the same moment. |
| `InitialPosition` | — | Dropped: no legacy code reads it. |
| `FireSound` | `PlaySfx` trigger, `Created` | `AudioClip` = `FireSound`. |
| `HitSound` | `PlaySfx` trigger, `Detonated` | Also on `Expired` for the classes that detonate when they expire. A single-target class (`HitFirstTarget`) with `HitPoints` 0 that does not detonate on expiry puts it in the `HitEffectPrefab` trigger instead: such a bullet detonates only at its first hit, in the same tick. |
| `HitEffectPrefab` | `PlaySfx` trigger, `Hit` | See [Visual effects](#visual-effects). Trigger `Size` = 1.5 × `Size` / k, `Lifetime` 0.2: both factories multiply the effect size by the bullet scale, so legacy shows 1.5 × `Size`². |
| `BulletPrefab` | `Body.BulletPrefab` | See [Hit radius](#hit-radius). A missing name is `Laser` for beams and `Plasma2` for the other classes. |
| class rules | `Body` flags, `ImpactType` | `CanBeDisarmed` = the class rule and `Impulse` below 0.5. `FriendlyFire` only for `RepairRay`. `AiBulletBehavior` = `GetBehaviorType()`. `AttachedToParent` = `IsBoundToCannon()`. `ImpactType`: `DamageOverTime` for beams, `Acid`, `Aura` and `DamageOverTime`; else `HitFirstTarget`. |

#### Class rules

| Class | Controller | Effects | Triggers |
| --- | --- | --- | --- |
| `Common`, `Fragment` | projectile | Damage; strike | — |
| `Acid`, `DamageOverTime` | projectile, over time | Damage | body visual synced to the bullet |
| `Aura` | aura emitter, attached, over time | Damage | body visual synced to the bullet |
| `LaserBeam` | beam, attached, over time | Damage | — |
| `EnergyBeam` | beam, tracking angle 60° | Damage | — |
| `EnergySiphon` | beam, tracking angle 60° | Damage; `DrainEnergy` 4 × `EnergyCost` | — |
| `VampiricRay`, `SmallVampiricRay` | beam, tracking angle 60° | `SiphonHitPoints`, factor 1 and 0.1 | — |
| `RepairRay` | beam, friendly fire | `Repair`, factor 1 | — |
| `TractorBeam` | beam | none (no pull) | — |
| `DroneControl` | projectile | `CaptureDrones` | — |
| `Immobilizer` | projectile | Damage; `SlowDown`, power = `LifeTime` | — |
| `HomingImmobilizer` | homing, start speed × 0.1 | Damage; `SlowDown`, power = `LifeTime` | — |
| `Singularity` | projectile | Damage; `Roll`, power = `LifeTime` | — |
| `Bomb` | projectile | — | child explosion on `Detonated` and `Expired` |
| `Emp` | projectile | — | child EMP on `Detonated` and `Expired` |
| `Explosion` | attached, `Empty` prefab | — | child strong explosion on `Created` |
| `Rocket` | homing, start speed × 0.1 | — | child explosion on `Detonated` and `Expired` |
| `UnguidedRocket` | `Rocket`, start speed × 0.1 | — | child explosion on `Detonated` and `Expired` |
| `AcidRocket` | homing, start speed × 0.1 | strike | child cloud on `Detonated` and `Expired` |
| `PlasmaWeb` | projectile | Damage | child web on `Detonated` and `Expired` |
| `FragBomb` | projectile | — | 20 fragments on `Detonated` and `Expired` |
| `Fireworks` | projectile | — | child flash on `Detonated` and `Expired` |

The explosion kind follows legacy `CreateTriggers`: `Impact` damage gives a smoke explosion, `AreaOfEffect` above 2 an explosion, else a flash. Rockets use the same rule.

#### Area bullets

A child area bullet has no prefab, `Body.Size` = 2R (R = the parent's `AreaOfEffect`), no parent velocity, AI behaviour `AreaOfEffect` and `HitAllTargets`. Each parent gets its own child, because damage, radius, push, drain and lifetime differ.

| Kind | Lifetime | Effects | Visual |
| --- | --- | --- | --- |
| Explosion, smoke explosion, strong explosion, flash | 0.3 | `DamageWithFalloff` = `Damage`; `PushFromCenterWithFalloff` = R × the parent's `Impulse` | composite, 0.5 s (flash 0.3 s) |
| EMP | 0.5 | `DamageWithFalloff` = `Damage`; `DrainEnergy` 10 × `EnergyCost`; `DrainShield` 25 × `Damage`. No push, as legacy `CreateEmp` | `EmpFlash`, 0.5 s |
| Cloud | the parent's `LifeTime` | over time: `Damage`. Parent velocity effect 0.01 (legacy `CreateCloudAction`) | `AcidCloud` synced; `Orb` 0.3 s, size 1. Both at half alpha |
| Web | the parent's `LifeTime` | over time: `Damage`; `SlowDown` = R | `Web` synced |

The web slows with `SlowDown`, which divides by √(target weight). Legacy used a drag field of 0.5 × R, so the converter writes twice that: it equals legacy at weight 4, and the median build weighs 2.9. The built-in `PlasmaWeb_S_1_Ammo_Web` was set to 2.5 by hand after the conversion (the converter writes 3).

#### Hit radius

k = legacy hit radius / new hit radius, at bullet size 1. The new radius is 0.25 for `Projectile` and `Rocket`, and 0.5 for `Mine` and a bullet without a prefab. A legacy box becomes a circle with half the box height: the bullet flies along the long side, so the height decides a hit. `BulletPrefab.Size` = legacy view scale / k keeps the sprite size. The view scale compensates for the transparent border of built-in images (the `energy1` core is 0.53 of its width).

| Legacy prefab | Legacy hit shape | New shape | k | `BulletPrefab` |
| --- | --- | --- | --- | --- |
| `Plasma2` | box 0.85 × 0.2 | Projectile | 0.4 | new: `plasma2`, Size 2.5 |
| `Energy1`, `Bomb` | circle 0.3 | Projectile | 1.2 | new, shared: `energy1`, Size 2.5 |
| `Bomb2` | circle 0.25 | Projectile | 1 | new: `energy1`, Size 2 |
| `Energy2` | circle 0.3 | Projectile | 1.2 | new: `hotspot1`, Size 1.25 |
| `Plasma1` | circle 0.23, centre 0.1 forward | Projectile | 0.92 | new: `plasma`, Size 1.087. The centre offset is lost |
| `Bullet` | circle 0.4 | Projectile | 1.6 | new: `ball_soft`, Size 0.625 |
| `Fragment` | circle 0.5 | Projectile | 2 | new: `fragment`, Size 0.5 |
| `FragBomb` | circle 0.5 | Projectile | 2 | new: `bomb`, Size 0.5 |
| `EnergyBall1` | circle 0.2 | Mine | 0.4 | new: `twister`, Size 3.75. One rolling sprite, not two |
| `TutorialBullet` | box 0.75 × 0.25 | Projectile | 0.5 | new: `tutorial_bullet`, Size 2 |
| `Rocket` | circle 0.35 | Rocket | 1.4 | new: `rocket`, Size 0.714, Margins 0.358 |
| `SatelliteRocket` | box 1 × 0.25 | Rocket | 0.5 | new: `rocket2`, Size 2, Margins 0.41 |
| `TutorialRocket` | box 0.75 × 0.25 | Rocket | 0.5 | new: `tutorial_bullet`, Size 2, Margins 0.326 |
| `Laser`, `Lightning`, `EnergyBeam` | ray | beam | 1 | existing `LaserBeam` (2), `LightningBolt` (5), `EnergyBeam` (6) |
| `TractorBeam` | ray | LaserBeam | 1 | new: `laser`, Size 5, Margins 1 |
| `Cloud`, `Flame` | circle 0.3 | none | 0.6 | none; body visual `RollingCloud`, `RollingFlame` |
| `EnergyField1`, `EnergyField2` | circle 0.5 | none | aura rule | none; body visual `Aura1`, `Aura2` |
| `Empty` | none | none | 1 | none |

Rocket prefabs copy the engine colour of `Rocket` (3). The runner copies three images into the folders that `ResourceLocator` reads: `Textures/ball.png` as `Textures/Bullets/ball_soft.png`, and `hotspot1.png` and `atmosphere.png` into `Textures/Effects/`.

#### Visual effects

A `PlaySfx` composite on a bullet has size = bullet scale × trigger `Size`. An area trigger uses `Size` 0.5 on a bullet of scale 2R, so the composite size is R and element sizes equal the legacy multipliers of R. The `Shake` element scales with the world size, so a shake in a bullet composite grows with the bullet scale, up to the cap of 5. Small visual differences are accepted.

| Legacy | New | Elements |
| --- | --- | --- |
| hit `FlashAdditive` | existing `Flash` (1) | — |
| hit `OrbAdditive` | `Orb` | FlashAdditive `cloud` 1, 0.2 s |
| hit `Cloud`, `Energy2` | none | no such legacy prefab: legacy shows nothing |
| explosion | existing `Explosion1` (2) | — |
| smoke explosion | `SmokeExplosion` | FlashAdditive `star` 2; Smoke `CloudWhite` × 3, 1.5, black; SmokeAdditive `CloudWhite` × 3, 1; Shake 1 |
| strong explosion | `StrongExplosion` | Shockwave `wave` 1.1; FlashAdditive `star` 2; FlashAdditive `cloud` 2; Shake 2 |
| flash | `FlashExplosion` | Flash `star` 2; FlashAdditive `star` 1, `#808080`; Shake 0.5 |
| EMP | `EmpFlash` | FlashAdditive `star` 4; FlashAdditive `star` 2, white |
| cloud | `AcidCloud` | SmokeAdditive `CloudWhite` × 3, 2.6, half alpha |
| web | `Web` | Sprite `hotspot1` 2.5 |
| `Cloud` body | `RollingCloud` | FlashAdditive `CloudWhite` 2, `TurnRate` 108; 2.5, `TurnRate` −270 |
| `Flame` body | `RollingFlame` | as `RollingCloud`, `TurnRate` 135 and −135 |
| `EnergyField1` body | `Aura1` | Sprite `atmosphere` 1 |
| `EnergyField2` body | `Aura2` | Sprite `hotspot1` 1.3 |

`TurnRate` is the total turn over the element life: the rolling values are legacy `RollingSpriteView` (0.2 and 0.5 turns per second for the cloud, 0.3 for the flame) over the mean flight, ÷ k.

#### Differences from legacy

1. Homing flight time is range / speed; legacy flew 1.2 × that.
2. The new factory varies the lifetime by the weapon random factor, so the range varies.
3. `Fireworks` lose the random colour per shot.
4. Particle prefabs (flame, cloud, energy field) are approximated. Hit shapes are circles.
5. The area modification scales the size of acid and flame bullets.
6. Stat modifications follow the new rules: bullet mass does not change the area push, and drains do not scale with the energy cost.
7. Charged lasers keep a fixed beam lifetime; legacy scaled it by 0.5 + 0.5 × charge.
8. The converter gives the tractor beam no effect. The built-in record got `PullToCenter` 50 and `SlowDown` 3 by hand after the conversion.
9. The web slows ships and drones, not missiles. It is stronger than legacy on light targets and weaker on heavy ones. Charge scales the radius and the damage of area bullets, not their lifetime.
10. The muzzle flash size is `Body.Size`, so bullets with k ≠ 1 get a flash k times the legacy one.
11. The AI reads the capability from the effects (`EnergySiphon` is `DamageEnemy`, `RepairRay` only `RepairAlly`), and the hit range is `Range` + body size for projectiles, so short-range bombs look shorter to the AI.
12. `RailGun_L_1_Ammo` lost its `FireSound` trigger by hand after the conversion: its weapon plays the same clip as `ShotSound`, so legacy played it twice.
13. Legacy played a clip at most three times per frame, so 20 `FragBomb` fragments played their fire sound three times. The bomb now plays it once.

*Tools/Database/Convert Obsolete Ammunition* ([AmmunitionConversionRunner.cs](../../../Assets/Modules/Database/Unity/Editor/AmmunitionConversionRunner.cs)) runs it on the built-in catalog. It writes the files in the Database Editor format, deletes the obsolete files, and copies three images the new records need. With no obsolete records it does nothing. [AmmunitionConverterTests](../../../Assets/Modules/Database/Tests/AmmunitionConverterTests.cs) convert the 81 former built-in records from a fixture.

### Data rules

1. Do not create new records. Use [Ammunition](Ammunition.md), which can express every class with triggers.
2. Give `Carrier`, `HomingCarrier`, `FragBomb`, and `ClusterMissile` a `CoupledAmmunitionId`. Without it they spawn nothing.
3. Give a moving bullet both `Velocity` and `Range`, or a `LifeTime`. With none of them, the bullet expires at once.
4. A `BulletPrefab` name that does not exist silently falls back to `Laser` or `Plasma2`. Check the name against `Resources/Combat/Bullets/`.
5. Keep `Impulse` below 0.5 if point defense should be able to disarm the bullet.

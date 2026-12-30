# Project Tasks

## Active / Open (database editor — `docs/database/editor.md`)
- [ ] Port `Migrate_3_4` (component-mod replacement from `Resources/DatabaseMigration/v1.3`) to `.Editor/DatabaseModel/DatabaseModel/Migration/v1/`
- [ ] `rebuild_editor.cmd`: replace the hard-coded `MSBuild.exe` path (vswhere or `dotnet build`)

## Active / Open (code generator — `docs/database/code_generator.md`)
- [ ] `DatabaseCodeGenerator` returns a non-zero exit code on schema or generation errors
- [ ] Fix `StringExtensions.ContainsKey` word-boundary check (indexes `key` instead of `source`, inverted condition)
- [ ] Emit enum `default` values as `Enum.Value`, not a quoted string, in game serializable DTOs
- [ ] Parse expression `minvalue`/`maxvalue` as floats for `float` results

## Open (expression parser — `docs/expression_parser.md`)
- [ ] Unity check of `RANDOM_ONCE`: `BattleSimulator` compiles; a Parametric bullet keeps its value (#605)

## Open (plugins — `docs/plugins.md`)
- [ ] Frontier: avatar errors — Game Center `TrySetResult(null)`, `SettingsAccount` catch; pin UniTask to `#2.5.11` (`TODO/plugin_removal.md`, "Frontier follow-up")

## Open (quests — `docs/quests.md`)
- [ ] Post the `ShipBuild.Loot` comment and close the duplicate (#235, #617; `.issues/617.md`)
- [ ] Investigate: a quest beacon stays after its quest completes and lets the player start the quest again
- [In Progress] Fleet nodes, minimal set: `Fleet.Root` node tree, build requirements, DB 1.8 migration (#428, `TODO/fleet_nodes.md`)

## Planned (battle simulator — `docs/issues/battle_simulator.md`)
- [ ] Unity check of `Weapon.MagazineFireRate`: a test mod machine gun in a legacy and a core battle (#163)
- [ ] Performance gate: set a snapshot budget or close the risk; R1 measured 0.34 ms per tick at R2 (2026-11-12) (`TODO/battle_simulator_core.md`, risk 3)
- [ ] Phase 7: repeat the network bandwidth and drift rows with real ships, with 8-bit resource precision (`TODO/battle_simulator_network.md`, "Open after the gate")
- [ ] Set the missile correction budget (300-byte placeholder) from a playable scene (`TODO/battle_simulator_network.md`, "Open after the gate")
- [ ] Phase 7: add a satellite carrier to the harness `Turrets` scene; measure copy satellite drift and predicted muzzle offset (`TODO/battle_simulator_phase5.md`, 12c finding 7)
- [ ] Core AI: read the effective engine (accelerator scale and limit, engine without energy) from `ShipState` (`TODO/battle_simulator_phase5.md`, 9c question 10)
- [In Progress] Frontier satellite features: custom mount points, steadiness, destroyable satellites with respawn (`event-horizon-frontier/TODO/satellite_mount_points.md`; phase 8 Unity check and phase 9 step 3 open)
- [ ] Unity check of core worker threads: roster battle with ship selection and `ByOrder`, exploration with guardians and outposts; beam stays on the barrel
- [ ] Unity check of `Ship.Mobility`: starbase spin, outpost, turret and hive locks, teleport immunity, a 1.7 mod with a starbase; legacy and core
- [ ] Unity check of `EnergyRechargeShareOnCooldown` / `ShieldRechargeShareOnCooldown`: ship editor rows, a test component in a legacy and a core battle
- [ ] Unity check of combat sound mixing: drone swarm noise (legacy and core), off-screen fade, pan on PC, WebGL; tune the `SoundPlayer` copy limits
- [ ] Unity check of `Satellite.Collider`: a test mod satellite with its own shapes, hit in a core battle
- [ ] Core combat scene: decide the camera whip toward a new player ship (`TODO/battle_simulator_scene.md`, step 4)
- [ ] Cost test of the AI threat cut-off (more than 30 pilots) on the new simulator; remove it if not needed (`TODO/battle_simulator_phase4.md`, Targets (7c))
- [ ] Collider questions: radius on outlines, the 8-vertex cap, the frontal shield shape model (`TODO/collider_editor.md`, Q1–Q3)
- [ ] Charged beam lifetime × (0.5 + 0.5 × charge) in legacy `BulletStats` (deferred E2, `TODO/battle_simulator_ammo_mapping.md`, G9; the core does it since phase 5, step 4f)
- [ ] Capsule hit shape for long bullets (deferred E3, `TODO/battle_simulator_ammo_mapping.md`, G10)
- [In Progress] Migration phase 6: exploration on the core (`event-horizon-frontier/TODO/exploration_main.md`); controls configuration deferred (`TODO/battle_simulator_migration.md`)
- [ ] Owner check of stationary starbases (exploration plan, step 5b): core battle with a starbase, online duel (`event-horizon-frontier/TODO/exploration_main.md`)
- [In Progress] Migration phase 7: online duel (`TODO/battle_simulator_phase7.md`); release gates and GitHub alpha deferred (`TODO/battle_simulator_migration.md`)
- [ ] Parametric ammunition in the core: Unity check with a test mod, two-device duel with `RANDOM` and `RANDOM_ONCE`, cost with about 1000 bullets (`TODO/battle_simulator_parametric.md`)
- [ ] Duel rule for `CaptureDrones` and `DriveDronesCrazy`; interim: no effect with remote owners (`TODO/battle_simulator_phase5.md`, H9)
- [ ] Duel clock pause on a network gap (deferred proposal; `TODO/battle_simulator_phase7.md`, step 8 item 4)
- [ ] Verify the tractor beam rope anchor (`autoConfigureConnectedAnchor`) in Unity (`TODO/battle_simulator_physics.md`, P4 risk 3)
- [ ] CombatSimulation.Physics P3 follow-ups: measure target-spin misses, count buffer growth events (`TODO/battle_simulator_physics.md`, "P3 closure")
- [ ] Core tractor beam redesign: a breakable rope that reels the target in; old simulator keeps the pull beam (needs owner decisions: physical or one-sided pull, break rule)
- [ ] After the new combat simulator is done: convert mod obsolete ammunition with `AmmunitionConverter` as a migration step (`TODO/battle_simulator_ammo_mapping.md`, E5)
- [ ] Rerun the single-player digest baseline after the `Impulse` data patch (#423, owner-approved change)
- [ ] After the `Impulse` commits are pushed: post the closing drafts for #423, PR #629 and editor PR #25 (`.issues/423.md`, `.pull_requests/`)
- [ ] After PR #599 merges: give the gravity bomb its own `UnitClass.GravityField` (D14)
- [In Progress] Move TODO rules into the docs; remove TODO links (shared simulator, Event Horizon, Frontier) and shared simulator development tags (`TODO/combat_simulator_comment_cleanup.md`)

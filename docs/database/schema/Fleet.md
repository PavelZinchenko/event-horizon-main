# Fleet

A fleet record describes the enemies of a quest battle: a tree of nodes that adds random and fixed ships, a level offset, and the battle rules. A quest `AttackFleet` node fights it, and a `ShowDialog` node can preview it. Only quests read fleet records.

Back to the [schema index](index.md).

## Facts

| Fact | Value |
| --- | --- |
| Item type | `18` |
| Kind | collection |
| Folder | [`Resources/Database/Quests/Fleets/`](../../../Assets/Modules/Database/Resources/Database/Quests/Fleets/) |
| Records in the built-in catalog | 7. Fleets 1 and 4 have a `SpecificShips` root, fleets 2, 3 and 5 a `RandomShips` root, fleets 10 and 15 a `Group` of both (see [Migration](#migration)). No built-in fleet sets `CombatRules`. |
| Schema | [Fleet.xml](../../../Assets/Modules/Database/.Schema/v1/Objects/Quests/Fleet.xml), [FleetNode.xml](../../../Assets/Modules/Database/.Schema/v1/Objects/Quests/FleetNode.xml), [BuildRequirement.xml](../../../Assets/Modules/Database/.Schema/v1/Objects/Quests/BuildRequirement.xml) |
| Generated class | `GameDatabase.DataModel.Fleet` ([generated](../../../Assets/Modules/Database/Scripts/GeneratedGameCode/DataModel/Fleet.cs)) |
| Runtime | [`FleetFactory`](../../../Assets/Modules/Quests/Scripts/Factory/FleetFactory.cs) (ship list), [`FleetValidator`](../../../Assets/Modules/Quests/Scripts/Factory/FleetValidator.cs) (checks), [`QuestCombatModelFacctory`](../../../Assets/Scripts/Domain/Quests/QuestCombatModelFacctory.cs) (battle), [`QuestFleet`](../../../Assets/Scripts/Legacy/Model/Military/QuestFleet.cs) (ships) |

The legacy factory `Model.Factories.Fleet` (random enemies, bosses, starbases) does not read this table.

## Fields

The record also has the [common fields](index.md#common-fields).

| Field | Type | Default / range | Meaning |
| --- | --- | --- | --- |
| `Root` | struct [FleetNode](#fleetnode-switch) | `Empty` | The ships of the fleet. An `Empty` root gives a battle without enemies. |
| `LevelBonus` | int | −10,000…10,000 | Added to the quest level. Enemy level = max(0, quest level + `LevelBonus`) ([FleetFactory.cs:45](../../../Assets/Modules/Quests/Scripts/Factory/FleetFactory.cs#L45)). Node bonuses add to it for the ship levels, but not for the AI level. |
| `CombatRules` | ref [CombatRules](CombatRules.md) | | Rules of the battle. `0`: `CombatSettings.DefaultCombatRules` ([QuestCombatModelFacctory.cs:37](../../../Assets/Scripts/Domain/Quests/QuestCombatModelFacctory.cs#L37)). |
| `Factions` | struct [FactionFilter](structures.md#factionfilter) | obsolete | Read only by the 1.8 migration. Use a `Faction` [build requirement](#buildrequirement-switch). |
| `NoRandomShips` | bool | obsolete | Read only by the 1.8 migration. |
| `SpecificShips` | ref list [ShipBuild](ShipBuild.md) | obsolete | Read only by the 1.8 migration. Use a `SpecificShips` node. |
| `CombatTimeLimit` | int | obsolete, 0…999 | Not read. No migration converts it. Use `CombatRules.TimeLimit`. |
| `LootCondition` | enum `RewardCondition` | obsolete | Not read. No migration converts it ([DB15.23](../../issues/database.md#db15-smaller-defects)). Use `CombatRules.LootCondition`. |
| `ExpCondition` | enum `RewardCondition` | obsolete | Not read. No migration converts it. Use `CombatRules.ExpCondition`. |
| `NoShipChanging` | bool | obsolete | Not read. Use `CombatRules.ShipSelection`. |
| `PlayerHasOneShip` | bool | obsolete | Not read. Use `CombatRules.ShipSelection`. |

## Structures

### FleetNode (switch)

`Type` selects the node. A node adds ships to the fleet list. The *node level* is the quest level + `Fleet.LevelBonus` + the `LevelBonus` of the node and of every parent node. A ship gets the node level, at least 0.

| Field | Type | Case | Default / range | Meaning |
| --- | --- | --- | --- | --- |
| `Type` | enum `FleetNodeType` | | `Empty` | The node. See the table below. |
| `LevelBonus` | int | all | −10,000…10,000 | Added to the level of this node and its child nodes. |
| `Shuffle` | bool | `Group`, `SpecificShips` | | Shuffles the ships that this node added, after all its children. |
| `Nodes` | struct list `FleetNode` | `Group` | | Child nodes, run in list order. |
| `Builds` | ref list [ShipBuild](ShipBuild.md) | `SpecificShips` | | Builds that are always added, in list order. The loader throws on a missing build. |
| `Amount` | expression (`level`) | `RandomShips` | `1 + MIN(3 + RANDOM_INT(0, 100) * RANDOM_INT(0, 100) / 2000, level / 3)`, ≥ 0 | Number of random ships. `level` is the node level. `RANDOM` and `RANDOM_INT` draw from the quest seed. The default gives 1 to 8 ships, like the old fleet size. |
| `Unique` | bool | `RandomShips` | | Each build appears at most once in this node. Without it, one build can appear several times. |
| `Requirement` | struct [BuildRequirement](#buildrequirement-switch) | `RandomShips` | `Empty` | The builds that the node can pick. |
| `Fleet` | ref [Fleet](Fleet.md) | `Fleet` | required | Adds the ships of the root of this fleet. Its `LevelBonus` and `CombatRules` are ignored. |

| `Type` | Value | Adds |
| --- | ---: | --- |
| `Empty` | 0 | Nothing. |
| `Group` | 1 | The ships of each child node, in order. |
| `RandomShips` | 2 | `Amount` random builds from the enemy pool that pass `Requirement`, in random order. The pool has the builds with `AvailableForEnemy` and a `Common` or `Flagship` hull ([ShipBuildQuery.cs:104](../../../Assets/Modules/Database/Scripts/Query/ShipBuildQuery.cs#L104)). When no build passes, the node adds nothing. |
| `SpecificShips` | 3 | The `Builds`. The requirement and the level filters do not apply to them. |
| `Fleet` | 4 | The ships of another fleet's `Root`. Imports nested deeper than 16 stop with an error ([FleetFactory.cs:36](../../../Assets/Modules/Quests/Scripts/Factory/FleetFactory.cs#L36)). |

### BuildRequirement (switch)

A filter on the builds of the enemy pool. `Level` is the node level. An empty `Any` fails; an empty `All` or `None` passes.

| `Type` | Value | Fields | A build passes when |
| --- | ---: | --- | --- |
| `Empty` | 0 | – | Always. |
| `Any` | 1 | `Requirements` | At least one child passes. |
| `All` | 2 | `Requirements` | All children pass. |
| `None` | 3 | `Requirements` | No child passes. |
| `Faction` | 5 | `Factions` ([FactionFilter](structures.md#factionfilter)) | The build faction (`BuildFaction`, else the hull faction) passes the filter with the fleet rule at the node level. `StarOwnersAndList` uses the quest region's faction. |
| `ShipType` | 6 | `ShipType` | The hull has this type. Only `Common` and `Flagship` are in the pool; other types never pass. |
| `ShipRarity` | 7 | `Rarity` | The hull has this rarity. |
| `SuitableForLevel` | 8 | – | The difficulty class and hull size fit the node level ([ShipBuild: Difficulty class](ShipBuild.md#difficulty-class), `GalaxySettings.ShipMinSpawnDistance`). |

## Notes

### Ship list

`FleetFactory` builds the list once per quest, with `System.Random(quest seed)` ([FleetFactory.cs:73](../../../Assets/Modules/Quests/Scripts/Factory/FleetFactory.cs#L73)).

1. Nodes run depth-first, in list order.
2. A `RandomShips` node evaluates `Amount`, filters the enemy pool with `Requirement`, picks the builds, and shuffles them. The picks come in pool order otherwise, with repeats next to each other. Each build takes the node level.
3. A `Group` or `SpecificShips` node with `Shuffle` shuffles its own ships after all its children ran.

The battle calls the ships in list order. The same seed gives the same list. The 1.8 tree gives other ships for the same seed than the old fleet fields did.

### Levels

| Value | Source | Use |
| --- | --- | --- |
| Quest level | `Quest.Level`, else the quest star's level | `CombatRules` expressions (`StarLevel`), loot scaling |
| Enemy level | Quest level + `Fleet.LevelBonus`, at least 0 | AI level |
| Node level | Quest level + `Fleet.LevelBonus` + the node bonuses on the path, at least 0 | `Amount`, `Faction` (`AllAvailable`), `SuitableForLevel`, ship level |
| Ship level | `GalaxySettings.EnemyLevel(node level ± min(10, node level / 5))`, per ship | Ship experience ([ShipExtensions.cs:118](../../../Assets/Modules/ShipConstructor/Scripts/Extensions/ShipExtensions.cs#L118)) |
| AI level | 2 × enemy level | [BehaviorTree: AI level](BehaviorTree.md#ai-level) |

`QuestFleet` builds each ship through `ShipExtensions.Create` with its own level, like random enemies. Random satellites and component upgrades follow [ShipBuild](ShipBuild.md).

### Migration

The 1.7 → 1.8 upgrader converts the old fields ([DatabaseUpgrader_7_8.cs:42](../../../Assets/Modules/Database/Scripts/Migration/v1/DatabaseUpgrader_7_8.cs#L42)). The database editor does the same.

- `NoRandomShips`: `Root` = `SpecificShips` with the old `SpecificShips` and `Shuffle`.
- Otherwise: a `RandomShips` node with `All { Faction(Factions), ShipType(Common), ShipRarity(Normal), SuitableForLevel }` and the default `Amount`. With old `SpecificShips`, `Root` = `Group` with `Shuffle`, holding the `RandomShips` node and a `SpecificShips` node; without them, the `RandomShips` node is the root.

The upgrader runs only for data older than 1.8. A dev-build mod that is already at 1.8 and still uses the old fields gets an `Empty` root; the validator reports it.

### Validation

For an editable database, the game logs a warning at startup for each problem that [`FleetValidator`](../../../Assets/Modules/Quests/Scripts/Factory/FleetValidator.cs#L19) finds:

1. A fleet that imports itself through `Fleet` nodes.
2. A `ShipType` requirement with a type other than `Common` or `Flagship`.
3. A fleet that can produce no ships at any level: no `SpecificShips` builds, and no `RandomShips` node with a build that can pass. `Amount` is not checked.

### Battle

The `AttackFleet` node starts the battle with the fleet, the quest level as `StarLevel`, the rules, and the node's `Loot` as an extra reward. The result goes to `VictoryTransition` or `FailureTransition` ([Quest: Node types](Quest.md#node-types)). Where the rules come from for other battles: [CombatRules: Where rules come from](CombatRules.md#where-rules-come-from).

`Character.Fleet` refers to this table but is not read ([DB11](../../issues/database.md#db11-schema-fields-without-runtime-effect)).

### Data rules

1. Give every fleet at least one possible ship.
2. Set battle rules through `CombatRules` (`TimeLimit`, `LootCondition`, `ExpCondition`, `ShipSelection`). The obsolete fields do nothing.
3. Built-in fleets 1 and 10 still set `LootCondition` `Never` (fleet 1 also `ExpCondition` `Never`). To keep that behavior, give them a `CombatRules` record with these values ([DB15.23](../../issues/database.md#db15-smaller-defects)).
4. A `ListOnly` faction requirement with a faction that has no matching builds at the node level gives no random ships.
5. Do not let `Fleet` nodes import each other in a loop.

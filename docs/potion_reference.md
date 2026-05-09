# Potion Reference

The skeleton declares `Player.PotionSlots = 3` but ships no `Potion` class, library, or use flow. This reference documents canonical Slay the Spire potions for an agent to implement.

## Mechanics
- Default 3 potion slots; expanded to 5 by the Potion Belt relic.
- Drop chance after a non-boss combat: ~40% base, modified by White Beast Statue (100%) and Sozu (0%).
- Potions cannot be saved between runs.
- Some potions require a target (single enemy); others are self/AoE.
- Sacred Bark relic doubles all potion effects.
- Toy Ornithopter heals 5 HP whenever a potion is used.
- Potions can be discarded for 0 effect to free a slot.

## Rarity & Drop Weights
| Rarity   | Drop Weight | Sell Price (Shop) |
|----------|-------------|-------------------|
| Common   | 65%         | 50 Gold           |
| Uncommon | 25%         | 75 Gold           |
| Rare     | 10%         | 100 Gold          |

## Class-Neutral Potions

### Common
| Name              | Target      | Effect |
|-------------------|-------------|--------|
| Block Potion      | Self        | Gain 12 Block. |
| Dexterity Potion  | Self        | Gain 2 Dexterity. |
| Energy Potion     | Self        | Gain 2 Energy. |
| Explosive Potion  | All Enemies | Deal 10 damage to ALL enemies. |
| Fear Potion       | Single      | Apply 3 Vulnerable. |
| Fire Potion       | Single      | Deal 20 damage. |
| Flex Potion       | Self        | Gain 5 Strength. At end of turn, lose 5 Strength. |
| Power Potion      | Self        | Choose 1 of 3 random Power cards to add to your hand. (Costs 0 this turn.) |
| Skill Potion      | Self        | Choose 1 of 3 random Skill cards to add to your hand. (Costs 0 this turn.) |
| Speed Potion      | Self        | Gain 5 Dexterity. At end of turn, lose 5 Dexterity. |
| Strength Potion   | Self        | Gain 2 Strength. |
| Swift Potion      | Self        | Draw 3 cards. |
| Weak Potion       | Single      | Apply 3 Weak. |

### Uncommon
| Name                  | Target | Effect |
|-----------------------|--------|--------|
| Ancient Potion        | Self   | Gain 1 Artifact. |
| Attack Potion         | Self   | Choose 1 of 3 random Attack cards to add to your hand. (Costs 0 this turn.) |
| Colorless Potion      | Self   | Choose 1 of 3 random Colorless cards to add to your hand. (Costs 0 this turn.) |
| Distilled Chaos       | Self   | Play the top 3 cards of your draw pile. |
| Duplication Potion    | Self   | This turn, your next card is played twice. |
| Elixir                | Self   | Exhaust any number of cards in your hand. |
| Essence of Steel      | Self   | Gain 4 Plated Armor. |
| Gambler's Brew        | Self   | Discard any number of cards. Draw that many cards. |
| Liquid Bronze         | Self   | Gain 3 Thorns. |
| Liquid Memories       | Self   | Choose 1 card in your discard pile and return it to your hand. It costs 0 this turn. |
| Regen Potion          | Self   | Gain 5 Regen. |

### Rare
| Name                  | Target | Effect |
|-----------------------|--------|--------|
| Cultist Potion        | Self   | Gain 1 Ritual. |
| Entropic Brew         | Self   | Fill all empty potion slots with random potions. |
| Fairy in a Bottle     | Auto   | When you would die, instead heal to 30% Max HP. (Cannot use manually.) |
| Fruit Juice           | Self   | Gain 5 Max HP. (Can be used outside of combat.) |
| Smoke Bomb            | Auto   | Escape from a non-boss combat. (No rewards.) |
| Sneckos Bottle        | Self   | Draw 5 cards. Randomize their costs. |

## Class-Specific Potions

### Ironclad
| Name                | Effect |
|---------------------|--------|
| Blood Potion        | Heal 20% Max HP. |
| Heart of Iron       | Gain 8 Metallicize. |

### Silent
| Name                  | Effect |
|-----------------------|--------|
| Poison Potion         | Apply 6 Poison to a target. |
| Cunning Potion        | Add 3 Shivs to your hand. (Costs 0 this turn.) |
| Ghost in a Jar        | Gain 1 Intangible. |

### Defect
| Name                  | Effect |
|-----------------------|--------|
| Focus Potion          | Gain 2 Focus. |
| Potion of Capacity    | Gain 2 Orb slots. |
| Essence of Darkness   | Channel 1 Dark for each orb slot. |

### Watcher
| Name                  | Effect |
|-----------------------|--------|
| Bottled Miracle       | Add 2 Miracles to your hand. |
| Stance Potion         | Choose Wrath or Calm stance. |
| Ambrosia              | Enter Divinity stance. |

## Implementation Notes for Agents
- A `Potion` data class should hold: `Id`, `Name`, `Description`, `Rarity`, `TargetType` (None / Self / SingleEnemy / AllEnemies / Choice), and an `Apply(CombatContext, ICombatant?, Player)` method (or an `IPotionEffect` list, mirroring `ICardEffect`).
- Potion library should follow the same factory pattern as `CardLibrary` / `RelicLibrary`.
- Potions can be used **outside combat** for some effects (Fruit Juice, Blood Potion). The Player needs a `UsePotion(int slot, ...)` method that works in both contexts.
- Reward drop logic should hook `CombatEndedEvent` and roll on the rarity weight table.

## Implemented in Skeleton
- None. All potion content is stubbed.

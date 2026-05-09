# Card Reference

Cards are defined as data + behavior in `SpireSkeleton.Core.Cards.Definitions`. Each card has a list of `ICardEffect` instances applied in order when the card is played.

## Card Types
| Type   | Color   | Behavior |
|--------|---------|----------|
| Attack | Red     | Deal damage. Triggers on-attack effects. |
| Skill  | Green   | Block, draw, buff, utility. |
| Power  | Purple  | Persistent effect for the rest of combat. Played card vanishes. |
| Status | Gray    | Useless cards forced into deck/hand by enemies. |
| Curse  | Black   | Cannot be played; usually has a passive penalty. |

## Rarity
| Rarity   | Color  | Reward Frequency |
|----------|--------|------------------|
| Basic    | Gray   | Starting deck only |
| Common   | White  | 60% |
| Uncommon | Yellow | 37% |
| Rare     | Orange | 3% |
| Special  | Cyan   | Event-only |
| Curse    | Black  | Penalty only |

## Card Targets
| Target Type   | Used By |
|---------------|---------|
| None          | Powers and self-buff skills |
| Self          | Block / status-on-self |
| SingleEnemy   | Most attacks |
| AllEnemies    | AoE attacks |
| RandomEnemy   | Roulette effects |

## Ironclad Card Catalog (canonical reference)

### Basic
| Name   | Cost | Type   | Description |
|--------|------|--------|-------------|
| Strike | 1    | Attack | Deal 6 damage. (+9) |
| Defend | 1    | Skill  | Gain 5 Block. (+8) |
| Bash   | 2    | Attack | Deal 8 damage. Apply 2 Vulnerable. (+10/+3 Vuln) |

### Common
| Name           | Cost | Type   | Description |
|----------------|------|--------|-------------|
| Anger          | 0    | Attack | Deal 6 (+8) damage. Add a copy to discard. |
| Armaments      | 1    | Skill  | Gain 5 Block. Upgrade a card in your hand for the rest of combat. |
| Body Slam      | 1→0  | Attack | Deal damage equal to your Block. |
| Clash          | 0    | Attack | Can only be played if your hand has only attacks. Deal 14 (+18) damage. |
| Cleave         | 1    | Attack | Deal 8 (+11) damage to ALL enemies. |
| Clothesline    | 2    | Attack | Deal 12 (+14) damage. Apply 2 (+3) Weak. |
| Flex           | 0    | Skill  | Gain 2 (+4) Strength. At end of turn, lose 2 (+4) Strength. |
| Havoc          | 1→0  | Skill  | Play the top card of your draw pile and exhaust it. |
| Headbutt       | 1    | Attack | Deal 9 (+12) damage. Place a card from your discard on top of your draw pile. |
| Heavy Blade    | 2    | Attack | Deal 14 (+18) damage. Strength affects this card 3 (+5) times. |
| Iron Wave      | 1    | Attack | Deal 5 (+7) damage. Gain 5 (+7) Block. |
| Perfected Strike | 2  | Attack | Deal 6 damage. Deals 2 (+3) additional damage for ALL Strikes in deck. |
| Pommel Strike  | 1    | Attack | Deal 9 (+10) damage. Draw 1 (+2) card. |
| Shrug It Off   | 1    | Skill  | Gain 8 (+11) Block. Draw 1 card. |
| Sword Boomerang | 1   | Attack | Deal 3 damage to a random enemy 3 (+4) times. |
| Thunderclap    | 1    | Attack | Deal 4 (+7) damage and apply 1 Vulnerable to ALL enemies. |
| True Grit      | 1    | Skill  | Gain 7 (+9) Block. Exhaust a random card from your hand. |
| Twin Strike    | 1    | Attack | Deal 5 (+7) damage twice. |
| Warcry         | 0    | Skill  | Draw 1 (+2) cards. Place a card from your hand on top of your draw pile. Exhaust. |
| Wild Strike    | 1    | Attack | Deal 12 (+17) damage. Shuffle a Wound into your draw pile. |

### Uncommon
| Name             | Cost | Type   | Description |
|------------------|------|--------|-------------|
| Battle Trance    | 0    | Skill  | Draw 3 (+4) cards. You cannot draw additional cards this turn. |
| Blood for Blood  | 4→3  | Attack | Costs 1 less for each time you have lost HP this combat. Deal 18 (+22) damage. |
| Bloodletting     | 0    | Skill  | Lose 3 HP. Gain 2 (+3) Energy. |
| Burning Pact     | 1    | Skill  | Exhaust 1 card. Draw 2 (+3) cards. |
| Carnage          | 2    | Attack | Ethereal. Deal 20 (+28) damage. |
| Combust          | 1    | Power  | At end of turn, lose 1 HP and deal 5 (+7) damage to ALL enemies. |
| Dark Embrace     | 2→1  | Power  | Whenever a card is exhausted, draw 1 card. |
| Disarm           | 1    | Skill  | Enemy loses 2 (+3) Strength. Exhaust. |
| Dropkick         | 1    | Attack | Deal 5 (+8) damage. If target is Vulnerable, gain 1 Energy and draw 1 card. |
| Dual Wield       | 1    | Skill  | Create a copy of an Attack/Power card in your hand. |
| Entrench         | 2→1  | Skill  | Double your Block. |
| Evolve           | 1    | Power  | Whenever you draw a Status, draw 1 (+2) cards. |
| Feel No Pain     | 1    | Power  | Whenever a card is exhausted, gain 3 (+4) Block. |
| Fire Breathing   | 1    | Power  | Whenever you draw a Status or Curse, deal 6 (+10) damage to ALL enemies. |
| Flame Barrier    | 2    | Skill  | Gain 12 (+16) Block. Deal 4 (+6) damage to attackers this turn. |
| Ghostly Armor    | 1    | Skill  | Ethereal. Gain 10 (+13) Block. |
| Hemokinesis      | 1    | Attack | Lose 2 HP. Deal 15 (+20) damage. |
| Infernal Blade   | 1→0  | Skill  | Add a random Attack to your hand. It costs 0 this turn. Exhaust. |
| Inflame          | 1    | Power  | Gain 2 (+3) Strength. |
| Intimidate       | 0    | Skill  | Apply 1 (+2) Weak to ALL enemies. Exhaust. |
| Metallicize      | 1    | Power  | At end of turn, gain 3 (+4) Block. |
| Power Through    | 1    | Skill  | Add 2 Wounds to your hand. Gain 15 (+20) Block. |
| Pummel           | 1    | Attack | Deal 2 damage 4 (+5) times. Exhaust. |
| Rage             | 0    | Skill  | When you play an attack this turn, gain 3 (+5) Block. |
| Rampage          | 1    | Attack | Deal 8 damage. Each time it is played, increases damage by 5 (+8). |
| Reckless Charge  | 0    | Attack | Deal 7 (+10) damage. Shuffle a Dazed into your draw pile. |
| Rupture          | 1    | Power  | Whenever you lose HP from a card, gain 1 (+2) Strength. |
| Searing Blow     | 2    | Attack | Deal 12 damage. Can be upgraded any number of times. |
| Second Wind      | 1    | Skill  | Exhaust all non-attack cards in your hand and gain 5 (+7) Block per card. |
| Seeing Red       | 1→0  | Skill  | Gain 2 Energy. Exhaust. |
| Sentinel         | 1    | Skill  | Gain 5 (+8) Block. If exhausted, gain 2 (+3) Energy. |
| Sever Soul       | 2    | Attack | Exhaust all non-attack cards in your hand. Deal 16 (+22) damage. |
| Shockwave        | 2    | Skill  | Apply 3 (+5) Weak and Vulnerable to ALL enemies. Exhaust. |
| Spot Weakness    | 1    | Skill  | If enemy is intending to attack, gain 3 (+4) Strength. |
| Uppercut         | 2    | Attack | Deal 13 (+13) damage. Apply 1 (+2) Weak. Apply 1 (+2) Vulnerable. |
| Whirlwind        | X    | Attack | Deal 5 (+8) damage to ALL enemies X times. |

### Rare
| Name             | Cost | Type   | Description |
|------------------|------|--------|-------------|
| Barricade        | 3→2  | Power  | Block is not removed at start of turn. |
| Berserk          | 0    | Power  | Gain 2 Vulnerable. At start of turn, gain 1 (+2) Energy. |
| Bludgeon         | 3    | Attack | Deal 32 (+42) damage. |
| Brutality        | 0    | Power  | At start of turn, lose 1 HP and draw 1 (+2) cards. (Innate when upgraded.) |
| Corruption       | 3→2  | Power  | Skills cost 0. When you play a skill, exhaust it. |
| Demon Form       | 3    | Power  | At start of turn, gain 2 (+3) Strength. |
| Double Tap       | 1    | Skill  | This turn your next (next 2) attack is played twice. |
| Exhume           | 1    | Skill  | Put a card from your exhaust pile into your hand. Exhaust. |
| Feed             | 1    | Attack | Deal 10 (+12) damage. If kills, raise Max HP by 3 (+4). Exhaust. |
| Fiend Fire       | 2    | Attack | Exhaust all cards in your hand. Deal 7 (+10) damage for each card exhausted. Exhaust. |
| Immolate         | 2    | Attack | Deal 21 (+28) damage to ALL enemies. Add a Burn to your discard pile. |
| Impervious       | 2    | Skill  | Gain 30 (+40) Block. Exhaust. |
| Juggernaut       | 2    | Power  | Whenever you gain Block, deal 5 (+7) damage to a random enemy. |
| Limit Break      | 1    | Skill  | Double your Strength. Exhaust. (Not exhausted when upgraded.) |
| Offering         | 0    | Skill  | Lose 6 HP. Gain 2 Energy. Draw 3 (+5) cards. Exhaust. |
| Reaper           | 2    | Attack | Deal 4 (+5) damage to ALL enemies. Heal HP for unblocked damage. Exhaust. |

## Implemented in Skeleton
- Strike (Basic)
- Defend (Basic)
- Bash (Basic)
- Anger (Common)
- Iron Wave (Common)
- Pommel Strike (Common)
- Cleave (Common)
- Shrug It Off (Common)
- Body Slam (Common)
- Inflame (Uncommon)
- Demon Form (Rare)

The remaining cards are described above as a reference for content expansion.

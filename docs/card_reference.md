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

## Other Classes — Starting Decks and Class Themes

The skeleton ships only Ironclad. The other three classes are documented here so an agent extending content has accurate starting points.

### Silent (poison / shiv / discard)
Starting HP: 70. Starting Energy: 3. Starting Hand Size: 5. Starting Relic: Ring of the Snake (draw 2 extra cards on first turn).
Starting Deck (10 cards):
- 5x Strike (Attack, Cost 1, deal 6)
- 5x Defend (Skill, Cost 1, gain 5 Block)
- 1x Neutralize (Attack, Cost 0, deal 3 + apply 1 Weak)
- 1x Survivor (Skill, Cost 1, gain 8 Block, discard 1 card)

Notable Silent mechanics:
- Shiv: 0-cost colorless attacks generated by various skills (Cloak and Dagger, Blade Dance).
- Poison: stacks; deals damage at start of bearer's turn, decays by 1 each tick.
- Discard synergies (Reflex, Tactician, Acrobatics).

### Defect (orbs / focus)
Starting HP: 75. Starting Energy: 3. Starting Hand Size: 5. Starting Relic: Cracked Core (channel a Lightning orb at start of combat).
Starting Deck (10 cards):
- 4x Strike (Attack, Cost 1, deal 6)
- 4x Defend (Skill, Cost 1, gain 5 Block)
- 1x Zap (Skill, Cost 1, channel a Lightning orb)
- 1x Dualcast (Skill, Cost 1, evoke your next orb twice)

Notable Defect mechanics:
- Orbs: 4 types (Lightning 3 dmg / Frost 2 Block / Dark scaling damage / Plasma 1 Energy). Orb slots default 3.
- Focus: status effect that increases all orb effectiveness by stack count.
- Channel: add an orb to the rightmost slot; if full, evokes the leftmost first.
- Evoke: trigger the leftmost orb's "evoke" effect and remove it.

### Watcher (stances / scry / mantra)
Starting HP: 72. Starting Energy: 3. Starting Hand Size: 5. Starting Relic: Pure Water (add 1 Miracle to hand at start of combat).
Starting Deck (10 cards):
- 4x Strike (Attack, Cost 1, deal 6)
- 4x Defend (Skill, Cost 1, gain 5 Block)
- 1x Eruption (Attack, Cost 2, deal 9 + enter Wrath)
- 1x Vigilance (Skill, Cost 2, gain 8 Block + enter Calm)

Notable Watcher mechanics:
- Stances: Calm (gain 2 Energy when leaving), Wrath (deal & take 2x damage), Divinity (3x damage + 3 Energy at start of turn). Default stance is None.
- Mantra: stack count; at 10 Mantra, enter Divinity for 1 turn.
- Scry: look at top N cards of draw pile; choose any to discard.
- Retain: cards marked Retain are not discarded at end of turn.

## Status Cards (forced into hand or pile by enemies/effects)
| Name      | Cost       | Effect when in hand or pile |
|-----------|------------|------------------------------|
| Slimed    | 1          | Exhausts when played. No other effect. |
| Wound     | Unplayable | Sits in hand. Cannot be played. |
| Dazed     | Unplayable | Ethereal: exhausts at end of turn if not played. |
| Burn      | Unplayable | At end of turn, deal 2 damage to player (Burn+: 4). Exhausts when drawn from end-of-turn discard. |
| Void      | Unplayable | Ethereal. When drawn, lose 1 Energy. |

## Curse Cards
| Name             | Effect |
|------------------|--------|
| Ascender's Bane  | Unplayable. Ethereal. Cannot be removed. |
| Clumsy           | Unplayable. Ethereal. |
| Curse of the Bell| Unplayable. Cannot be removed. |
| Decay            | Unplayable. At end of turn, deal 2 damage to player. |
| Doubt            | Unplayable. At end of turn, gain 1 Weak. |
| Injury           | Unplayable. |
| Necronomicurse   | Unplayable. Cannot be removed. Returned to hand if exhausted. |
| Normality        | Unplayable. Cannot play more than 3 cards this turn. |
| Pain             | Unplayable. While in hand, lose 1 HP whenever you play a card. |
| Parasite         | Unplayable. When transformed/removed, lose 3 Max HP. |
| Pride            | Innate. At end of turn, place a copy on top of your draw pile. |
| Regret           | Unplayable. At end of turn, lose 1 HP for each card in your hand. |
| Shame            | Unplayable. At end of turn, gain 1 Frail. |
| Writhe           | Innate. Unplayable. |

## Colorless / Special Cards (any class)
Card pool offered by Question Card relic, Prismatic Shard relic, etc.

| Name             | Cost | Type   | Description |
|------------------|------|--------|-------------|
| Bandage Up       | 0    | Skill  | Heal 4 (+6) HP. Exhaust. |
| Blind            | 0    | Skill  | Apply 2 (+4) Weak. |
| Dark Shackles    | 0    | Skill  | Enemy loses 9 (+15) Strength for the rest of this turn. Exhaust. |
| Deep Breath      | 0    | Skill  | Shuffle your discard pile into your draw pile. Draw 1 (+2) cards. |
| Discovery        | 1→0  | Skill  | Choose 1 of 3 random cards. It costs 0 this turn. Exhaust. |
| Finesse          | 0    | Skill  | Gain 2 (+4) Block. Draw 1 card. |
| Flash of Steel   | 0    | Attack | Deal 3 (+6) damage. Draw 1 card. |
| Forethought      | 0    | Skill  | Place a card from your hand on the bottom of your draw pile. It costs 0 until played. |
| Good Instincts   | 0    | Skill  | Gain 6 (+9) Block. |
| Impatience       | 0    | Skill  | If your hand has no Attacks, draw 2 (+3) cards. |
| Mind Blast       | 2→1  | Attack | Innate. Deal damage equal to your draw pile size. |
| Panacea          | 0    | Skill  | Gain 1 (+2) Artifact. Exhaust. |
| Panic Button     | 0    | Skill  | Gain 30 (+40) Block. You cannot gain Block this turn. Exhaust. |
| Trip             | 0    | Skill  | Apply 2 (+4) Vulnerable. |
| Apotheosis       | 2→1  | Skill  | Upgrade ALL of your cards for the rest of combat. Exhaust. |
| Chrysalis        | 2    | Skill  | Add 3 (+5) random Skills into your draw pile. They cost 0 this turn. Exhaust. |
| Hand of Greed    | 2    | Attack | Deal 20 (+25) damage. If Fatal, gain 20 (+25) Gold. |
| Master of Strategy| 0   | Skill  | Draw 3 (+4) cards. Exhaust. |
| Metamorphosis    | 2    | Skill  | Add 3 (+5) random Attacks into your draw pile. They cost 0 this turn. Exhaust. |
| Sadistic Nature  | 0    | Power  | Whenever you apply a debuff to an enemy, deal 5 (+7) damage. |
| The Bomb         | 2    | Skill  | At end of 3 turns, deal 40 (+50) damage to ALL enemies. |
| Transmutation    | X    | Skill  | Add X random Colorless cards into your hand. They cost 0 this turn. Exhaust. |
| Violence         | 0    | Skill  | Place 3 (+4) random Attacks from your draw pile into your hand. Exhaust. |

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

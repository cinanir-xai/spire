# Event Reference

Random events appear in `?` (Event) and `Unknown` rooms. Each event presents 1–3 narrative options with mechanical effects. The skeleton currently has a single hardcoded event (`EventScreen`); this reference documents the canonical pool an agent can implement.

## Event Selection
- Each act has its own event pool.
- An event cannot repeat within the same run.
- Some events are gated (require certain HP, gold, deck composition).

## Act 1 Events

| Name              | Outcome Choices |
|-------------------|-----------------|
| Big Fish          | (a) Eat: heal 100% Max HP and become Cursed (gain 1 Regret). (b) Banana: heal 33% Max HP. (c) Box: gain a relic. |
| The Cleric        | (a) Heal: pay 35 gold to heal 15 HP. (b) Purify: pay 50 gold to remove a card. (c) Leave. |
| Dead Adventurer   | Roll: (a) Search and risk Lagavulin (HP 109, 30/50/70% chance per attempt). Reward: gold + relic + card. (b) Leave. |
| Golden Idol       | Steal: (a) Outrun (lose 25% Max HP). (b) Smash and Grab (random debuff). (c) Hide (lose 25 gold). Or (d) Leave. |
| Hypnotizing Mushrooms | Fight 3 Fungi Beasts. Or (b) Eat them (gain Max HP, gain a Curse). |
| Living Wall       | (a) Forget: remove a card. (b) Change: transform a card. (c) Grow: upgrade a card. |
| Mushrooms         | Fight 2 Fungi Beasts and 1 Spike Slime (S). |
| Scrap Ooze        | (a) Reach inside: 25%/50%/75%/100% chance to take damage; on success gain a relic. (b) Leave. |
| Shining Light     | (a) Enter: take 30% Max HP damage, upgrade 2 random cards. (b) Leave. |
| The Ssssserpent   | (a) Pay: lose 175 gold, gain a relic. (b) Refuse: gain a Curse. |
| World of Goop     | (a) Gather: gain 75 gold but take 11 damage. (b) Leave. |

## Act 2 Events

| Name              | Outcome Choices |
|-------------------|-----------------|
| Augmenter         | (a) Become test subject: transform 2 cards into Colorless. (b) Get Mutagens: gain 3 random Power cards (lose 1 Energy this combat each). (c) Leave: gain a Colorless rare relic. |
| Colosseum         | Fight 1 enemy. Boss-tier reward. |
| Council of Ghosts | (a) Become a ghost: lose 50% Max HP, gain 5 Apparition cards. (b) Leave. |
| Cursed Tome       | Read 4 chapters losing HP each, then choose: keep it (Necronomicon relic), or refuse. |
| Drug Dealer       | (a) Inhale: transform a card into a Curse. (b) Trip: lose 10% Max HP, transform a card to Colorless. (c) Leave. |
| Forgotten Altar   | If you have Golden Idol: (a) Sacrifice idol: gain 5 Max HP. (b) Defile: lose Idol, lose 25% Max HP, gain Curse. Or skip. |
| The Joust         | Bet 50 gold on Murderer (1:3 odds) or Owner (1:5 odds). |
| Knowing Skull     | Pay HP for various rewards (gold, potion, card, relic). |
| Library           | (a) Read: lose 25% Max HP, get a free Colorless card choice. (b) Skip: gain a random potion. |
| Masked Bandits    | Fight 3 Bandits (Pointy / Romeo / Bear). Or (b) Pay all gold to leave. |
| The Mausoleum     | (a) Open: gain a relic + 2 Curses. (b) Leave. |
| Nest              | Fight 4 Mugger enemies. Or (b) Stay (gain 99 gold). |
| Old Beggar        | (a) Pay 75 gold: remove a card. (b) Leave. |
| The Vampires      | (a) Drink: replace all Strikes with Bites (deal 7, heal 2). Lose 30% current HP. (b) Refuse. |

## Act 3 Events

| Name              | Outcome Choices |
|-------------------|-----------------|
| Falling           | When 3+ cards in hand, place 1 of each type (Attack/Skill/Power) on top of draw pile. |
| Mind Bloom        | (a) Hot Skull: enter Combat. (b) Beneficial Mind: gain 999 gold. (c) Death Defied: gain a relic + Curse. |
| The Moai Head     | (a) Pray: heal 100% Max HP, lose all gold. (b) Smash: gain Golden Idol if not owned. |
| Mysterious Sphere | Roll: (a) Open and fight a strong elite. (b) Leave. |
| Sensory Stone     | Choose 1 of 3 random Colorless cards. |
| Tomb of Lord Red Mask | (a) Bow: gain Red Mask relic; lose all gold. (b) Skip. |
| Winding Halls     | (a) Get lost: lose 30% Max HP, gain 2 Madness. (b) Forget: remove a card. (c) Quick: take 7 damage. |
| Wheel of Change   | Random outcome: gain 100 gold / heal 25% Max HP / take 10% Max HP / gain a Curse / gain a relic. |

## Cross-Act / Shrines (any act)
| Name              | Outcome Choices |
|-------------------|-----------------|
| Bonfire Spirits   | Sacrifice a card to gain a small reward (potion, relic, gold, heal) based on the card's type. |
| Designer In-Spire | Pay gold for any combination: upgrade a card, remove a card, transform a card. |
| Duplicator        | (a) Duplicate one card in your deck. (b) Leave. |
| Face Trader       | (a) Touch the face: gain a relic, take 8 damage. (b) Leave. |
| Fountain of Cleansing | Removes all Curses from your deck. |
| Golden Shrine     | Gain 100 gold, take 1 random Curse. |
| Lab               | Gain 3 random potions (rolled at this floor). |
| Match and Keep    | Memory minigame. Match pairs of cards to add them to your deck. |
| N'loth            | (a) Trade a relic for a random rarer relic. (b) Leave. |
| Purifier          | Free card removal. |
| Transmogrifier    | Transform a card into a different random card of the same rarity. |
| Upgrade Shrine    | Upgrade one card for free. |
| We Meet Again     | Give a card / potion / 50+ gold for a relic. |
| The Woman in Blue | Pay 20/40/60 gold for 1/2/3 random potions. |

## Implementation Notes
- Each event should be an `IEvent` or `EventDefinition` with:
  - `Id`, `Name`, `IntroText`
  - `Choices: List<EventChoice>`
  - Each `EventChoice` has `Label`, `Condition` (optional gate), `Outcome` (effect on `RunContext`).
- Outcome effects can include: gain/lose gold, gain/lose HP, modify deck (add/remove/upgrade/transform card), gain a relic, gain a Curse, start a combat, gain a potion.
- Events should be drawn from the act-appropriate pool and tracked in `RunContext` to prevent repeats.

## Implemented in Skeleton
- Single hardcoded "Strange Encounter" event in `EventScreen.cs` offering: gain 25 gold + lose 5 HP, OR refuse.
- No event pool, no act-specific events, no gating, no anti-repeat tracking.

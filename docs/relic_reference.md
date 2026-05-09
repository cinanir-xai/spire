# Relic Reference

Relics live in `SpireSkeleton.Core.Relics.Definitions`. Each relic subscribes to game events via the `EventBus` to express its triggers.

## Tiers
| Tier      | Source                              |
|-----------|-------------------------------------|
| Starter   | Granted by class on run start       |
| Common    | Combat reward, shop                 |
| Uncommon  | Combat reward, elite reward, shop   |
| Rare      | Elite reward, shop, rare drop       |
| Boss      | Boss reward (one per act)           |
| Event     | Event encounter only                |
| Shop      | Shop only                           |

## Triggering
Relics implement `Subscribe(EventBus events, RunContext run)` and listen for events such as:
- `CombatStartedEvent`
- `CombatEndedEvent`
- `TurnStartedEvent` / `TurnEndedEvent`
- `CardPlayedEvent`
- `CardExhaustedEvent`
- `DamageDealtEvent`
- `EnemyKilledEvent`
- `RoomEnteredEvent`

## Starter Relics (canonical)
| Class    | Relic              | Effect |
|----------|--------------------|--------|
| Ironclad | Burning Blood     | At end of combat, heal 6 HP. |
| Silent   | Ring of the Snake | Draw 2 additional cards on first turn. |
| Defect   | Cracked Core      | Channel a Lightning orb at start of combat. |
| Watcher  | Pure Water        | Add a Miracle to your hand at start of combat. |

## Common Relics (full list)
| Name                | Effect |
|---------------------|--------|
| Akabeko             | First Attack each combat deals 8 additional damage. |
| Anchor              | Start each combat with 10 Block. |
| Ancient Tea Set     | First Combat each Rest gives +2 Energy on first turn. |
| Art of War          | If no Attack played last turn, gain 1 Energy this turn. |
| Bag of Marbles      | Apply 1 Vulnerable to all enemies at combat start. |
| Bag of Preparation  | Draw 2 additional cards on first turn. |
| Blood Vial          | Heal 2 HP at the start of each combat. |
| Bronze Scales       | Whenever you take damage, deal 3 damage back. |
| Centennial Puzzle   | First time you lose HP each combat, draw 3 cards. |
| Ceramic Fish        | Whenever you add a card to your deck, gain 9 Gold. |
| Dream Catcher       | When resting, you may add a card to your deck. |
| Happy Flower        | Every 3rd turn, gain 1 Energy. |
| Juzu Bracelet       | Regular Combat encounters no longer occur. (Reduces map combats.) |
| Lantern             | Gain 1 Energy on first turn of combat. |
| Maw Bank            | Gain 12 Gold whenever you climb a floor (not after Shop). |
| Meat on the Bone    | If your HP is at or below 50% at end of combat, heal 12 HP. |
| Mercury Hourglass   | Deal 3 damage to ALL enemies at start of each turn. |
| Molten Egg          | Upgrade Attacks added to your deck. |
| Nunchaku            | Every 10th attack, gain 1 Energy. |
| Oddly Smooth Stone  | Start each combat with 1 Dexterity. |
| Omamori             | Negates the next 2 Curses you encounter. |
| Orichalcum          | If you end turn with no Block, gain 6 Block. |
| Pen Nib             | Every 10th Attack deals double damage. |
| Potion Belt         | Upon pickup, gain 2 potion slots. |
| Preserved Insect    | Elite enemies have 25% less HP. |
| Regal Pillow        | Heal an additional 15 HP when resting. |
| Smiling Mask        | Card Removal Service in shops always costs 50 Gold. |
| Strawberry          | Upon pickup, raise Max HP by 7. |
| The Boot            | Damage that would deal less than 5 deals 5 instead. |
| Tiny Chest          | Every 4th Unknown Room becomes a Treasure room. |
| Toy Ornithopter     | Whenever you use a potion, heal 5 HP. |
| Vajra               | Start each combat with 1 Strength. |
| War Paint           | Upgrade 2 random Skills. |
| Whetstone           | Upgrade 2 random Attacks. |

## Uncommon Relics (selection)
| Name                | Effect |
|---------------------|--------|
| Bottled Flame       | At combat start, the chosen Attack starts in your hand. |
| Bottled Lightning   | At combat start, the chosen Skill starts in your hand. |
| Bottled Tornado     | At combat start, the chosen Power starts in your hand. |
| Damaru              | At start of turn, gain 1 Mantra. |
| Data Disk           | Start each combat with 1 Focus. |
| Dodecahedron        | If at full HP, deal 50% more damage. |
| Frozen Egg          | Upgrade all Powers added to your deck. |
| Gremlin Horn        | Whenever an enemy dies, gain 1 Energy and draw 1 card. |
| Horn Cleat          | At second turn of combat, gain 14 Block. |
| Ink Bottle          | Every 10 cards played, draw 1 card. |
| Kunai               | Every 3 Attacks played in a turn, gain 1 Dexterity. |
| Letter Opener       | Every 3 Skills played in a turn, deal 5 damage to ALL enemies. |
| Mummified Hand      | Whenever you play a Power, a random card in hand costs 0 this turn. |
| Ornamental Fan      | Every 3 Attacks played in a turn, gain 4 Block. |
| Pantograph          | At start of boss combat, heal 25 HP. |
| Pear                | Raise Max HP by 10. |
| Question Card       | Card rewards have one additional choice. |
| Singing Bowl        | "Add a card to your deck" rewards offer +2 Max HP. |
| Strike Dummy        | Strike cards deal 3 additional damage. |
| Sundial             | Every 3 shuffles, gain 2 Energy. |
| The Courier         | Shop prices reduced by 20% and refresh on shop entry. |

## Rare Relics (selection)
| Name             | Effect |
|------------------|--------|
| Bird-Faced Urn   | Whenever you play a Power, heal 2 HP. |
| Calipers         | At start of turn, lose 15 Block instead of all Block. |
| Captain's Wheel  | At third turn of combat, gain 18 Block. |
| Dead Branch      | Whenever you Exhaust a card, add a random card to your hand. |
| Du-Vu Doll       | For each Curse, start each combat with +1 Strength. |
| Fossilized Helix | Once per combat, prevent debuffs. |
| Gambling Chip    | At start of each combat, discard any number of cards then draw that many. |
| Ginger           | Cannot become Weak. |
| Girya            | Add 1 to a relic counter. After 3 uses, gain Strength permanently. |
| Ice Cream        | Energy is now conserved between turns. |
| Incense Burner   | Every 6 turns, gain 1 Intangible. |
| Lizard Tail      | When you would die, heal to 50% HP instead. (Once per run.) |
| Mango            | Raise Max HP by 14. |
| Old Coin         | Gain 300 Gold. |
| Peace Pipe       | At rest sites, you may remove a card from your deck. |
| Pocketwatch      | When you play 3 or fewer cards in a turn, draw 5 cards next turn. |
| Prayer Wheel     | Card rewards have an additional card. |
| Shovel           | At rest sites, you may dig (gain a Relic). |
| Stone Calendar   | After 7 turns, deal 52 damage to ALL enemies. |
| Thread and Needle| Start each combat with 4 Plated Armor. |
| Torii            | Damage of 5 or less is reduced to 1. |
| Tungsten Rod     | Reduce all damage by 1. |
| Turnip           | You can no longer become Frail. |
| Unceasing Top    | While your hand is empty, draw a card. |
| Wing Boots       | You may ignore one path requirement (3 charges). |

## Boss Relics (selection)
Boss relics carry strong tradeoffs.

| Name              | Effect |
|-------------------|--------|
| Astrolabe         | Upon pickup, transform 3 cards. They are then Upgraded. |
| Black Star        | Elite rooms always reward 2 relics. |
| Busted Crown      | Gain 1 Energy. Card rewards have 2 fewer choices. |
| Calling Bell      | Gain 3 cursed cards and a special relic. |
| Coffee Dripper    | Gain 1 Energy. You can no longer Rest. |
| Cursed Key        | Gain 1 Energy. Whenever you open a non-boss chest, gain a Curse. |
| Ectoplasm         | Gain 1 Energy. You cannot gain Gold. |
| Empty Cage        | Upon pickup, remove 2 cards from your deck. |
| Fusion Hammer     | Gain 1 Energy. You can no longer Smith at rest sites. |
| Pandora's Box     | Transform all Strikes and Defends. |
| Philosopher's Stone | Gain 1 Energy. All enemies start with 1 Strength. |
| Runic Dome        | Gain 1 Energy. You cannot see enemy Intents. |
| Runic Pyramid     | At end of turn, you no longer discard your hand. |
| Sacred Bark       | Potions are doubled in effect. |
| Slaver's Collar   | In combats with 1 enemy, gain 1 Energy. |
| Snecko Eye        | Draw 2 additional cards. Cards have random costs (0-3). |
| Sozu              | Gain 1 Energy. You can no longer use potions. |
| Tiny House        | Heal 5 HP. Gain a card, a potion, 50 Gold, and Max HP +5. |
| Velvet Choker     | Gain 1 Energy. Can only play 6 cards per turn. |

## Implemented in Skeleton
- Burning Blood (Starter)
- Akabeko (Common)
- Anchor (Common)
- Vajra (Common)
- Bag of Marbles (Common)
- Bag of Preparation (Common)

# Game Mechanics Reference

## Core Loop
1. Player starts at the bottom of the Spire on Floor 0 of Act 1.
2. Each floor presents a branching map. Player picks a path forward.
3. Each room resolves to one of: Combat, Elite, Boss, Rest, Shop, Treasure, Event, Unknown.
4. After clearing a room, player gains rewards and selects the next room from connected nodes.
5. The act ends with a Boss fight. Three acts total in canonical Slay the Spire.

## Acts (canonical reference)
| Act | Theme           | Floors | Boss Pool |
|-----|-----------------|--------|-----------|
| 1   | Exordium        | ~15    | The Guardian, Hexaghost, Slime Boss |
| 2   | The City        | ~15    | Bronze Automaton, The Champ, The Collector |
| 3   | The Beyond      | ~15    | Awakened One, Donu and Deca, Time Eater |
| 4   | Endings         | 5      | Corrupt Heart |

The skeleton implements Act 1 with a single boss (Hexaghost) for now.

## Combat Turn Structure
1. **Start of combat**: Apply combat-start triggers (Anchor, Vajra, Akabeko, Bag of Marbles, etc.).
2. **Player turn start**:
   - Reset block (unless Barricade).
   - Refill energy to MaxEnergy (default 3).
   - Each enemy chooses an Intent.
   - Tick start-of-turn status effects (Poison damage).
   - Draw HandSize cards (default 5).
3. **Player plays cards** until out of energy or chooses to end turn.
4. **Player turn end**:
   - Discard hand (Ethereal cards exhaust, Retain cards stay).
   - Tick end-of-turn statuses (Metallicize block, Regen heal, Ritual strength gain, decays).
5. **Enemy turn**:
   - Each enemy executes its Intent.
   - Tick start- and end-of-turn enemy statuses.
6. **Loop** until either side reaches 0 HP.

## Damage Calculation Order
`final_damage = floor((base + Strength) * weak_modifier * vulnerable_modifier)`

- `Strength` adds flat to base attack damage.
- `Weak` on attacker: × 0.75.
- `Vulnerable` on defender: × 1.5.
- `Block` is consumed first, leftover hits HP.

## Block
- Block fully absorbs attack damage before HP loss.
- Block does not absorb HP-loss damage (poison, lose-HP cards).
- Block resets to 0 at start of player turn unless `Barricade`.
- `Dexterity` adds flat to block gained from cards.
- `Frail` on player: block gained × 0.75.

## Energy
- Default starting energy: 3 per turn for Ironclad.
- Cards have an energy cost (X-cost cards spend all remaining).
- Some relics or cards modify max energy.

## Player Stats (Ironclad)
- Starting HP: 80
- Starting Energy: 3
- Starting Hand Size: 5
- Starting Deck: 5x Strike, 4x Defend, 1x Bash
- Starting Relic: Burning Blood

## Other Character Reference (not implemented)
| Class    | Starting HP | Starting Relic     | Theme              |
|----------|-------------|--------------------|--------------------|
| Silent   | 70          | Ring of the Snake  | Poison, daggers    |
| Defect   | 75          | Cracked Core       | Orbs, stance       |
| Watcher  | 72          | Pure Water         | Stances, scry      |

## Map Generation Rules
- 15 floors per act (excluding boss room at floor 16).
- Each floor has 3-5 nodes spread across 7 columns.
- Paths connect adjacent columns (column delta ≤ 1).
- ~6 main paths are forged from floor 0 to boss.
- Floor 0 is always Combat; mid-floor is always Treasure; final floor is always Rest before boss.
- Elite rooms appear from floor 5 onward (chance ~8%).

## Reward Distribution (per non-boss combat)
- Gold: 10-20
- Card choice: 3 cards. Common 60% / Uncommon 37% / Rare 3%.
- Elite combat: gold 25-35, +1 relic, card choice biased to higher rarity.
- Boss combat: gold 95-105, +1 boss relic, card choice biased to higher rarity.

## Save File
Not implemented in skeleton. Suggested location for runs:
`%APPDATA%/SpireSkeleton/runs/<seed>.json`

# Enemy Reference

Enemies live in `SpireSkeleton.Core.Entities.Definitions`. Each enemy has:
- HP roll range
- Optional Elite/Boss flags
- An `IntentSelector` returning the next move

## Act 1 — Exordium (full reference)

### Normal Encounters
| Name              | HP     | Notes |
|-------------------|--------|-------|
| Cultist           | 48-54  | Turn 1: Ritual gain 3 Str. Then Dark Strike (6 dmg) every turn. |
| Jaw Worm          | 40-44  | Mix of Chomp (11 dmg), Thrash (7 dmg + 5 block), Bellow (3 Str + 6 block). |
| Acid Slime (S)    | 8-12   | Alternates Tackle (3 dmg) and Lick (1 Weak). |
| Acid Slime (M)    | 28-32  | Tackle (10 dmg), Corrosive Spit (7 dmg + 1 Slimed), Lick (1 Weak). |
| Acid Slime (L)    | 65-69  | Tackle (16 dmg), Corrosive Spit (11 dmg + 2 Slimed), Lick (2 Weak). Splits at 50% HP. |
| Spike Slime (S)   | 10-14  | Tackle (5 dmg). |
| Spike Slime (M)   | 28-32  | Flame Tackle (8 dmg + 1 Slimed), Lick (1 Frail). |
| Spike Slime (L)   | 64-70  | Flame Tackle (16 dmg + 2 Slimed), Lick (2 Frail). Splits at 50% HP. |
| Louse (Red/Green) | 10-15  | Bite (5-7 dmg, varies by Strength roll), Grow (gain 3 Str) or Spit Web (2 Weak for green). |
| Fungi Beast       | 22-28  | Bite (6 dmg), Grow (gain 3 Str). On death applies Vulnerable. |
| Sentry            | 38-42  | Beam (9 dmg), Bolt (3 Dazed). Always paired. |
| Mad Gremlin       | 20-24  | Scratch (4 dmg). Gains Anger (+1 Str) when attacked. |
| Sneaky Gremlin    | 10-14  | Puncture (9 dmg). |
| Fat Gremlin       | 13-17  | Smash (4 dmg + 1 Weak). |
| Shield Gremlin    | 12-15  | Protect (gives 7-8 Block to allies), Shield Bash (6 dmg). |
| Gremlin Wizard    | 23-25  | Charging (turns 1-3), then Ultimate Blast (25 dmg) on turn 4. |
| Looter            | 44-48  | Mug (10 dmg, steals 15 gold), Lunge (12 dmg + steals gold), Smoke Bomb (escape). |
| Slaver (Blue)     | 46-50  | Stab (12 dmg), Rake (7 dmg + 1 Weak). |
| Slaver (Red)     | 46-50  | Stab (13 dmg), Scrape (8 dmg + 1 Vulnerable), Entangle (1 Entangled). |

### Elite
| Name              | HP     | Notes |
|-------------------|--------|-------|
| Gremlin Nob       | 82-86  | Bellow (gain 2 Str) turn 1. Skull Bash (6 dmg + 2 Vuln) every 3rd turn. Rush (14 dmg) otherwise. |
| Lagavulin         | 109-112| Sleeps for 3 turns gaining 8 Block. Wakes early on damage. Attacks with Siphon Soul (-1 Str -1 Dex) and Attack (18 dmg). |
| Sentries          | 38-42 each | Pair fight. Alternating Beam and Bolt. |

### Bosses (canonical)
| Name              | HP     | Notes |
|-------------------|--------|-------|
| The Guardian      | 240-250| Charging Up / Fierce Bash / Vent Steam / Whirlwind. Mode-shift mechanic. |
| Hexaghost         | 250    | Activate turn 1, then 6-turn rotation: Divider, Sear, Tackle, Inflame, Inferno, Tackle. |
| Slime Boss        | 140-150| Goop Spray, Preparing, Slam. Splits into two Acid Slime (L) at 50% HP. |

## Act 2 — The City (reference only)
- Byrd, Centurion, Chosen, Cultist, Gremlin Leader, Looter, Mugger, Romeo, Snake Plant, Snecko, Spheric Guardian, Taskmaster, Mystic, Slaver, Shelled Parasite.
- Elite: Book of Stabbing, Gremlin Leader, Taskmaster.
- Bosses: Bronze Automaton, The Champ, The Collector.

## Act 3 — The Beyond (reference only)
- Darkling, Maw, Nemesis, Orb Walker, Reptomancer, Repulsor, Snecko, Spire Growth, Transient, Writhing Mass.
- Elite: Giant Head, Nemesis, Reptomancer.
- Bosses: Awakened One, Donu and Deca, Time Eater.

## Act 4 — Endings (reference only)
- Spire Shield, Spire Spear, Corrupt Heart.
- Boss: Corrupt Heart.

## Implemented in Skeleton
- Jaw Worm
- Cultist
- Acid Slime (S)
- Red Louse
- Gremlin Nob (Elite)
- Hexaghost (Boss)

## Intent Display Conventions
| Symbol | Intent |
|--------|--------|
| ⚔      | Attack |
| ⚔↑     | Attack + Buff |
| ⚔↓     | Attack + Debuff |
| ⚔🛡    | Attack + Defend |
| 🛡     | Defend |
| ↑      | Buff |
| ↓      | Debuff |
| ⇊      | Strong Debuff |
| z      | Sleep |
| ✦      | Stun |
| ⤴      | Escape |
| ?      | Unknown |

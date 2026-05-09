# Enemy Reference

Enemies live in `SpireSkeleton.Core.Entities.Definitions`. Each enemy has:
- HP roll range
- Optional `IsElite` / `IsBoss` flags
- An `IntentSelector` returning the next move

Move pattern legend:
- "every Nth turn" means deterministic on turn count
- "X% chance" means probabilistic, normally constrained by "no same move N times in a row"
- "starts with X" means turn 1 always does X

## Act 1 — Exordium

### Normal Encounters
| Name              | HP     | Behavior |
|-------------------|--------|----------|
| Cultist           | 48-54 (Asc7+: 50-56) | T1: Incantation (gain 3 Ritual). Every following turn: Dark Strike (deal 6). |
| Jaw Worm          | 40-44  | T1: Chomp (deal 11). Then 45% Thrash (deal 7, gain 5 Block) / 30% Bellow (gain 3 Strength + 6 Block) / 25% Chomp. Cannot use the same move 3 times in a row. Cannot Bellow twice in a row. |
| Acid Slime (S)    | 8-12   | T1: 50/50 Tackle (deal 3) or Lick (apply 1 Weak). After T1: alternates strictly between the two. |
| Acid Slime (M)    | 28-32  | 30% Corrosive Spit (deal 7, add 1 Slimed to discard) / 40% Tackle (deal 10) / 30% Lick (apply 1 Weak). Cannot use Corrosive Spit or Lick twice in a row. Cannot Tackle 3 times in a row. |
| Acid Slime (L)    | 65-69  | 30% Corrosive Spit (deal 11, add 2 Slimed to discard) / 40% Tackle (deal 16) / 30% Lick (apply 2 Weak). At <=50% HP, casts Split: replaced by 2 Acid Slime (M) at HP equal to current. |
| Spike Slime (S)   | 10-14  | Always Tackle (deal 5). |
| Spike Slime (M)   | 28-32  | 30% Lick (apply 1 Frail) / 70% Flame Tackle (deal 8, add 1 Slimed to discard). Cannot Flame Tackle 3 times or Lick twice. |
| Spike Slime (L)   | 64-70  | 30% Lick (apply 2 Frail) / 70% Flame Tackle (deal 16, add 2 Slimed to discard). At <=50% HP, casts Split into 2 Spike Slime (M). |
| Louse (Red)       | 10-15  | Starts with random damage roll 5-7 used by Bite. 75% Bite (deal 5-7) / 25% Grow (gain 3 Strength). Cannot Grow twice or Bite 3 times in a row. |
| Louse (Green)     | 11-17  | 75% Bite (deal 5-7) / 25% Spit Web (apply 2 Weak). Cannot Spit Web twice or Bite 3 times in a row. |
| Fungi Beast       | 22-28  | 60% Bite (deal 6) / 40% Grow (gain 3 Strength). On death: applies 2 Vulnerable to player ("Spore Cloud"). |
| Mad Gremlin       | 20-24  | Always Scratch (deal 4). Has Anger passive: when attacked, gain 1 Strength. |
| Sneaky Gremlin    | 10-14  | Always Puncture (deal 9). |
| Fat Gremlin       | 13-17  | Always Smash (deal 4, apply 1 Weak). |
| Shield Gremlin    | 12-15  | Until others die: Protect (give 7-8 Block to lowest-HP ally). When alone: Shield Bash (deal 6). |
| Gremlin Wizard    | 23-25  | Charging on T1, T2, T3 (defends, no damage). T4 Ultimate Blast (deal 25). Repeats. |
| Looter            | 44-48  | T1-2: Mug (deal 10, steal 15 gold). T3: Lunge (deal 12, steal gold) OR Smoke Bomb (escape with stolen gold). |
| Sentry            | 38-42  | Alternates Beam (deal 9) and Bolt (add 3 Dazed to discard). Always paired with another Sentry on opposite phase. |
| Slaver (Blue)     | 46-50  | 60% Stab (deal 12) / 40% Rake (deal 7, apply 1 Weak). Constraint: cannot use Stab 3 times or Rake twice. |
| Slaver (Red)      | 46-50  | 55% Stab (deal 13) / 30% Scrape (deal 8, apply 1 Vulnerable) / 15% Entangle (apply 1 Entangled). Entangle once per fight only. |

### Elite Encounters
| Name              | HP      | Behavior |
|-------------------|---------|----------|
| Gremlin Nob       | 82-86   | T1: Bellow (gain 2 Enrage). Then 33% Skull Bash (deal 6, apply 2 Vulnerable) / 67% Rush (deal 14). Cannot use Skull Bash twice in a row. |
| Lagavulin         | 109-112 | Starts asleep with 8 Block; intent shows Sleep. Sleeps 3 turns gaining 8 Block each turn, OR wakes immediately on unblocked HP damage. After waking: every 3rd turn Siphon Soul (apply 1 StrengthDown + 1 DexterityDown), other turns Attack (deal 18). |
| Sentries (pair)   | 38-42 each | Two Sentries fight together. Phase-offset: one Beams while the other Bolts. |

### Bosses
| Name              | HP        | Behavior |
|-------------------|-----------|----------|
| The Guardian      | 240-250   | Mode-shift mechanic: alternates Offensive and Defensive modes. Offensive: Charging Up (gain 9 Block) / Fierce Bash (deal 32) / Vent Steam (apply 2 Weak + 2 Vulnerable). Defensive: Whirlwind (deal 5x4) / Defensive Mode (gain 20 Block + Sharp Hide passive 3) / Roll Attack (deal 9). Switches modes when Mode Shift Threshold (40 HP) breaks. |
| Hexaghost         | 250       | T1: Activate (computes turn-1 damage = playerCurrentHP/12 + 1). Then 6-turn rotation: T2 Divider (deal Activate dmg x6). T3 Sear (deal 6, add 1 Burn to discard). T4 Tackle (deal 5x2). T5 Sear (deal 6, add 1 Burn). T6 Inflame (gain 2 Strength + 12 Block). T7 Inferno (deal 2x6, upgrade all Burns in deck to Burn+ this combat). Then loops T2-T7. |
| Slime Boss        | 140-150   | T1 Goop Spray (add 3-5 Slimed to discard). T2 Preparing (no action). T3 Slam (deal 35). Repeats. At <=50% HP: Split into 2 Acid Slime (L) at full HP each. |

## Act 2 — The City

### Normal Encounters
| Name              | HP     | Behavior |
|-------------------|--------|----------|
| Byrd              | 25-31  | Flying state (immune to most attacks until knocked down). 50% Peck (deal 1x6) / 30% Caw (gain 1 Strength) / 20% Swoop (deal 14). |
| Centurion         | 76-80  | 30% Defend (give Block to ally) / 70% Slash (deal 12). |
| Mystic            | 48-56  | Buff (heal allies + apply Strength). |
| Cultist (Act 2)   | 48-54  | Identical to Act 1 Cultist. |
| Chosen            | 95-103 | 50% Poke (deal 5x2) / 30% Zap (deal 9) / 20% Hex (apply 1 Hex). |
| Gremlin Leader    | 140-148| Summons gremlins, buffs allies. |
| Looter (Act 2)    | 44-48  | Same as Act 1. |
| Mugger            | 48-50  | Mug (deal 10 + steal gold). Smoke Bomb on T3. |
| Romeo             | 35-39  | Mocks (apply 1 Weak), Agonizing Smoke (apply 1 Frail), Cross Slash (deal 14). |
| Snake Plant       | 75-79  | Chomp (deal 6) / Enfeebling Spores (apply 2 Weak + 2 Frail). |
| Snecko            | 114-120| Tail Whip (deal 8 + apply 2 Confused). |
| Spheric Guardian  | 120-126| 0 starting Block but barricades ally. Activate (gain 25 Block) / Attack-Defend / Slam (deal 10). |
| Taskmaster        | 65-77  | Scouring Whip (deal 7 + add 1 Wound). |
| Shelled Parasite  | 68-72  | Double Strike (deal 5x2), Stab (deal 6), Suck (deal 10 + heal). Has shell that absorbs damage. |
| Slaver (Act 2)    | 46-50  | Same as Act 1. |

### Elite Encounters
| Name              | HP      | Behavior |
|-------------------|---------|----------|
| Book of Stabbing  | 160-168 | Multi-Stab (deal 5xN where N grows each turn). |
| Gremlin Leader    | 140-148 | Encourage (buff allies), Stab (deal 6), Rally! (summon gremlins). |
| Taskmaster        | 65-77   | See above. Counts as elite when alone. |

### Bosses
| Name              | HP        | Behavior |
|-------------------|-----------|----------|
| Bronze Automaton  | 300-320   | T1: Spawn 2 Bronze Orbs (40 HP each). Flail (deal 7x2). Boost (gain 9 Strength + 12 Block on automaton). Hyper Beam (deal 45). |
| The Champ         | 420-440   | Phase 1: Defensive Stance / Glare (apply 1 Weak) / Heavy Slash (deal 16). At 50% HP: Faint (T1 buff). Phase 2: Execute (deal 10x2 + apply Strength). |
| The Collector     | 282-300   | Summons 2 Torch Heads each fight. Buff (gain Strength), Mega Debuff (apply 2 Weak + 2 Vulnerable + 2 Frail), Fireball (deal 18), Meteor Strike (deal 24 + summon Torch Head). |

## Act 3 — The Beyond

### Normal Encounters
| Name              | HP     | Behavior |
|-------------------|--------|----------|
| Darkling          | 48-56  | Nip (deal 9), Chomp (deal 8), Reincarnate at 0 HP unless all are killed at once. Regrow (heals to 50%). |
| Maw               | 300-320| Roar (apply 2 Weak), Drool (gain 3 Strength), Bite (deal 25). Always solo. |
| Orb Walker        | 90-96  | Laser (deal 8) / Claw (deal 16). |
| Repulsor          | 50-58  | Bash (deal 11), Repulse (knockback + Frail). |
| Snecko (Act 3)    | 114-120| Same as Act 2. |
| Spire Growth      | 170-178| Quick Tackle (deal 6), Smash (deal 10 + apply Constricted). |
| Transient         | 999    | Fades from existence. Attack (deal 30 - Fading) where Fading decreases by 1 each turn. Dies at 0 Fading. |
| Writhing Mass     | 160-168| Implant (apply Parasite curse). Flail (deal 15). Wither (apply 3 Vulnerable + 3 Weak). |

### Elite Encounters
| Name              | HP      | Behavior |
|-------------------|---------|----------|
| Giant Head        | 500-520 | Count Down (charges for 6 turns then deals massive damage). Glare (apply 1 Weak). Talk (heal). |
| Nemesis           | 185-205 | Debuff (apply 3 Frail). Attack (deal 6x2). Scythe (deal 45). |
| Reptomancer       | 180-190 | Spawn 4 Snake Daggers. Big Bite (deal 25). |

### Bosses
| Name              | HP        | Behavior |
|-------------------|-----------|----------|
| Awakened One      | 300-320   | Phase 1: Slash, Soul Strike, Rebirth at 0 HP. Phase 2: enters with 2 Strength, attacks faster. |
| Donu and Deca     | 250 + 250 | Donu buffs (gain 3 Strength), Deca shields (gain Block). Both attack. Must kill both within same turn or they revive. |
| Time Eater        | 456-480   | Counts cards played; every 12 cards, ends your turn. Haste (gain 2 Strength), Ribbon (deal 10x2), Reverse Time (heals 30). |

## Act 4 — Endings

| Name              | HP        | Behavior |
|-------------------|-----------|----------|
| Spire Shield      | 35-65     | Bash (deal 12). Sole role: protect Spire Spear in pair. |
| Spire Spear       | 100-160   | Skewer (deal 5x3), Burn Strike (deal 8, add Burn). |
| Corrupt Heart     | 750       | Final boss. Debilitate (apply 2 of every debuff). Blood Shot (deal 2x15). Echo Form (gain X stacks). |

## Act 1 Encounter Pools (canonical groupings)

| Group                              | Tier   |
|------------------------------------|--------|
| Cultist (alone)                    | Easy   |
| Jaw Worm (alone)                   | Easy   |
| 2x Louse (Red/Green random)        | Easy   |
| Small Slimes (Acid S + Spike S)    | Easy   |
| Gremlin Gang (4 random gremlins)   | Normal |
| Large Slime (Acid L OR Spike L)    | Normal |
| Lots of Slimes (3 small slimes)    | Normal |
| Blue Slaver (alone)                | Normal |
| Red Slaver (alone)                 | Normal |
| 3x Louse                           | Normal |
| 2x Fungi Beasts                    | Normal |
| Exordium Thugs (Looter or Slaver, paired with Mad Gremlin or Acid Slime) | Normal |
| Exordium Wildlife (Fungi Beast + Jaw Worm/Louse) | Normal |
| Looter (alone)                     | Normal |

Easy pool: floors 1-3 use a fixed sequence of "easy" encounters, no repeats in a row.
Normal pool: floors 4+ until elite/boss. No same encounter twice in a row.

## Implemented in Skeleton
- Jaw Worm (normal)
- Cultist (normal)
- Acid Slime (S) (normal)
- Red Louse (normal)
- Gremlin Nob (elite)
- Hexaghost (boss)

## Intent Display Conventions
The terminal renderer uses `Intent.GetDisplayText()` to produce a textual label. There are no emoji icons; intent type and damage/block are rendered as plain text. Color-coded by category in `EnemyWidget`:

| Intent Category   | Color           | Example Text |
|-------------------|-----------------|--------------|
| Attack            | Bright Red      | `Attack 11`, `Attack 6x3` |
| AttackDebuff      | Bright Red      | `Attack 6 + Debuff` |
| AttackDefend      | Bright Red      | `Attack 7x2 + Defend` |
| Defend            | Bright Cyan     | `Defend 12` |
| DefendBuff        | Bright Cyan     | `Defend 12 + Buff` |
| Buff              | Bright Green    | `Buff` |
| Debuff            | Bright Magenta  | `Debuff` |
| StrongDebuff      | Bright Magenta  | `Strong Debuff` |
| Sleep             | Gray            | `Sleep` |
| Stun              | Gray            | `Stunned` |
| Escape            | Gray            | `Escape` |
| Unknown           | Gray            | `Unknown` |

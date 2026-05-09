# Status Effects Reference

Status effects are stored on a combatant as `Dictionary<StatusEffectType, StatusEffect>` where the value tracks the stack count. Decay and removal rules are described in `StatusEffectInfo`.

## Categories
- **Buff**: increases the bearer's effectiveness.
- **Debuff**: decreases the bearer's effectiveness.
- **Persistent**: lasts for the rest of combat unless explicitly removed.
- **Decaying**: reduces by 1 each turn end.
- **Per-turn**: removed entirely at turn end.

## Standard Effects

| Name           | Category | Decay | Description |
|----------------|----------|-------|-------------|
| Strength       | Buff     | No    | Adds X to all attack damage dealt. |
| Dexterity      | Buff     | No    | Adds X to all block gained from cards. |
| Vulnerable     | Debuff   | Yes   | Target takes 50% more attack damage. |
| Weak           | Debuff   | Yes   | Bearer deals 25% less attack damage. |
| Frail          | Debuff   | Yes   | Bearer gains 25% less block from cards. |
| Poison         | Debuff   | Yes   | At start of bearer's turn: take X damage, then reduce by 1. |
| Artifact       | Buff     | No    | Negates next X debuffs applied to the bearer. |
| Intangible     | Buff     | Yes   | Reduces all damage taken to 1 (X stacks). |
| Ritual         | Buff     | No    | At end of turn, gain X Strength. |
| Thorns         | Buff     | No    | When attacked, deal X damage back. |
| Metallicize    | Buff     | No    | At end of turn, gain X Block. |
| Plated Armor   | Buff     | No    | At end of turn, gain X Block. Reduces by 1 on receiving unblocked attack damage. |
| Regen          | Buff     | Yes   | At end of turn, heal X HP, then reduce by 1. |
| No Draw        | Debuff   | Removed at turn end | Cannot draw cards this turn. |
| Confusion      | Debuff   | No    | Card costs are randomized when drawn. |
| Entangled      | Debuff   | Removed at turn end | Cannot play attacks this turn. |
| Strength Down  | Debuff   | Removed at turn end | Lose X Strength at end of turn. |
| Dexterity Down | Debuff   | Removed at turn end | Lose X Dexterity at end of turn. |
| Slow           | Debuff   | Removed at turn end | Each card played costs additional energy by stack. |
| Lock-On        | Debuff   | Yes   | Receives 50% more orb damage. |
| Demon Form     | Buff     | No    | At start of turn, gain X Strength. |
| Barricade      | Buff     | No    | Block is not removed at start of turn. |
| Bomb           | Buff     | No    | After 3 turns, deal X damage to all enemies. |
| Combust        | Buff     | No    | At end of turn, lose 1 HP and deal X damage to all enemies. |
| Dark Embrace   | Buff     | No    | When a card is exhausted, draw X cards. |
| Evolve         | Buff     | No    | When you draw a Status, draw X cards. |
| Feel No Pain   | Buff     | No    | When a card is exhausted, gain X Block. |
| Fire Breathing | Buff     | No    | When you draw a Status or Curse, deal X damage to all enemies. |
| Flame Barrier  | Buff     | Removed at turn end | Deal X damage back when attacked. |
| Inflame        | Buff     | No    | Equivalent to Strength gain. |
| Juggernaut     | Buff     | No    | Whenever you gain Block, deal X damage to a random enemy. |
| Mayhem         | Buff     | No    | At start of turn, play the top card of your draw pile. |
| Rage           | Buff     | Removed at turn end | Whenever you play an attack, gain X Block. |
| Rupture        | Buff     | No    | Whenever you lose HP from a card, gain X Strength. |
| Berserk        | Buff     | No    | At start of turn, gain X energy. Apply 1 Vulnerable to self. |
| Brutality      | Buff     | No    | At start of turn, lose 1 HP and draw X cards. |
| Corruption     | Buff     | No    | Skills cost 0 but exhaust. |

## Damage Calculation (canonical order)
1. `damage_calc = base_damage + source_Strength`
2. If source has `Weak`: `damage_calc *= 0.75`
3. If target has `Vulnerable`: `damage_calc *= 1.5`
4. `damage_calc = floor(damage_calc)`
5. Block absorbs first, leftover applied to HP.
6. Status triggers fire (Thorns, Flame Barrier, Plated Armor reduction, Rupture, etc.).

## Block Calculation
1. `block_calc = base_block + source_Dexterity`
2. If source has `Frail`: `block_calc *= 0.75`
3. `block_calc = floor(block_calc)`
4. Add to existing block stack.

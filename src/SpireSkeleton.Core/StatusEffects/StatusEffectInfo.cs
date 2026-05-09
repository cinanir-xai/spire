namespace SpireSkeleton.Core.StatusEffects;

public static class StatusEffectInfo
{
    public static readonly Dictionary<StatusEffectType, StatusEffectMetadata> Catalog = new()
    {
        [StatusEffectType.Strength] = new("Strength", "Increases attack damage by X.", false, false, false, "STR"),
        [StatusEffectType.Dexterity] = new("Dexterity", "Increases block gained from cards by X.", false, false, false, "DEX"),
        [StatusEffectType.Vulnerable] = new("Vulnerable", "Target takes 50% more attack damage. Decreases each turn.", true, true, false, "VUL"),
        [StatusEffectType.Weak] = new("Weak", "Target deals 25% less attack damage. Decreases each turn.", true, true, false, "WEK"),
        [StatusEffectType.Frail] = new("Frail", "Target gains 25% less block. Decreases each turn.", true, true, false, "FRA"),
        [StatusEffectType.Poison] = new("Poison", "At the start of turn, lose X HP, then reduce Poison by 1.", true, true, false, "PSN"),
        [StatusEffectType.Artifact] = new("Artifact", "Negates the next debuff applied X times.", false, false, false, "ART"),
        [StatusEffectType.Intangible] = new("Intangible", "Reduces all damage taken to 1. Decreases each turn.", false, true, false, "ITG"),
        [StatusEffectType.Ritual] = new("Ritual", "At end of turn, gain X Strength.", false, false, false, "RIT"),
        [StatusEffectType.Thorns] = new("Thorns", "When attacked, deal X damage back.", false, false, false, "THR"),
        [StatusEffectType.Metallicize] = new("Metallicize", "At end of turn, gain X Block.", false, false, false, "MET"),
        [StatusEffectType.PlatedArmor] = new("Plated Armor", "At end of turn, gain X Block. Decreases when receiving unblocked attack damage.", false, false, false, "PLA"),
        [StatusEffectType.Regen] = new("Regen", "At end of turn, heal X HP, then reduce by 1.", false, true, false, "REG"),
        [StatusEffectType.NoDraw] = new("No Draw", "Cannot draw cards this turn.", true, false, true, "NDR"),
        [StatusEffectType.Confusion] = new("Confusion", "Card costs are randomized when drawn.", true, false, false, "CON"),
        [StatusEffectType.Entangled] = new("Entangled", "Cannot play attacks this turn.", true, false, true, "ENT"),
        [StatusEffectType.StrengthDown] = new("Strength Down", "Lose X Strength at end of turn.", true, false, true, "SDN"),
        [StatusEffectType.DexterityDown] = new("Dexterity Down", "Lose X Dexterity at end of turn.", true, false, true, "DDN"),
        [StatusEffectType.Slow] = new("Slow", "Each card you play this turn costs more energy by stack.", true, false, true, "SLO"),
        [StatusEffectType.LockOn] = new("Lock-On", "Receives 50% more orb damage. Decreases each turn.", true, true, false, "LOC"),
        [StatusEffectType.DemonForm] = new("Demon Form", "At start of turn, gain X Strength.", false, false, false, "DEM"),
        [StatusEffectType.Barricade] = new("Barricade", "Block is not removed at start of turn.", false, false, false, "BAR"),
        [StatusEffectType.Bomb] = new("Bomb", "After 3 turns, deal X damage to all enemies.", false, false, false, "BMB"),
        [StatusEffectType.Combust] = new("Combust", "At end of turn, lose 1 HP and deal X damage to all enemies.", false, false, false, "CMB"),
        [StatusEffectType.DarkEmbrace] = new("Dark Embrace", "When a card is exhausted, draw X cards.", false, false, false, "DEB"),
        [StatusEffectType.Evolve] = new("Evolve", "When you draw a Status, draw X cards.", false, false, false, "EVO"),
        [StatusEffectType.FeelNoPain] = new("Feel No Pain", "When a card is exhausted, gain X Block.", false, false, false, "FNP"),
        [StatusEffectType.FireBreathing] = new("Fire Breathing", "When you draw a Status or Curse, deal X damage to all enemies.", false, false, false, "FBR"),
        [StatusEffectType.FlameBarrier] = new("Flame Barrier", "Deal X damage back when attacked.", false, false, true, "FLB"),
        [StatusEffectType.Inflame] = new("Inflame", "Gain X Strength.", false, false, false, "INF"),
        [StatusEffectType.Juggernaut] = new("Juggernaut", "Whenever you gain Block, deal X damage to a random enemy.", false, false, false, "JUG"),
        [StatusEffectType.Mayhem] = new("Mayhem", "At start of turn, play the top card of your draw pile.", false, false, false, "MAY"),
        [StatusEffectType.Metamorphosis] = new("Metamorphosis", "Special transformation effect.", false, false, false, "MTM"),
        [StatusEffectType.Rage] = new("Rage", "Whenever you play an attack, gain X Block.", false, false, true, "RAG"),
        [StatusEffectType.Rupture] = new("Rupture", "Whenever you lose HP from a card, gain X Strength.", false, false, false, "RUP"),
        [StatusEffectType.Sadistic] = new("Sadistic", "When you apply a debuff, deal X damage.", false, false, false, "SAD"),
        [StatusEffectType.Berserk] = new("Berserk", "At start of turn, gain X energy. Apply 1 Vulnerable to self.", false, false, false, "BSR"),
        [StatusEffectType.Brutality] = new("Brutality", "At start of turn, lose 1 HP and draw X cards.", false, false, false, "BRU"),
        [StatusEffectType.Corruption] = new("Corruption", "Skills cost 0 but exhaust.", false, false, false, "COR"),
    };

    public static StatusEffectMetadata Get(StatusEffectType type) => Catalog[type];
}

public record StatusEffectMetadata(string Name, string Description, bool IsDebuff, bool DecaysEachTurn, bool RemovedAtTurnEnd, string ShortCode);

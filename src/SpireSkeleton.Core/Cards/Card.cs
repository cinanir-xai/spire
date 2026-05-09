using SpireSkeleton.Core.Combat;

namespace SpireSkeleton.Core.Cards;

public class Card
{
    public string Id { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public CardType Type { get; init; }
    public CardRarity Rarity { get; init; }
    public CardTarget Target { get; init; }
    public int BaseCost { get; init; }
    public int Cost { get; set; }
    public bool Upgraded { get; set; }
    public bool Exhausts { get; set; }
    public bool Ethereal { get; set; }
    public bool Innate { get; set; }
    public bool Retain { get; set; }
    public List<ICardEffect> Effects { get; init; } = new();
    public Action<Card>? UpgradeAction { get; init; }

    public bool IsPlayable(int currentEnergy) => currentEnergy >= Cost;

    public void Play(CombatContext context, ICombatant source, ICombatant? target)
    {
        foreach (var effect in Effects)
        {
            effect.Apply(context, source, target);
        }
    }

    public void Upgrade()
    {
        if (Upgraded) return;
        Upgraded = true;
        UpgradeAction?.Invoke(this);
    }

    public Card Clone()
    {
        return new Card
        {
            Id = Id,
            Name = Name,
            Description = Description,
            Type = Type,
            Rarity = Rarity,
            Target = Target,
            BaseCost = BaseCost,
            Cost = Cost,
            Upgraded = Upgraded,
            Exhausts = Exhausts,
            Ethereal = Ethereal,
            Innate = Innate,
            Retain = Retain,
            Effects = new List<ICardEffect>(Effects),
            UpgradeAction = UpgradeAction
        };
    }
}

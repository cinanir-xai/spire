using SpireSkeleton.Core.Cards;
using SpireSkeleton.Core.Combat;
using SpireSkeleton.Core.Random;
using SpireSkeleton.Core.Relics;
using SpireSkeleton.Core.StatusEffects;

namespace SpireSkeleton.Core.Entities;

public class Player : ICombatant
{
    public string Name { get; set; } = "Adventurer";
    public PlayerClass Class { get; set; } = PlayerClass.Ironclad;
    public int CurrentHp { get; set; }
    public int MaxHp { get; set; }
    public int Block { get; set; }
    public int Energy { get; set; }
    public int MaxEnergy { get; set; } = 3;
    public int Gold { get; set; }
    public int Floor { get; set; }
    public List<Card> MasterDeck { get; } = new();
    public List<Card> DrawPile { get; } = new();
    public List<Card> Hand { get; } = new();
    public List<Card> DiscardPile { get; } = new();
    public List<Card> ExhaustPile { get; } = new();
    public List<Relic> Relics { get; } = new();
    public Dictionary<StatusEffectType, StatusEffect> StatusEffects { get; } = new();
    public int HandSize { get; set; } = 5;

    public bool IsAlive => CurrentHp > 0;
    public int PotionSlots { get; set; } = 3;

    public int TakeDamage(int amount, bool isAttack)
    {
        if (HasStatus(StatusEffectType.Intangible) && isAttack)
        {
            amount = Math.Min(amount, 1);
        }
        var blocked = isAttack ? Math.Min(Block, amount) : 0;
        Block -= blocked;
        var hpDamage = amount - blocked;
        CurrentHp = Math.Max(0, CurrentHp - hpDamage);
        return hpDamage;
    }

    public void Heal(int amount)
    {
        CurrentHp = Math.Min(MaxHp, CurrentHp + amount);
    }

    public void GainBlock(int amount)
    {
        Block += amount;
    }

    public void ResetBlock()
    {
        if (!HasStatus(StatusEffectType.Barricade))
        {
            Block = 0;
        }
    }

    public void ApplyStatus(StatusEffectType type, int amount)
    {
        var meta = StatusEffectInfo.Get(type);
        if (StatusEffects.TryGetValue(type, out var existing))
        {
            existing.Amount += amount;
        }
        else
        {
            StatusEffects[type] = new StatusEffect(type, amount, meta.IsDebuff, meta.DecaysEachTurn, meta.RemovedAtTurnEnd);
        }
    }

    public bool HasStatus(StatusEffectType type) =>
        StatusEffects.TryGetValue(type, out var s) && s.Amount > 0;

    public int GetStatusAmount(StatusEffectType type) =>
        StatusEffects.TryGetValue(type, out var s) ? s.Amount : 0;

    public void RemoveStatus(StatusEffectType type) => StatusEffects.Remove(type);

    public Card? DrawCard()
    {
        if (DrawPile.Count == 0)
        {
            ReshuffleDiscardIntoDraw();
            if (DrawPile.Count == 0) return null;
        }
        var card = DrawPile[0];
        DrawPile.RemoveAt(0);
        Hand.Add(card);
        return card;
    }

    public void ReshuffleDiscardIntoDraw()
    {
        DrawPile.AddRange(DiscardPile);
        DiscardPile.Clear();
        ShuffleDrawPile();
    }

    public void ShuffleDrawPile(SeededRandom? rng = null)
    {
        rng ??= new SeededRandom();
        for (var i = DrawPile.Count - 1; i > 0; i--)
        {
            var j = rng.Next(0, i + 1);
            (DrawPile[i], DrawPile[j]) = (DrawPile[j], DrawPile[i]);
        }
    }

    public void DiscardHand()
    {
        DiscardPile.AddRange(Hand);
        Hand.Clear();
    }

    public void StartCombatDeck(SeededRandom rng)
    {
        DrawPile.Clear();
        DrawPile.AddRange(MasterDeck.Select(c => c.Clone()));
        ShuffleDrawPile(rng);
        Hand.Clear();
        DiscardPile.Clear();
        ExhaustPile.Clear();
    }
}

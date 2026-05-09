using SpireSkeleton.Core.Cards;
using SpireSkeleton.Core.Entities;
using SpireSkeleton.Core.Events;
using SpireSkeleton.Core.StatusEffects;

namespace SpireSkeleton.Core.Combat;

public class CombatContext
{
    public Player Player { get; }
    public List<Enemy> Enemies { get; }
    public EventBus Events { get; }
    public int TurnNumber { get; set; }

    public CombatContext(Player player, List<Enemy> enemies, EventBus events)
    {
        Player = player;
        Enemies = enemies;
        Events = events;
    }

    public IEnumerable<Enemy> GetLivingEnemies() => Enemies.Where(e => e.IsAlive);

    public void DealAttackDamage(ICombatant source, ICombatant target, int amount)
    {
        var damageDealt = target.TakeDamage(amount, true);
        Events.Publish(new DamageDealtEvent(source, target, damageDealt));
        if (target is Player p)
        {
            Events.Publish(new PlayerDamagedEvent(damageDealt));
        }
        if (!target.IsAlive && target is Enemy e)
        {
            Events.Publish(new EnemyKilledEvent(e));
        }
    }

    public void DealLoseHpDamage(ICombatant target, int amount)
    {
        target.TakeDamage(amount, false);
    }

    public void GainBlock(ICombatant target, int amount)
    {
        target.GainBlock(amount);
        Events.Publish(new BlockGainedEvent(target, amount));
    }

    public void DrawCards(int count)
    {
        for (var i = 0; i < count; i++)
        {
            Player.DrawCard();
        }
    }

    public void GainEnergy(int amount)
    {
        Player.Energy += amount;
    }

    public void ApplyStatus(ICombatant target, StatusEffectType type, int amount)
    {
        target.ApplyStatus(type, amount);
        Events.Publish(new StatusEffectAppliedEvent(target, type, amount));
    }

    public void AddCardToDiscard(Card card)
    {
        Player.DiscardPile.Add(card);
    }

    public void AddCardToHand(Card card)
    {
        Player.Hand.Add(card);
    }

    public void AddCardToDrawPile(Card card, bool onTop = false)
    {
        if (onTop)
            Player.DrawPile.Insert(0, card);
        else
            Player.DrawPile.Add(card);
    }

    public void ExhaustCard(Card card)
    {
        Player.ExhaustPile.Add(card);
        Events.Publish(new CardExhaustedEvent(card));
    }
}

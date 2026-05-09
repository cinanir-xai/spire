using SpireSkeleton.Core.Cards;
using SpireSkeleton.Core.Entities;
using SpireSkeleton.Core.Events;
using SpireSkeleton.Core.Random;
using SpireSkeleton.Core.StatusEffects;

namespace SpireSkeleton.Core.Combat;

public class CombatEncounter
{
    public CombatContext Context { get; }
    public CombatPhase Phase { get; private set; } = CombatPhase.NotStarted;
    public SeededRandom Rng { get; }
    public bool IsBossFight { get; }
    public bool IsEliteFight { get; }

    public CombatEncounter(Player player, List<Enemy> enemies, EventBus events, SeededRandom rng, bool isBoss = false, bool isElite = false)
    {
        Context = new CombatContext(player, enemies, events);
        Rng = rng;
        IsBossFight = isBoss;
        IsEliteFight = isElite;
    }

    public void Start()
    {
        Phase = CombatPhase.PlayerTurn;
        Context.TurnNumber = 0;
        Context.Player.StartCombatDeck(Rng);
        Context.Events.Publish(new CombatStartedEvent(Context));
        BeginPlayerTurn();
    }

    public void BeginPlayerTurn()
    {
        Context.TurnNumber++;
        Context.Player.ResetBlock();
        Context.Player.Energy = Context.Player.MaxEnergy;

        foreach (var enemy in Context.Enemies)
        {
            enemy.ResetBlock();
            enemy.SelectIntent(Context, Rng);
        }

        TickStatusEffectsAtTurnStart(Context.Player);

        if (!Context.Player.HasStatus(StatusEffectType.NoDraw))
        {
            for (var i = 0; i < Context.Player.HandSize; i++)
            {
                var drawn = Context.Player.DrawCard();
                if (drawn != null)
                    Context.Events.Publish(new CardDrawnEvent(drawn));
            }
        }

        Context.Events.Publish(new TurnStartedEvent(true, Context.TurnNumber));
    }

    public bool TryPlayCard(Card card, ICombatant? target)
    {
        if (Phase != CombatPhase.PlayerTurn) return false;
        if (!Context.Player.Hand.Contains(card)) return false;
        if (!card.IsPlayable(Context.Player.Energy)) return false;

        Context.Player.Energy -= card.Cost;
        Context.Player.Hand.Remove(card);

        card.Play(Context, Context.Player, target);
        Context.Events.Publish(new CardPlayedEvent(card, target));

        if (card.Exhausts || card.Type == CardType.Power)
        {
            if (card.Exhausts)
                Context.ExhaustCard(card);
        }
        else
        {
            Context.Player.DiscardPile.Add(card);
            Context.Events.Publish(new CardDiscardedEvent(card));
        }

        CheckCombatEnd();
        return true;
    }

    public void EndPlayerTurn()
    {
        if (Phase != CombatPhase.PlayerTurn) return;

        var ethereal = Context.Player.Hand.Where(c => c.Ethereal).ToList();
        foreach (var card in ethereal)
        {
            Context.Player.Hand.Remove(card);
            Context.ExhaustCard(card);
        }

        var retained = Context.Player.Hand.Where(c => c.Retain).ToList();
        var toDiscard = Context.Player.Hand.Where(c => !c.Retain).ToList();
        foreach (var c in toDiscard)
        {
            Context.Player.Hand.Remove(c);
            Context.Player.DiscardPile.Add(c);
        }

        TickStatusEffectsAtTurnEnd(Context.Player);

        Context.Events.Publish(new TurnEndedEvent(true, Context.TurnNumber));

        if (CheckCombatEnd()) return;

        Phase = CombatPhase.EnemyTurn;
        ExecuteEnemyTurn();

        if (CheckCombatEnd()) return;

        Phase = CombatPhase.PlayerTurn;
        BeginPlayerTurn();
    }

    private void ExecuteEnemyTurn()
    {
        Context.Events.Publish(new TurnStartedEvent(false, Context.TurnNumber));

        foreach (var enemy in Context.Enemies.Where(e => e.IsAlive).ToList())
        {
            TickStatusEffectsAtTurnStart(enemy);
            if (!enemy.IsAlive) continue;
            ExecuteEnemyAction(enemy);
            TickStatusEffectsAtTurnEnd(enemy);
        }

        Context.Events.Publish(new TurnEndedEvent(false, Context.TurnNumber));
    }

    private void ExecuteEnemyAction(Enemy enemy)
    {
        var intent = enemy.CurrentIntent;
        if (intent == null) return;

        if (intent.Action != null)
        {
            intent.Action(Context, enemy);
            return;
        }

        switch (intent.Type)
        {
            case IntentType.Attack:
            case IntentType.AttackBuff:
            case IntentType.AttackDebuff:
            case IntentType.AttackDefend:
                for (var i = 0; i < intent.Hits; i++)
                {
                    var damage = ComputeOutgoingDamage(enemy, Context.Player, intent.Damage);
                    Context.DealAttackDamage(enemy, Context.Player, damage);
                    if (!Context.Player.IsAlive) return;
                }
                if (intent.Type == IntentType.AttackDefend)
                    Context.GainBlock(enemy, intent.Block);
                break;
            case IntentType.Defend:
                Context.GainBlock(enemy, intent.Block);
                break;
            case IntentType.DefendBuff:
            case IntentType.DefendDebuff:
                Context.GainBlock(enemy, intent.Block);
                break;
        }
    }

    private static int ComputeOutgoingDamage(ICombatant source, ICombatant target, int baseDamage)
    {
        var damage = (double)baseDamage;
        if (source.HasStatus(StatusEffectType.Strength))
            damage += source.GetStatusAmount(StatusEffectType.Strength);
        if (source.HasStatus(StatusEffectType.Weak))
            damage *= 0.75;
        if (target.HasStatus(StatusEffectType.Vulnerable))
            damage *= 1.5;
        return Math.Max(0, (int)Math.Floor(damage));
    }

    private void TickStatusEffectsAtTurnStart(ICombatant target)
    {
        if (target.HasStatus(StatusEffectType.Poison))
        {
            var poison = target.GetStatusAmount(StatusEffectType.Poison);
            target.TakeDamage(poison, false);
            target.StatusEffects[StatusEffectType.Poison].Amount = Math.Max(0, poison - 1);
        }
    }

    private void TickStatusEffectsAtTurnEnd(ICombatant target)
    {
        var keysToTick = target.StatusEffects.Keys.ToList();
        foreach (var key in keysToTick)
        {
            var status = target.StatusEffects[key];
            if (status.RemovedAtTurnEnd)
            {
                status.Amount = 0;
            }
            else if (status.DecaysEachTurn)
            {
                status.Amount = Math.Max(0, status.Amount - 1);
            }
        }

        if (target.HasStatus(StatusEffectType.Regen))
        {
            var regen = target.GetStatusAmount(StatusEffectType.Regen);
            target.Heal(regen);
        }

        if (target.HasStatus(StatusEffectType.Metallicize))
        {
            target.GainBlock(target.GetStatusAmount(StatusEffectType.Metallicize));
        }

        if (target.HasStatus(StatusEffectType.Ritual))
        {
            target.ApplyStatus(StatusEffectType.Strength, target.GetStatusAmount(StatusEffectType.Ritual));
        }

        var dead = target.StatusEffects.Where(kv => kv.Value.Amount <= 0).Select(kv => kv.Key).ToList();
        foreach (var k in dead) target.StatusEffects.Remove(k);
    }

    public bool CheckCombatEnd()
    {
        if (!Context.Player.IsAlive)
        {
            Phase = CombatPhase.Defeat;
            Context.Events.Publish(new CombatEndedEvent(false));
            return true;
        }
        if (Context.Enemies.All(e => !e.IsAlive))
        {
            Phase = CombatPhase.Victory;
            Context.Events.Publish(new CombatEndedEvent(true));
            return true;
        }
        return false;
    }
}

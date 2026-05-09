using SpireSkeleton.Core.Cards;
using SpireSkeleton.Core.Combat;
using SpireSkeleton.Core.Entities;
using SpireSkeleton.Core.Relics;
using SpireSkeleton.Core.StatusEffects;

namespace SpireSkeleton.Core.Events;

public record CombatStartedEvent(CombatContext Context) : IGameEvent;
public record CombatEndedEvent(bool Victory) : IGameEvent;
public record TurnStartedEvent(bool IsPlayerTurn, int TurnNumber) : IGameEvent;
public record TurnEndedEvent(bool IsPlayerTurn, int TurnNumber) : IGameEvent;
public record CardPlayedEvent(Card Card, ICombatant? Target) : IGameEvent;
public record CardDrawnEvent(Card Card) : IGameEvent;
public record CardDiscardedEvent(Card Card) : IGameEvent;
public record CardExhaustedEvent(Card Card) : IGameEvent;
public record DamageDealtEvent(ICombatant Source, ICombatant Target, int Amount) : IGameEvent;
public record PlayerDamagedEvent(int Amount) : IGameEvent;
public record EnemyKilledEvent(Enemy Enemy) : IGameEvent;
public record BlockGainedEvent(ICombatant Target, int Amount) : IGameEvent;
public record StatusEffectAppliedEvent(ICombatant Target, StatusEffectType Type, int Amount) : IGameEvent;
public record RelicAddedEvent(Relic Relic) : IGameEvent;
public record RoomEnteredEvent(string RoomType) : IGameEvent;
public record GoldGainedEvent(int Amount) : IGameEvent;
public record HpHealedEvent(ICombatant Target, int Amount) : IGameEvent;

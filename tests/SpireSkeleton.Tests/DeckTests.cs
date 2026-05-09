using SpireSkeleton.Core.Cards;
using SpireSkeleton.Core.Cards.Definitions;
using SpireSkeleton.Core.Entities;
using SpireSkeleton.Core.Random;
using Xunit;

namespace SpireSkeleton.Tests;

public class DeckTests
{
    private static Player BuildPlayer()
    {
        var player = new Player { MaxHp = 80, CurrentHp = 80, HandSize = 5 };
        foreach (var card in CardLibrary.GetIroncladStartingDeck())
        {
            player.MasterDeck.Add(card);
        }
        return player;
    }

    [Fact]
    public void StartingDeck_HasTenCards()
    {
        var player = BuildPlayer();
        Assert.Equal(10, player.MasterDeck.Count);
    }

    [Fact]
    public void StartCombatDeck_PopulatesDrawPile()
    {
        var player = BuildPlayer();
        player.StartCombatDeck(new SeededRandom(7));
        Assert.Equal(10, player.DrawPile.Count);
        Assert.Empty(player.Hand);
        Assert.Empty(player.DiscardPile);
    }

    [Fact]
    public void DrawCard_MovesCardFromDrawToHand()
    {
        var player = BuildPlayer();
        player.StartCombatDeck(new SeededRandom(7));
        var initialDraw = player.DrawPile.Count;
        var drawn = player.DrawCard();
        Assert.NotNull(drawn);
        Assert.Single(player.Hand);
        Assert.Equal(initialDraw - 1, player.DrawPile.Count);
    }

    [Fact]
    public void DrawCard_ReshufflesDiscardWhenDrawIsEmpty()
    {
        var player = BuildPlayer();
        player.DiscardPile.AddRange(player.MasterDeck.Select(c => c.Clone()));
        var drawn = player.DrawCard();
        Assert.NotNull(drawn);
        Assert.Single(player.Hand);
        Assert.Empty(player.DiscardPile);
    }

    [Fact]
    public void DiscardHand_MovesAllHandCardsToDiscard()
    {
        var player = BuildPlayer();
        player.Hand.Add(StrikeCard.Create());
        player.Hand.Add(DefendCard.Create());
        player.DiscardHand();
        Assert.Empty(player.Hand);
        Assert.Equal(2, player.DiscardPile.Count);
    }

    [Fact]
    public void Shuffle_PreservesCardCount()
    {
        var player = BuildPlayer();
        player.StartCombatDeck(new SeededRandom(7));
        var before = player.DrawPile.Count;
        player.ShuffleDrawPile(new SeededRandom(11));
        Assert.Equal(before, player.DrawPile.Count);
    }

    [Fact]
    public void CardClone_ProducesIndependentInstance()
    {
        var card = StrikeCard.Create();
        var clone = card.Clone();
        clone.Cost = 99;
        Assert.Equal(1, card.Cost);
        Assert.Equal(99, clone.Cost);
    }
}

using Xunit;
using YatzyWpf.Game;

namespace YatzyWpf.Tests;

public sealed class YatzyGameTests
{
    public static IEnumerable<object[]> ScoreCases =>
    [
        [YatzyCategory.Ones, new[] { 1, 1, 2, 3, 4 }, 2],
        [YatzyCategory.Twos, new[] { 2, 2, 2, 4, 6 }, 6],
        [YatzyCategory.OnePair, new[] { 3, 3, 4, 5, 6 }, 6],
        [YatzyCategory.OnePair, new[] { 2, 2, 5, 5, 6 }, 10],
        [YatzyCategory.TwoPairs, new[] { 2, 2, 6, 6, 1 }, 16],
        [YatzyCategory.ThreeOfAKind, new[] { 5, 5, 5, 2, 3 }, 15],
        [YatzyCategory.FourOfAKind, new[] { 4, 4, 4, 4, 1 }, 16],
        [YatzyCategory.SmallStraight, new[] { 5, 3, 1, 4, 2 }, 15],
        [YatzyCategory.LargeStraight, new[] { 6, 4, 2, 5, 3 }, 20],
        [YatzyCategory.FullHouse, new[] { 2, 2, 5, 5, 5 }, 19],
        [YatzyCategory.Chance, new[] { 1, 2, 3, 4, 5 }, 15],
        [YatzyCategory.Yatzy, new[] { 4, 4, 4, 4, 4 }, 50],
        [YatzyCategory.Yatzy, new[] { 4, 4, 4, 4, 3 }, 0]
    ];

    [Theory]
    [MemberData(nameof(ScoreCases))]
    public void CalculateScoreUsesRules(YatzyCategory category, int[] dice, int expectedScore)
    {
        Assert.Equal(expectedScore, YatzyGame.CalculateScore(category, dice));
    }

    [Fact]
    public void RollAgainKeepsHeldDiceAndRerollsOthers()
    {
        var values = new Queue<int>([1, 2, 3, 4, 5, 6, 1, 2, 3, 4]);
        var game = new YatzyGame(["Ada"], values.Dequeue);

        game.SetHeld(0, true);
        game.RollAgain();

        Assert.Equal(new[] { 1, 6, 1, 2, 3 }, game.Dice);
        Assert.Equal(2, game.RollsTaken);
    }

    [Fact]
    public void TurnAllowsAtMostThreeRolls()
    {
        var values = new Queue<int>(Enumerable.Repeat(2, 15));
        var game = new YatzyGame(["Ada"], values.Dequeue);
        for (var index = 1; index < 5; index++)
        {
            game.SetHeld(index, true);
        }

        game.RollAgain();
        game.RollAgain();

        Assert.Equal(3, game.RollsTaken);
        Assert.False(game.CanRoll);
        Assert.Throws<InvalidOperationException>(() => game.RollAgain());
        Assert.Throws<InvalidOperationException>(() => game.SetHeld(0, true));
    }

    [Fact]
    public void OmslagStartsTurnOverOnlyOnce()
    {
        var values = new Queue<int>(Enumerable.Range(1, 10).Select(value => (value - 1) % 6 + 1));
        var game = new YatzyGame(["Ada"], values.Dequeue);
        game.SetHeld(0, true);

        game.UseOmslag();

        Assert.Equal(new[] { 6, 1, 2, 3, 4 }, game.Dice);
        Assert.All(game.Held, held => Assert.False(held));
        Assert.Equal(1, game.RollsTaken);
        Assert.True(game.OmslagUsed);
        Assert.Throws<InvalidOperationException>(() => game.UseOmslag());
    }

    [Fact]
    public void EmptyPlayerNamesAreRejected()
    {
        var exception = Assert.Throws<ArgumentException>(() => new YatzyGame(["Ada", " "], () => 1));

        Assert.Equal("Alle spillere skal have et navn.", exception.Message);
    }

    [Theory]
    [InlineData(62, 0)]
    [InlineData(63, 50)]
    public void UpperBonusIsGrantedAtSixtyThreePoints(int upperTotal, int expectedBonus)
    {
        var values = RollsForUpperTotal(upperTotal);
        var game = new YatzyGame(["Ada"], values.Dequeue);

        foreach (var category in YatzyCategories.All.Where(category => category.IsUpperSection()))
        {
            game.Score(category);
        }

        Assert.Equal(upperTotal, game.CurrentPlayer.UpperSubtotal);
        Assert.Equal(expectedBonus, game.CurrentPlayer.UpperBonus);
    }

    [Fact]
    public void ZeroCanBeScoredAndAnOccupiedCategoryCannotBeOverwritten()
    {
        var game = new YatzyGame(["Ada"], () => 6);

        Assert.Equal(0, game.Score(YatzyCategory.Yatzy, setToZero: true));
        Assert.Equal(0, game.CurrentPlayer.Scores[YatzyCategory.Yatzy]);
        Assert.Throws<InvalidOperationException>(() => game.Score(YatzyCategory.Yatzy));
        Assert.DoesNotContain(YatzyCategory.Yatzy, game.AvailableScores.Keys);
    }

    [Fact]
    public void TiedPlayersAreBothWinnersAfterAllCategoriesAreFilled()
    {
        var game = new YatzyGame(["Ada", "Bo"], () => 1);

        foreach (var category in YatzyCategories.All)
        {
            game.Score(category, setToZero: true);
            game.Score(category, setToZero: true);
        }

        Assert.True(game.IsFinished);
        Assert.Equal(new[] { "Ada", "Bo" }, game.Winners.Select(player => player.Name));
        Assert.Throws<InvalidOperationException>(() => game.Score(YatzyCategory.Ones));
    }

    private static Queue<int> RollsForUpperTotal(int expectedTotal)
    {
        var rolls = expectedTotal switch
        {
            62 => new[]
            {
                new[] { 2, 2, 2, 2, 2 },
                new[] { 1, 1, 1, 1, 1 },
                new[] { 1, 1, 1, 1, 1 },
                new[] { 4, 4, 4, 1, 2 },
                new[] { 5, 5, 5, 5, 1 },
                new[] { 6, 6, 6, 6, 6 }
            },
            63 => new[]
            {
                new[] { 2, 2, 2, 2, 2 },
                new[] { 1, 1, 1, 1, 1 },
                new[] { 1, 1, 1, 1, 1 },
                new[] { 4, 4, 1, 2, 3 },
                new[] { 5, 5, 5, 5, 5 },
                new[] { 6, 6, 6, 6, 6 }
            },
            _ => throw new ArgumentOutOfRangeException(nameof(expectedTotal))
        };

        return new Queue<int>(rolls.SelectMany(roll => roll).Concat(Enumerable.Repeat(1, 5)));
    }
}

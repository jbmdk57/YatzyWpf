namespace YatzyWpf.Game;

public sealed class YatzyGame
{
    private readonly Func<int> _nextDieValue;
    private readonly List<YatzyPlayer> _players;
    private readonly int[] _dice = new int[5];
    private readonly bool[] _held = new bool[5];
    private int _currentPlayerIndex;

    public YatzyGame(IEnumerable<string> playerNames, Func<int>? nextDieValue = null)
    {
        ArgumentNullException.ThrowIfNull(playerNames);
        var names = playerNames.Select(name => name?.Trim() ?? string.Empty).ToArray();

        if (names.Length is < 1 or > 4)
        {
            throw new ArgumentException("Der skal være mellem 1 og 4 spillere.");
        }

        if (names.Any(string.IsNullOrWhiteSpace))
        {
            throw new ArgumentException("Alle spillere skal have et navn.");
        }

        _players = names.Select(name => new YatzyPlayer(name)).ToList();
        _nextDieValue = nextDieValue ?? (() => Random.Shared.Next(1, 7));
        BeginTurn();
    }

    public IReadOnlyList<YatzyPlayer> Players => _players;

    public YatzyPlayer CurrentPlayer => _players[_currentPlayerIndex];

    public IReadOnlyList<int> Dice => _dice;

    public IReadOnlyList<bool> Held => _held;

    public int RollsTaken { get; private set; }

    public bool OmslagUsed { get; private set; }

    public bool IsFinished => _players.All(player => player.IsScorecardComplete);

    public int RollsRemaining => Math.Max(0, 3 - RollsTaken);

    public bool CanRoll => !IsFinished && RollsTaken < 3 && _held.Any(value => !value);

    public bool CanUseOmslag => !IsFinished && !OmslagUsed;

    public IReadOnlyDictionary<YatzyCategory, int> AvailableScores => YatzyCategories.All
        .Where(category => !CurrentPlayer.Scores[category].HasValue)
        .ToDictionary(category => category, category => CalculateScore(category, _dice));

    public IReadOnlyList<YatzyPlayer> Winners
    {
        get
        {
            if (!IsFinished)
            {
                return Array.Empty<YatzyPlayer>();
            }

            var highestScore = _players.Max(player => player.TotalScore);
            return _players.Where(player => player.TotalScore == highestScore).ToArray();
        }
    }

    public void SetHeld(int dieIndex, bool held)
    {
        EnsureGameInProgress();

        if (dieIndex is < 0 or >= 5)
        {
            throw new ArgumentOutOfRangeException(nameof(dieIndex));
        }

        if (RollsTaken >= 3)
        {
            throw new InvalidOperationException("Der er ikke flere kast tilbage i denne tur.");
        }

        _held[dieIndex] = held;
    }

    public void RollAgain()
    {
        EnsureGameInProgress();

        if (!CanRoll)
        {
            throw new InvalidOperationException("Du kan ikke kaste flere terninger i denne tur.");
        }

        for (var index = 0; index < _dice.Length; index++)
        {
            if (!_held[index])
            {
                _dice[index] = NextDieValue();
            }
        }

        RollsTaken++;
    }

    public void UseOmslag()
    {
        EnsureGameInProgress();

        if (!CanUseOmslag)
        {
            throw new InvalidOperationException("Omslag er allerede brugt i denne tur.");
        }

        OmslagUsed = true;
        Array.Fill(_held, false);
        Array.Fill(_dice, 0);
        RollsTaken = 0;
        RollAllDice();
    }

    public int Score(YatzyCategory category, bool setToZero = false)
    {
        EnsureGameInProgress();

        if (!Enum.IsDefined(category))
        {
            throw new ArgumentOutOfRangeException(nameof(category));
        }

        if (CurrentPlayer.Scores[category].HasValue)
        {
            throw new InvalidOperationException("Denne kategori er allerede udfyldt.");
        }

        var score = setToZero ? 0 : CalculateScore(category, _dice);
        CurrentPlayer.SetScore(category, score);

        if (!IsFinished)
        {
            _currentPlayerIndex = (_currentPlayerIndex + 1) % _players.Count;
            BeginTurn();
        }

        return score;
    }

    public static int CalculateScore(YatzyCategory category, IReadOnlyList<int> dice)
    {
        ArgumentNullException.ThrowIfNull(dice);

        if (dice.Count != 5 || dice.Any(value => value is < 1 or > 6))
        {
            throw new ArgumentException("Et kast skal bestå af fem terninger med værdier fra 1 til 6.", nameof(dice));
        }

        var counts = Enumerable.Range(1, 6).Select(value => dice.Count(die => die == value)).ToArray();
        var total = dice.Sum();

        return category switch
        {
            YatzyCategory.Ones => counts[0],
            YatzyCategory.Twos => counts[1] * 2,
            YatzyCategory.Threes => counts[2] * 3,
            YatzyCategory.Fours => counts[3] * 4,
            YatzyCategory.Fives => counts[4] * 5,
            YatzyCategory.Sixes => counts[5] * 6,
            YatzyCategory.OnePair => HighestOfAKind(counts, 2),
            YatzyCategory.TwoPairs => ScoreTwoPairs(counts),
            YatzyCategory.ThreeOfAKind => HighestOfAKind(counts, 3),
            YatzyCategory.FourOfAKind => HighestOfAKind(counts, 4),
            YatzyCategory.SmallStraight => dice.Order().SequenceEqual(new[] { 1, 2, 3, 4, 5 }) ? 15 : 0,
            YatzyCategory.LargeStraight => dice.Order().SequenceEqual(new[] { 2, 3, 4, 5, 6 }) ? 20 : 0,
            YatzyCategory.FullHouse => IsFullHouse(counts) ? total : 0,
            YatzyCategory.Chance => total,
            YatzyCategory.Yatzy => counts.Contains(5) ? 50 : 0,
            _ => throw new ArgumentOutOfRangeException(nameof(category))
        };
    }

    private static int HighestOfAKind(IReadOnlyList<int> counts, int requiredCount)
    {
        for (var value = counts.Count; value >= 1; value--)
        {
            if (counts[value - 1] >= requiredCount)
            {
                return value * requiredCount;
            }
        }

        return 0;
    }

    private static int ScoreTwoPairs(IReadOnlyList<int> counts)
    {
        var pairs = Enumerable.Range(1, 6)
            .Where(value => counts[value - 1] >= 2)
            .OrderDescending()
            .Take(2)
            .ToArray();

        return pairs.Length == 2 ? pairs.Sum(value => value * 2) : 0;
    }

    private static bool IsFullHouse(IReadOnlyList<int> counts) => counts.Count(count => count == 3) == 1
        && counts.Count(count => count == 2) == 1;

    private int NextDieValue()
    {
        var value = _nextDieValue();

        if (value is < 1 or > 6)
        {
            throw new InvalidOperationException("Terningkastet skal være mellem 1 og 6.");
        }

        return value;
    }

    private void RollAllDice()
    {
        for (var index = 0; index < _dice.Length; index++)
        {
            _dice[index] = NextDieValue();
        }

        RollsTaken = 1;
    }

    private void BeginTurn()
    {
        Array.Fill(_held, false);
        Array.Fill(_dice, 0);
        RollsTaken = 0;
        OmslagUsed = false;
        RollAllDice();
    }

    private void EnsureGameInProgress()
    {
        if (IsFinished)
        {
            throw new InvalidOperationException("Spillet er afsluttet.");
        }
    }
}

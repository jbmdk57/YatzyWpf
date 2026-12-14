namespace YatzyWpf.Game;

public enum YatzyCategory
{
    Ones,
    Twos,
    Threes,
    Fours,
    Fives,
    Sixes,
    OnePair,
    TwoPairs,
    ThreeOfAKind,
    FourOfAKind,
    SmallStraight,
    LargeStraight,
    FullHouse,
    Chance,
    Yatzy
}

public static class YatzyCategories
{
    public static readonly IReadOnlyList<YatzyCategory> All = Enum.GetValues<YatzyCategory>();

    public static string DanishName(this YatzyCategory category) => category switch
    {
        YatzyCategory.Ones => "1'ere",
        YatzyCategory.Twos => "2'ere",
        YatzyCategory.Threes => "3'ere",
        YatzyCategory.Fours => "4'ere",
        YatzyCategory.Fives => "5'ere",
        YatzyCategory.Sixes => "6'ere",
        YatzyCategory.OnePair => "Et par",
        YatzyCategory.TwoPairs => "To par",
        YatzyCategory.ThreeOfAKind => "Tre ens",
        YatzyCategory.FourOfAKind => "Fire ens",
        YatzyCategory.SmallStraight => "Lav",
        YatzyCategory.LargeStraight => "Høj",
        YatzyCategory.FullHouse => "Fuldt hus",
        YatzyCategory.Chance => "Chance",
        YatzyCategory.Yatzy => "Yatzy",
        _ => throw new ArgumentOutOfRangeException(nameof(category))
    };

    public static bool IsUpperSection(this YatzyCategory category) => category <= YatzyCategory.Sixes;
}

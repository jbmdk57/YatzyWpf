namespace YatzyWpf.Game;

public sealed class YatzyPlayer
{
    private readonly Dictionary<YatzyCategory, int?> _scores = YatzyCategories.All.ToDictionary(category => category, _ => (int?)null);

    internal YatzyPlayer(string name)
    {
        Name = name;
    }

    public string Name { get; }

    public IReadOnlyDictionary<YatzyCategory, int?> Scores => _scores;

    public int UpperSubtotal => _scores
        .Where(pair => pair.Key.IsUpperSection() && pair.Value.HasValue)
        .Sum(pair => pair.Value!.Value);

    public int UpperBonus => UpperSubtotal >= 63 ? 50 : 0;

    public int LowerSubtotal => _scores
        .Where(pair => !pair.Key.IsUpperSection() && pair.Value.HasValue)
        .Sum(pair => pair.Value!.Value);

    public int TotalScore => UpperSubtotal + UpperBonus + LowerSubtotal;

    public bool IsScorecardComplete => _scores.Values.All(score => score.HasValue);

    internal void SetScore(YatzyCategory category, int score)
    {
        _scores[category] = score;
    }
}

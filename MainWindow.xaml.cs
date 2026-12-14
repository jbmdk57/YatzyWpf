using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Shapes;
using YatzyWpf.Game;

namespace YatzyWpf;

public partial class MainWindow : Window
{
    private readonly List<TextBox> _playerNameTextBoxes = [];
    private YatzyGame? _game;

    public MainWindow()
    {
        InitializeComponent();
        AddPlayerNameInput("Spiller 1");
        AddPlayerNameInput("Spiller 2");
        UpdatePlayerButtons();
    }

    private void AddPlayer_Click(object sender, RoutedEventArgs e)
    {
        if (_playerNameTextBoxes.Count >= 4)
        {
            return;
        }

        AddPlayerNameInput($"Spiller {_playerNameTextBoxes.Count + 1}");
        UpdatePlayerButtons();
        SetupMessage.Text = string.Empty;
    }

    private void RemovePlayer_Click(object sender, RoutedEventArgs e)
    {
        if (_playerNameTextBoxes.Count <= 1)
        {
            return;
        }

        var textBox = _playerNameTextBoxes[^1];
        _playerNameTextBoxes.RemoveAt(_playerNameTextBoxes.Count - 1);
        PlayerNameInputs.Children.Remove(textBox);
        UpdatePlayerButtons();
        SetupMessage.Text = string.Empty;
    }

    private void StartGame_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            _game = new YatzyGame(_playerNameTextBoxes.Select(textBox => textBox.Text));
            SetupPanel.Visibility = Visibility.Collapsed;
            GamePanel.Visibility = Visibility.Visible;
            SetupMessage.Text = string.Empty;
            RefreshGameView();
        }
        catch (ArgumentException exception)
        {
            SetupMessage.Text = exception.Message;
        }
    }

    private void Roll_Click(object sender, RoutedEventArgs e)
    {
        if (_game is null)
        {
            return;
        }

        try
        {
            _game.RollAgain();
            GameMessage.Text = string.Empty;
            RefreshGameView();
        }
        catch (InvalidOperationException exception)
        {
            GameMessage.Text = exception.Message;
        }
    }

    private void Omslag_Click(object sender, RoutedEventArgs e)
    {
        if (_game is null)
        {
            return;
        }

        try
        {
            _game.UseOmslag();
            GameMessage.Text = "Turens tidligere kast er annulleret. Du starter turen forfra.";
            RefreshGameView();
        }
        catch (InvalidOperationException exception)
        {
            GameMessage.Text = exception.Message;
        }
    }

    private void SaveScore_Click(object sender, RoutedEventArgs e)
    {
        if (_game is null || CategoryComboBox.SelectedItem is not CategoryOption selectedOption)
        {
            GameMessage.Text = "Vælg en ledig kategori først.";
            return;
        }

        try
        {
            var scoringPlayerName = _game.CurrentPlayer.Name;
            var scored = _game.Score(selectedOption.Category, ZeroScoreCheckBox.IsChecked == true);
            ZeroScoreCheckBox.IsChecked = false;
            GameMessage.Text = _game.IsFinished
                ? string.Empty
                : $"{scoringPlayerName} fik {scored} point.";
            RefreshGameView();
        }
        catch (InvalidOperationException exception)
        {
            GameMessage.Text = exception.Message;
        }
    }

    private void RefreshGameView()
    {
        if (_game is null)
        {
            return;
        }

        var currentPlayer = _game.CurrentPlayer;
        CurrentPlayerText.Text = currentPlayer.Name;
        CurrentPlayerScoreText.Text = currentPlayer.TotalScore.ToString();
        TurnStatusText.Text = $"Kast {_game.RollsTaken} af 3 · {_game.RollsRemaining} kast tilbage";
        RollButton.IsEnabled = _game.CanRoll;
        OmslagButton.IsEnabled = _game.CanUseOmslag;
        SaveScoreButton.IsEnabled = !_game.IsFinished;
        CategoryComboBox.IsEnabled = !_game.IsFinished;
        ZeroScoreCheckBox.IsEnabled = !_game.IsFinished;

        RenderDice();
        RenderCategories();
        RenderScorecard();
        RenderEndGame();
    }

    private void RenderDice()
    {
        if (_game is null)
        {
            return;
        }

        DicePanel.Children.Clear();

        for (var index = 0; index < _game.Dice.Count; index++)
        {
            var row = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 4, 0, 4)
            };

            var die = CreateDie(_game.Dice[index]);
            row.Children.Add(die);

            var dieIndex = index;
            var holdBox = new CheckBox
            {
                Content = "Hold",
                IsChecked = _game.Held[index],
                IsEnabled = !_game.IsFinished && _game.RollsTaken < 3,
                FontSize = 15,
                Foreground = (Brush)FindResource("InkBrush"),
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(18, 0, 0, 0)
            };
            holdBox.Checked += (_, _) => SetDieHeld(dieIndex, true);
            holdBox.Unchecked += (_, _) => SetDieHeld(dieIndex, false);
            row.Children.Add(holdBox);
            DicePanel.Children.Add(row);
        }
    }

    private void SetDieHeld(int index, bool held)
    {
        if (_game is null || _game.IsFinished || _game.RollsTaken >= 3)
        {
            return;
        }

        _game.SetHeld(index, held);
        RollButton.IsEnabled = _game.CanRoll;
    }

    private static Border CreateDie(int value)
    {
        var border = new Border
        {
            Width = 58,
            Height = 58,
            CornerRadius = new CornerRadius(10),
            Background = Brushes.White,
            BorderBrush = new SolidColorBrush(Color.FromRgb(203, 213, 225)),
            BorderThickness = new Thickness(1),
            Padding = new Thickness(8)
        };
        var grid = new Grid();

        for (var index = 0; index < 3; index++)
        {
            grid.RowDefinitions.Add(new RowDefinition());
            grid.ColumnDefinitions.Add(new ColumnDefinition());
        }

        var pips = value switch
        {
            1 => new[] { (1, 1) },
            2 => new[] { (0, 0), (2, 2) },
            3 => new[] { (0, 0), (1, 1), (2, 2) },
            4 => new[] { (0, 0), (0, 2), (2, 0), (2, 2) },
            5 => new[] { (0, 0), (0, 2), (1, 1), (2, 0), (2, 2) },
            6 => new[] { (0, 0), (0, 2), (1, 0), (1, 2), (2, 0), (2, 2) },
            _ => Array.Empty<(int, int)>()
        };

        foreach (var (row, column) in pips)
        {
            var pip = new Ellipse
            {
                Width = 7,
                Height = 7,
                Fill = new SolidColorBrush(Color.FromRgb(23, 43, 77)),
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };
            Grid.SetRow(pip, row);
            Grid.SetColumn(pip, column);
            grid.Children.Add(pip);
        }

        border.Child = grid;
        return border;
    }

    private void RenderCategories()
    {
        if (_game is null)
        {
            return;
        }

        var options = _game.AvailableScores
            .Select(pair => new CategoryOption(pair.Key, pair.Value))
            .ToArray();
        CategoryComboBox.ItemsSource = options;
        CategoryComboBox.SelectedIndex = options.Length > 0 ? 0 : -1;
    }

    private void RenderScorecard()
    {
        if (_game is null)
        {
            return;
        }

        ScoreDataGrid.Columns.Clear();
        ScoreDataGrid.Columns.Add(new DataGridTextColumn
        {
            Header = "Kategori",
            Binding = new Binding(nameof(ScoreRow.Category)),
            Width = new DataGridLength(1.3, DataGridLengthUnitType.Star)
        });

        for (var playerIndex = 0; playerIndex < _game.Players.Count; playerIndex++)
        {
            ScoreDataGrid.Columns.Add(new DataGridTextColumn
            {
                Header = _game.Players[playerIndex].Name,
                Binding = new Binding($"Values[{playerIndex}]"),
                Width = new DataGridLength(1, DataGridLengthUnitType.Star)
            });
        }

        var rows = new List<ScoreRow>
        {
            new("ØVRE SEKTION", EmptyValues()),
        };

        rows.AddRange(YatzyCategories.All
            .Where(category => category.IsUpperSection())
            .Select(category => new ScoreRow(
                category.DanishName(),
                _game.Players.Select(player => FormatScore(player.Scores[category])).ToArray())));
        rows.Add(new ScoreRow("Sum øvre", _game.Players.Select(player => player.UpperSubtotal.ToString()).ToArray()));
        rows.Add(new ScoreRow("Bonus", _game.Players.Select(player => player.UpperBonus.ToString()).ToArray()));
        rows.Add(new ScoreRow("NEDRE SEKTION", EmptyValues()));
        rows.AddRange(YatzyCategories.All
            .Where(category => !category.IsUpperSection())
            .Select(category => new ScoreRow(
                category.DanishName(),
                _game.Players.Select(player => FormatScore(player.Scores[category])).ToArray())));
        rows.Add(new ScoreRow("Sum nedre", _game.Players.Select(player => player.LowerSubtotal.ToString()).ToArray()));
        rows.Add(new ScoreRow("Samlet point", _game.Players.Select(player => player.TotalScore.ToString()).ToArray()));
        ScoreDataGrid.ItemsSource = rows;
    }

    private void RenderEndGame()
    {
        if (_game is null || !_game.IsFinished)
        {
            EndGameText.Text = string.Empty;
            return;
        }

        var winners = _game.Winners;
        EndGameText.Text = winners.Count == 1
            ? $"Spillet er slut. {winners[0].Name} vinder med {winners[0].TotalScore} point!"
            : $"Spillet er slut. Det blev uafgjort mellem {string.Join(", ", winners.Select(player => player.Name))} med {winners[0].TotalScore} point hver.";
        TurnStatusText.Text = "Alle felter er udfyldt.";
    }

    private string[] EmptyValues() => Enumerable.Repeat(string.Empty, _playerNameTextBoxes.Count).ToArray();

    private static string FormatScore(int? score) => score?.ToString() ?? "—";

    private void AddPlayerNameInput(string name)
    {
        var textBox = new TextBox
        {
            Text = name,
            Width = 220,
            Margin = new Thickness(0, 0, 12, 10)
        };
        _playerNameTextBoxes.Add(textBox);
        PlayerNameInputs.Children.Add(textBox);
    }

    private void UpdatePlayerButtons()
    {
        AddPlayerButton.IsEnabled = _playerNameTextBoxes.Count < 4;
        RemovePlayerButton.IsEnabled = _playerNameTextBoxes.Count > 1;
    }

    private sealed record CategoryOption(YatzyCategory Category, int Score)
    {
        public string DisplayText => $"{Category.DanishName()} – {Score} point";
    }

    private sealed record ScoreRow(string Category, string[] Values);
}

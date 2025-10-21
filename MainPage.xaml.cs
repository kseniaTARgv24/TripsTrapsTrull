using System.Text.RegularExpressions;

namespace TripsTrapsTrull
{
    public partial class MainPage : ContentPage
    {
        private Button[,] buttons = new Button[3, 3];
        private Game game;

        private int scoreX = 0;
        private int scoreO = 0;

        private int boardSize = 3;

        public MainPage()
        {
            InitializeComponent();
            LoadStats();
            UpdateScore();
            game = new Game();
            CreateGrid();
        }

        private void CreateGrid()
        {
            GameGrid.RowDefinitions.Clear();
            GameGrid.ColumnDefinitions.Clear();
            GameGrid.Children.Clear();

            buttons = new Button[boardSize, boardSize];
            game = new Game();

            GameGrid.HeightRequest = Math.Min(500, 80 * boardSize);
            GameGrid.WidthRequest = GameGrid.HeightRequest;

            for (int row = 0; row < boardSize; row++)
            {
                for (int col = 0; col < boardSize; col++)
                {
                    var button = new Button
                    {
                        FontSize = Math.Max(18, 40 - boardSize * 4),
                        BackgroundColor = Colors.LightGray
                    };
                    button.Clicked += OnCellClicked;
                    GameGrid.Add(button, col, row);
                    buttons[row, col] = button;
                }
            }
        }

        private bool playWithBot = false;

        private void OnPlayWithBotClicked(object sender, EventArgs e)
        {
            playWithBot = !playWithBot;
            DisplayAlert("Bot", playWithBot ? "You are playing against the bot" : "You are playing against a human", "OK");
        }

        private async void OnCellClicked(object sender, EventArgs e)
        {
            var button = (Button)sender;
            int row = Grid.GetRow(button);
            int col = Grid.GetColumn(button);

            if (!game.MakeMove(row, col)) return;

            button.Text = game.Board[row, col].ToString();
            button.IsEnabled = false;

            if (game.CheckWinner(out char winner))
            {
                if (winner == 'X') scoreX++;
                else if (winner == 'O') scoreO++;
                UpdateScore();
                SaveStats();

                await DisplayAlert("Game Over", $"{winner} wins!", "OK");
                ResetBoard();
            }
            else if (game.IsDraw())
            {
                await DisplayAlert("Game Over", "It's a draw!", "OK");
                ResetBoard();
            }
            if (playWithBot && game.CurrentPlayer == 'O')
            {
                MakeBotMove();
            }
        }

        private void MakeBotMove()
        {
            Random rnd = new Random();
            int row, col;
            do
            {
                row = rnd.Next(boardSize);
                col = rnd.Next(boardSize);
            }
            while (game.Board[row, col] != '\0');

            game.MakeMove(row, col);
            var button = buttons[row, col];
            button.Text = game.Board[row, col].ToString();
            button.IsEnabled = false;
        }

        private void ResetBoard()
        {
            game = new Game();
            if (buttons == null) return;
            for (int r = 0; r < boardSize; r++)
                for (int c = 0; c < boardSize; c++)
                {
                    var btn = buttons[r, c];
                    if (btn != null)
                    {
                        btn.Text = string.Empty;
                        btn.IsEnabled = true;
                    }
                }
        }

        private void OnNewGameClicked(object sender, EventArgs e)
        {
            ResetBoard();
        }

        private void OnWhoStartsClicked(object sender, EventArgs e)
        {
            game.RandomizeStarter();
            DisplayAlert("Start", $"First player: {game.CurrentPlayer}", "OK");
        }

        private void UpdateScore()
        {
            scoreLabel.Text = $"X: {scoreX} | O: {scoreO}";
        }

        private void LoadStats()
        {
            scoreX = Preferences.Get("ScoreX", 0);
            scoreO = Preferences.Get("ScoreO", 0);
        }

        private void SaveStats()
        {
            Preferences.Set("ScoreX", scoreX);
            Preferences.Set("ScoreO", scoreO);
        }

        private void ResetStats()
        {
            scoreX = 0;
            scoreO = 0;
            SaveStats();
            UpdateScore();
        }

        private async void OnRulesClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new Rules());
        }

        private void OnResetStatsClicked(object sender, EventArgs e)
        {
            ResetStats();
        }
    }
}

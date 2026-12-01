using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using 종합_미니게임.Resources;
using MediaPlayer = System.Windows.Media.MediaPlayer;

namespace 종합_미니게임
{
    public partial class gamelist : Form
    {
        private const int NumberMatchingIndex = 0;
        private const int RockPaperScissorsIndex = 1;
        private const int DiceGameIndex = 2;
        private const string NumberMatchingScoreFile = "number_matching_best_score.txt";
        private const string RockPaperScissorsScoreFile = "rps_best_score.txt";
        private const string DiceScoreFile = "dice_best_score.txt";
        public gamelist()
        {
            InitializeComponent();
            gamesListBox.SelectedIndex = RockPaperScissorsIndex;
            gamesListBox.SelectedIndex = DiceGameIndex;
        }

        private void GamesListBox_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0)
                return;

            bool selected = (e.State & DrawItemState.Selected) != 0;
            Color background = selected ? Color.FromArgb(223, 234, 255) : gamesListBox.BackColor;
            using (var brush = new SolidBrush(background))
            {
                e.Graphics.FillRectangle(brush, e.Bounds);
            }

            var textBounds = new Rectangle(e.Bounds.X + 14, e.Bounds.Y, Math.Max(0, e.Bounds.Width - 28), e.Bounds.Height);
            TextRenderer.DrawText(e.Graphics, gamesListBox.Items[e.Index].ToString(), e.Font, textBounds,
                Color.FromArgb(23, 37, 68), TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
                TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            e.DrawFocusRectangle();
        }

        private void GamesListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateGameDetails();
        }

        private void UpdateGameDetails()
        {
            int index = gamesListBox.SelectedIndex;
            lblGameName.Text = gamesListBox.SelectedItem as string ?? "게임을 선택하세요";

            string scoreFile = null;
            switch (index)
            {
                case NumberMatchingIndex:
                    scoreFile = NumberMatchingScoreFile;
                    lblDescription.Text = "1부터 100 사이의 숫자를 10회 안에 맞혀 보세요.\r\n더 적은 시도로 맞힐수록 점수가 높아요.";
                    break;
                case RockPaperScissorsIndex:
                    scoreFile = RockPaperScissorsScoreFile;
                    lblDescription.Text = "가위·바위·보 버튼을 눌러 5라운드를 진행하세요.\r\n승리 20점 · 무승부 10점 · 패배 0점";
                    break;
                case DiceGameIndex:
                    scoreFile = DiceScoreFile;
                    lblDescription.Text = "주사위를 굴려 5라운드를 진행하세요. \r\n컴퓨터보다 높은 숫자를 올려야합니다.\r\n승리 20점 · 무승부 10점 · 패배 0점.";
                    break;
                default:
                    lblDescription.Text = "왼쪽 목록에서 게임을 고르면 설명을 볼 수 있습니다.";
                    break;
            }
            bool ready = scoreFile != null;
            lblBestScore.Text = ready ? ReadBestScore(scoreFile) : string.Empty;
            runGameButton.Enabled = ready;
            runGameButton.Text = ready ? "게임 실행" : "준비 중";
            runGameButton.BackColor = ready ? Color.FromArgb(54, 98, 227) : Color.FromArgb(222, 229, 242);
        }

        private static string GetBestScorePath(string fileName)
        {
            return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "MiniGameHub", fileName);
        }

        private static int? ReadSavedScore(string path)
        {
            if (File.Exists(path) && int.TryParse(File.ReadAllText(path), out int score))
                return score;

            return null;
        }

        private static string ReadBestScore(string fileName)
        {
            try
            {
                int? score = ReadSavedScore(GetBestScorePath(fileName));
                if (score.HasValue)
                    return $"최고 점수 {score.Value}점";
            }
            catch (IOException)
            {
                return "최고 점수를 불러오지 못했습니다";
            }
            catch (UnauthorizedAccessException)
            {
                return "최고 점수를 불러오지 못했습니다";
            }

            return "아직 저장된 기록이 없습니다";
        }

        private static int UpdateBestScore(string path, int score)
        {
            try
            {
                int? previous = ReadSavedScore(path);
                if (previous.HasValue && previous.Value >= score)
                    return previous.Value;

                Directory.CreateDirectory(Path.GetDirectoryName(path));
                File.WriteAllText(path, score.ToString());
            }
            catch (IOException)
            {
                // 저장할 수 없어도 이번 점수는 결과창에 표시합니다.
            }
            catch (UnauthorizedAccessException)
            {
                // 저장 권한이 없는 경우에도 게임을 마칠 수 있습니다.
            }

            return score;
        }

        private static DialogResult ShowGameResult(Form owner, string gameName, string scoreFile, int score)
        {
            int bestScore = UpdateBestScore(GetBestScorePath(scoreFile), score);
            using (var resultForm = new ResultForm())
            {
                resultForm.SetGameName(gameName);
                resultForm.SetScore(score, bestScore);

                var roundEndSound = new MediaPlayer();
                try
                {
                    string path = Path.Combine(Application.StartupPath, "round_end.wav");
                    if (File.Exists(path))
                    {
                        roundEndSound.Open(new Uri(path));
                        roundEndSound.Play();
                    }

                    return resultForm.ShowDialog(owner);
                }
                finally
                {
                    roundEndSound.Close();
                }
            }
        }

        private void RunGameButton_Click(object sender, EventArgs e)
        {
            Form game;
            switch (gamesListBox.SelectedIndex)
            {
                case NumberMatchingIndex:
                    var numberMatching = new NumberMatching();
                    numberMatching.ShowGameResult = (score, summary) =>
                        ShowGameResult(numberMatching, "숫자 맞히기\n" + summary, NumberMatchingScoreFile, score);
                    game = numberMatching;
                    break;
                case DiceGameIndex:
                    var dice = new global::DiceGame.DiceGame();
                    dice.ShowGameResult = score =>
                        ShowGameResult(dice, "주사위 굴리기", DiceScoreFile, score);
                    game = dice;
                    break;
                case RockPaperScissorsIndex:
                    game = new Rockpaperscissors();
                    break;
                default:
                    return;
            }

            var menu = Owner as main;
            try
            {
                using (game)
                {
                    menu?.StopMenuTheme();
                    game.ShowDialog(this);
                }
            }
            finally
            {
                menu?.PlayMenuTheme();
            }

            UpdateGameDetails();
        }

        private void selectionLayout_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}

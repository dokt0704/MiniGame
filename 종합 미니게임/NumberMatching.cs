using System;
using System.IO;
using System.Media;
using System.Windows.Forms;

namespace 종합_미니게임
{
    public partial class NumberMatching : Form
    {
        private const int MaxAttempts = 10;
        private const int PointsPerAttempt = 20;
        private readonly Random random = new Random();
        private readonly SoundPlayer numberTheme = new SoundPlayer(
            Path.Combine(Application.StartupPath, "number_guess_bgm_loop.wav"));

        private int answer;
        private int attempts;
        private bool invalidGuessEdit;

        internal Func<int, string, DialogResult> ShowGameResult { get; set; }

        public NumberMatching()
        {
            InitializeComponent();
            numGuess.Leave += GuessInput_Leave;
        }

        private void StartNewGame()
        {
            answer = random.Next((int)numGuess.Minimum, (int)numGuess.Maximum + 1);
            attempts = 0;
            numGuess.Value = numGuess.Minimum;
            invalidGuessEdit = false;
            numGuess.Enabled = true;
            btnSubmit.Enabled = true;
            lblHint.Text = "숫자를 입력하고 확인을 누르세요.";
            UpdateAttempts();
            FocusGuess();
        }

        private void GuessInput_Leave(object sender, EventArgs e)
        {
            // NumericUpDown can adjust the text automatically when it loses focus.
            invalidGuessEdit = !TryReadGuess(out _);
        }

        private bool TryReadGuess(out int guess)
        {
            return int.TryParse(numGuess.Text, out guess) && guess >= numGuess.Minimum && guess <= numGuess.Maximum;
        }

        private void SubmitGuess_Click(object sender, EventArgs e)
        {
            if ((!numGuess.ContainsFocus && invalidGuessEdit) || !TryReadGuess(out int guess))
            {
                invalidGuessEdit = false;
                lblHint.Text = $"{numGuess.Minimum}부터 {numGuess.Maximum} 사이의 정수를 입력하세요.";
                FocusGuess();
                return;
            }

            numGuess.Value = guess;
            attempts++;
            UpdateAttempts();

            bool correct = guess == answer;
            if (correct || attempts == MaxAttempts)
            {
                FinishGame(correct);
                return;
            }

            lblHint.Text = guess < answer
                ? $"{guess}보다 더 높은 숫자예요."
                : $"{guess}보다 더 낮은 숫자예요.";
            FocusGuess();
        }

        private void UpdateAttempts()
        {
            lblAttempts.Text = $"남은 시도 {MaxAttempts - attempts}회 / {MaxAttempts}회";
        }

        private void FocusGuess()
        {
            numGuess.Select();
            numGuess.Select(0, numGuess.Text.Length);
        }

        private void FinishGame(bool correct)
        {
            btnSubmit.Enabled = false;
            numGuess.Enabled = false;

            int score = correct ? (MaxAttempts - attempts + 1) * PointsPerAttempt : 0;
            string summary = correct
                ? $"정답! {attempts}회 만에 맞혔어요."
                : $"정답은 {answer}였어요.";
            lblHint.Text = summary;

            if (ShowGameResult?.Invoke(score, summary) == DialogResult.Retry)
                StartNewGame();
            else
                Close();
        }

        protected override void OnShown(EventArgs e)
        {
            StartNewGame();
            base.OnShown(e);
            if (File.Exists(numberTheme.SoundLocation))
                numberTheme.PlayLooping();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            numberTheme.Stop();
            numberTheme.Dispose();
            base.OnFormClosed(e);
        }

        private void NumberMatching_Load(object sender, EventArgs e)
        {

        }
    }
}

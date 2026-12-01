using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO; 
using System.Linq;
using System.Media;
using System.Reflection;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using 종합_미니게임.Resources;
using MediaPlayer = System.Windows.Media.MediaPlayer;

namespace 종합_미니게임
{
    public partial class Rockpaperscissors : Form
    {
        public Rockpaperscissors()
        {
            InitializeComponent();
            lblRound.Text = $"현재 라운드: {round + 1}";
        }

        
        private void Rockpaperscissors_Load(object sender, EventArgs e)
        { 

        }
//버튼
        private void Rock_Click(object sender, EventArgs e)
        {
            PlayRound(0);
        }

        private void scissors_Click(object sender, EventArgs e)
        {
            PlayRound(1);
        }

        private void paper_Click(object sender, EventArgs e)
        {
            PlayRound(2);
        }
        

        
        //컴퓨터 가위바위보 이미지
        private void timer1_Tick(object sender, EventArgs e)
        {
            int index = pictureBox1.Tag is int current ? current : 0;
            switch (index)
            {
                case 0:
                    pictureBox1.Image = Properties.Resources.rock;
                    break;
                case 1:
                    pictureBox1.Image = Properties.Resources.scissors;
                    break;
                case 2:
                    pictureBox1.Image = Properties.Resources.paper;
                    break;
            }

            pictureBox1.Tag = (index + 1) % 3;
        }

        //컴퓨터 가위바위보 or 연산
        private readonly System.Random random = new System.Random();
        private int round = 0;
        private int totalScore = 0;
        private void PlayRound(int player)
        {
            if (round >= 5)
                return;

            timer1.Stop();

            
            int computer = random.Next(3);

            switch (computer)
            {
                case 0:
                    pictureBox1.Image = Properties.Resources.rock;
                    break;
                case 1:
                    pictureBox1.Image = Properties.Resources.scissors;
                    break;
                case 2:
                    pictureBox1.Image = Properties.Resources.paper;
                    break;
            }
            
            bool draw = player == computer;
            bool win = (player == 0 && computer == 1)  
                    || (player == 1 && computer == 2)  
                    || (player == 2 && computer == 0); 

            int points = draw ? 10 : win ? 20 : 0;
            string result = draw ? "무승부" : win ? "승리" : "패배";

            round++;
            totalScore += points;

            string[] hands = { "바위", "가위", "보" };
            string message = $"나: {hands[player]} / 컴퓨터: {hands[computer]}\n" + $"{result}";

            //5라운드동안 각각의 라드 현황 보여주기
            if (round == 5)
            {
                int bestScore = UpdateBestScore(totalScore);

                DialogResult choice;
                using (var resultForm = new ResultForm())
                {
                    resultForm.SetScore(totalScore, bestScore);
                    roundEndSound.Position = TimeSpan.Zero;
                    roundEndSound.Play();
                    choice = resultForm.ShowDialog(this);
                }

                if (choice == DialogResult.Retry)
                {
                    roundEndSound.Stop();
                    round = 0;
                    totalScore = 0;
                    lblRound.Text = "현재 라운드: 1";
                    timer1.Start();
                }
                else
                {
                    Close();
                }
                // MessageBox.Show(this, $"{message}\n\n최종 점수: {totalScore}점 / 100점","게임 종료");
                return;
            }
            

            MessageBox.Show(this, $"{message}\n", "라운드 결과");
            lblRound.Text = $"현재 라운드: {round +1}";
            timer1.Start();

        }
        //최종점수
        private int UpdateBestScore(int score)
        {
            string folder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "MiniGameHub");
            string path = Path.Combine(folder, "rps_best_score.txt");

            int bestScore = 0;
            if (File.Exists(path))
                int.TryParse(File.ReadAllText(path), out bestScore);

            if (score > bestScore)
            {
                bestScore = score;
                Directory.CreateDirectory(folder);
                File.WriteAllText(path, bestScore.ToString());
            }

            return bestScore;
        }

        //bgm
        private readonly SoundPlayer bgm = new SoundPlayer
        (Path.Combine(Application.StartupPath, "rps_bgm_loop.wav"));
        private readonly MediaPlayer roundEndSound = new MediaPlayer();

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            roundEndSound.Open(new Uri(Path.Combine(Application.StartupPath, "round_end.wav")));
            bgm.PlayLooping();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            roundEndSound.Close();
            bgm.Stop();
            bgm.Dispose();
            base.OnFormClosed(e);
        }

    }
}

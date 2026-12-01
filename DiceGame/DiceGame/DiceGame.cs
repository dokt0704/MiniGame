using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Media;

namespace DiceGame
{
    public partial class DiceGame : Form
    {
        Random random = new Random();
        int round = 0;
        int score = 0;
        public Func<int, DialogResult> ShowGameResult { get; set; }

        public DiceGame()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (round >= 5)
                return;

            int user = random.Next(1, 7);
            int computer = random.Next(1, 7);
            if (user == 1)
                pictureBox1.Image = Properties.Resources.dice1;
            else if (user == 2)
                pictureBox1.Image = Properties.Resources.dice2;
            else if (user == 3)
                pictureBox1.Image = Properties.Resources.dice3;
            else if (user == 4)
                pictureBox1.Image = Properties.Resources.dice4;
            else if (user == 5)
                pictureBox1.Image = Properties.Resources.dice5;
            else
                pictureBox1.Image = Properties.Resources.dice6;
            if (computer == 1)
                pictureBox2.Image = Properties.Resources.dice1;
            else if (computer == 2)
                pictureBox2.Image = Properties.Resources.dice2;
            else if (computer == 3)
                pictureBox2.Image = Properties.Resources.dice3;
            else if (computer == 4)
                pictureBox2.Image = Properties.Resources.dice4;
            else if (computer == 5)
                pictureBox2.Image = Properties.Resources.dice5;
            else
                pictureBox2.Image = Properties.Resources.dice6;
            if (user > computer)
            {
                label9.Text = "승리! (+20점)";
                score += 20;
            }
            else if (user == computer)
            {
                label9.Text = "무승부! (+10점)";
                score += 10;
            }
            else
            {
                label9.Text = "패배! (+0점)";
            }

            label3.Text = "점수 : " + score + "점";

            round++;
            label2.Text = "라운드 : " + round + " / 5";

            if (round == 5)
            {
                button1.Enabled = false;
                DialogResult result = ShowGameResult?.Invoke(score)
                    ?? MessageBox.Show(this, "게임 종료! 최종 점수 : " + score + "점",
                        "주사위 대결 결과", MessageBoxButtons.RetryCancel);

                if (result == DialogResult.Retry)
                {
                    ResetGame();
                }
                else
                {
                    Close();
                }
            }
        }

        private void ResetGame()
        {
            round = 0;
            score = 0;

            label2.Text = "라운드 : 0 / 5";
            label3.Text = "점수 : 0점";
            label9.Text = "주사위를 굴려주세요!";

            pictureBox1.Image = null;
            pictureBox2.Image = null;

            button1.Enabled = true;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
        private readonly SoundPlayer diceBgm = new SoundPlayer(
        Path.Combine(Application.StartupPath, "dice_duel_bgm_loop.wav"));

        protected override void OnShown(EventArgs e)
        {
           base.OnShown(e);

           if (File.Exists(diceBgm.SoundLocation))
           diceBgm.PlayLooping();
         }

protected override void OnFormClosed(FormClosedEventArgs e)
{
    diceBgm.Stop();
    diceBgm.Dispose();

    base.OnFormClosed(e);
        }
    }
}

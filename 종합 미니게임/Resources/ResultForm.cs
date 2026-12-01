using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 종합_미니게임.Resources
{
    public partial class ResultForm : Form
    {
        public ResultForm()
        {
            InitializeComponent();
           
        }

        private void Retry_Click(object sender, EventArgs e)
        {

        }

        private void main_Click(object sender, EventArgs e)
        {

        }

        public void SetGameName(string gameName)
        {
            label2.Text = gameName;
        }

        public void SetScore(int score , int bestScore)
        {
            lblScore.Text = $"이번 점수: {score}점";
            lblBestScore.Text = $"최고 점수: {bestScore}점";
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}

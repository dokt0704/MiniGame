using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 종합_미니게임
{
    public partial class main : Form
    {
        private readonly SoundPlayer menuTheme = new SoundPlayer(
            Path.Combine(Application.StartupPath, "main_menu_bgm_loop.wav"));
        private bool menuThemeClosed;

        public main()
        {
            InitializeComponent();
            gamestart.Click += GameStart_Click;
            end.Click += (sender, e) => Close();
        }

        private void GameStart_Click(object sender, EventArgs e)
        {
            using (var gameSelection = new gamelist())
            {
                gameSelection.ShowDialog(this);
            }
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            PlayMenuTheme();
        }

        internal void PlayMenuTheme()
        {
            if (!menuThemeClosed && File.Exists(menuTheme.SoundLocation))
                menuTheme.PlayLooping();
        }

        internal void StopMenuTheme()
        {
            if (!menuThemeClosed)
                menuTheme.Stop();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            StopMenuTheme();
            menuThemeClosed = true;
            menuTheme.Dispose();
            base.OnFormClosed(e);
        }
    }
}

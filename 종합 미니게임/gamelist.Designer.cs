using System.Drawing;
using System.Windows.Forms;

namespace 종합_미니게임
{
    partial class gamelist
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.selectionLayout = new System.Windows.Forms.TableLayoutPanel();
            this.pageTitle = new System.Windows.Forms.Label();
            this.gamesListBox = new System.Windows.Forms.ListBox();
            this.detailsLayout = new System.Windows.Forms.TableLayoutPanel();
            this.lblGameName = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.lblBestScore = new System.Windows.Forms.Label();
            this.runGameButton = new System.Windows.Forms.Button();
            this.selectionLayout.SuspendLayout();
            this.detailsLayout.SuspendLayout();
            this.SuspendLayout();
            // 
            // selectionLayout
            // 
            this.selectionLayout.ColumnCount = 2;
            this.selectionLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.selectionLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.selectionLayout.Controls.Add(this.pageTitle, 0, 0);
            this.selectionLayout.Controls.Add(this.gamesListBox, 0, 1);
            this.selectionLayout.Controls.Add(this.detailsLayout, 1, 1);
            this.selectionLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.selectionLayout.Location = new System.Drawing.Point(0, 0);
            this.selectionLayout.Name = "selectionLayout";
            this.selectionLayout.Padding = new System.Windows.Forms.Padding(22, 14, 22, 22);
            this.selectionLayout.RowCount = 2;
            this.selectionLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 78F));
            this.selectionLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.selectionLayout.Size = new System.Drawing.Size(572, 497);
            this.selectionLayout.TabIndex = 0;
            this.selectionLayout.Paint += new System.Windows.Forms.PaintEventHandler(this.selectionLayout_Paint);
            // 
            // pageTitle
            // 
            this.pageTitle.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.pageTitle.AutoSize = true;
            this.selectionLayout.SetColumnSpan(this.pageTitle, 2);
            this.pageTitle.Font = new System.Drawing.Font("맑은 고딕", 24F, System.Drawing.FontStyle.Bold);
            this.pageTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(37)))), ((int)(((byte)(68)))));
            this.pageTitle.Location = new System.Drawing.Point(206, 24);
            this.pageTitle.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.pageTitle.Name = "pageTitle";
            this.pageTitle.Size = new System.Drawing.Size(159, 45);
            this.pageTitle.TabIndex = 0;
            this.pageTitle.Text = "게임 선택";
            // 
            // gamesListBox
            // 
            this.gamesListBox.AccessibleName = "게임 목록";
            this.gamesListBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(253)))));
            this.gamesListBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.gamesListBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gamesListBox.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.gamesListBox.Font = new System.Drawing.Font("맑은 고딕", 13F, System.Drawing.FontStyle.Bold);
            this.gamesListBox.IntegralHeight = false;
            this.gamesListBox.ItemHeight = 48;
            this.gamesListBox.Items.AddRange(new object[] {
            "숫자 맞히기",
            "가위바위보",
            "주사위 굴리기",
            "준비중"});
            this.gamesListBox.Location = new System.Drawing.Point(22, 92);
            this.gamesListBox.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this.gamesListBox.Name = "gamesListBox";
            this.gamesListBox.Size = new System.Drawing.Size(197, 383);
            this.gamesListBox.TabIndex = 0;
            this.gamesListBox.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.GamesListBox_DrawItem);
            this.gamesListBox.SelectedIndexChanged += new System.EventHandler(this.GamesListBox_SelectedIndexChanged);
            // 
            // detailsLayout
            // 
            this.detailsLayout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(253)))));
            this.detailsLayout.ColumnCount = 1;
            this.detailsLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.detailsLayout.Controls.Add(this.lblGameName, 0, 0);
            this.detailsLayout.Controls.Add(this.lblDescription, 0, 1);
            this.detailsLayout.Controls.Add(this.lblBestScore, 0, 2);
            this.detailsLayout.Controls.Add(this.runGameButton, 0, 3);
            this.detailsLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.detailsLayout.Location = new System.Drawing.Point(233, 92);
            this.detailsLayout.Margin = new System.Windows.Forms.Padding(0);
            this.detailsLayout.Name = "detailsLayout";
            this.detailsLayout.Padding = new System.Windows.Forms.Padding(20);
            this.detailsLayout.RowCount = 4;
            this.detailsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.detailsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.detailsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.detailsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.detailsLayout.Size = new System.Drawing.Size(317, 383);
            this.detailsLayout.TabIndex = 1;
            // 
            // lblGameName
            // 
            this.lblGameName.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblGameName.AutoSize = true;
            this.lblGameName.Font = new System.Drawing.Font("맑은 고딕", 19F, System.Drawing.FontStyle.Bold);
            this.lblGameName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(37)))), ((int)(((byte)(68)))));
            this.lblGameName.Location = new System.Drawing.Point(20, 20);
            this.lblGameName.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.lblGameName.Name = "lblGameName";
            this.lblGameName.Size = new System.Drawing.Size(145, 36);
            this.lblGameName.TabIndex = 0;
            this.lblGameName.Text = "가위바위보";
            // 
            // lblDescription
            // 
            this.lblDescription.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDescription.Font = new System.Drawing.Font("맑은 고딕", 11F);
            this.lblDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(71)))), ((int)(((byte)(100)))));
            this.lblDescription.Location = new System.Drawing.Point(20, 66);
            this.lblDescription.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(277, 201);
            this.lblDescription.TabIndex = 1;
            this.lblDescription.Text = "가위·바위·보 버튼을 눌러 5라운드를 진행하세요.\r\n승리 20점 · 무승부 10점 · 패배 0점";
            // 
            // lblBestScore
            // 
            this.lblBestScore.AutoSize = true;
            this.lblBestScore.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.lblBestScore.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(37)))), ((int)(((byte)(68)))));
            this.lblBestScore.Location = new System.Drawing.Point(20, 279);
            this.lblBestScore.Margin = new System.Windows.Forms.Padding(0, 6, 0, 12);
            this.lblBestScore.Name = "lblBestScore";
            this.lblBestScore.Size = new System.Drawing.Size(103, 20);
            this.lblBestScore.TabIndex = 2;
            this.lblBestScore.Text = "최고 점수 0점";
            // 
            // runGameButton
            // 
            this.runGameButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(98)))), ((int)(((byte)(227)))));
            this.runGameButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.runGameButton.FlatAppearance.BorderSize = 0;
            this.runGameButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(87)))), ((int)(((byte)(210)))));
            this.runGameButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.runGameButton.Font = new System.Drawing.Font("맑은 고딕", 13F, System.Drawing.FontStyle.Bold);
            this.runGameButton.ForeColor = System.Drawing.Color.White;
            this.runGameButton.Location = new System.Drawing.Point(20, 311);
            this.runGameButton.Margin = new System.Windows.Forms.Padding(0);
            this.runGameButton.Name = "runGameButton";
            this.runGameButton.Size = new System.Drawing.Size(277, 52);
            this.runGameButton.TabIndex = 0;
            this.runGameButton.Text = "게임 실행";
            this.runGameButton.UseVisualStyleBackColor = false;
            this.runGameButton.Click += new System.EventHandler(this.RunGameButton_Click);
            // 
            // gamelist
            // 
            this.AcceptButton = this.runGameButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(572, 497);
            this.Controls.Add(this.selectionLayout);
            this.MinimumSize = new System.Drawing.Size(550, 450);
            this.Name = "gamelist";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "게임 선택";
            this.selectionLayout.ResumeLayout(false);
            this.selectionLayout.PerformLayout();
            this.detailsLayout.ResumeLayout(false);
            this.detailsLayout.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private TableLayoutPanel selectionLayout;
        private TableLayoutPanel detailsLayout;
        private Label pageTitle;
        private ListBox gamesListBox;
        private Label lblGameName;
        private Label lblDescription;
        private Label lblBestScore;
        private Button runGameButton;
    }
}

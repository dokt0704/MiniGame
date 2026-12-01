namespace 종합_미니게임
{
    partial class NumberMatching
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
            this.gameLayout = new System.Windows.Forms.TableLayoutPanel();
            this.pageTitle = new System.Windows.Forms.Label();
            this.lblInstructions = new System.Windows.Forms.Label();
            this.lblAttempts = new System.Windows.Forms.Label();
            this.numGuess = new System.Windows.Forms.NumericUpDown();
            this.lblHint = new System.Windows.Forms.Label();
            this.lblInputHelp = new System.Windows.Forms.Label();
            this.btnSubmit = new System.Windows.Forms.Button();
            this.gameLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numGuess)).BeginInit();
            this.SuspendLayout();
            // 
            // gameLayout
            // 
            this.gameLayout.ColumnCount = 1;
            this.gameLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.gameLayout.Controls.Add(this.pageTitle, 0, 0);
            this.gameLayout.Controls.Add(this.lblInstructions, 0, 1);
            this.gameLayout.Controls.Add(this.lblAttempts, 0, 2);
            this.gameLayout.Controls.Add(this.numGuess, 0, 3);
            this.gameLayout.Controls.Add(this.lblHint, 0, 4);
            this.gameLayout.Controls.Add(this.lblInputHelp, 0, 5);
            this.gameLayout.Controls.Add(this.btnSubmit, 0, 6);
            this.gameLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gameLayout.Location = new System.Drawing.Point(0, 0);
            this.gameLayout.Margin = new System.Windows.Forms.Padding(0);
            this.gameLayout.Name = "gameLayout";
            this.gameLayout.Padding = new System.Windows.Forms.Padding(24);
            this.gameLayout.RowCount = 7;
            this.gameLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 56F));
            this.gameLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.gameLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.gameLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 92F));
            this.gameLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.gameLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.gameLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 56F));
            this.gameLayout.Size = new System.Drawing.Size(572, 540);
            this.gameLayout.TabIndex = 0;
            // 
            // pageTitle
            // 
            this.pageTitle.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.pageTitle.AutoSize = true;
            this.pageTitle.Font = new System.Drawing.Font("맑은 고딕", 24F, System.Drawing.FontStyle.Bold);
            this.pageTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(37)))), ((int)(((byte)(68)))));
            this.pageTitle.Location = new System.Drawing.Point(190, 29);
            this.pageTitle.Margin = new System.Windows.Forms.Padding(0);
            this.pageTitle.Name = "pageTitle";
            this.pageTitle.Size = new System.Drawing.Size(191, 45);
            this.pageTitle.TabIndex = 2;
            this.pageTitle.Text = "숫자 맞히기";
            // 
            // lblInstructions
            // 
            this.lblInstructions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblInstructions.Font = new System.Drawing.Font("맑은 고딕", 11F);
            this.lblInstructions.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(71)))), ((int)(((byte)(100)))));
            this.lblInstructions.Location = new System.Drawing.Point(24, 80);
            this.lblInstructions.Margin = new System.Windows.Forms.Padding(0);
            this.lblInstructions.Name = "lblInstructions";
            this.lblInstructions.Size = new System.Drawing.Size(524, 48);
            this.lblInstructions.TabIndex = 3;
            this.lblInstructions.Text = "1부터 100 사이의 숫자를 맞혀 보세요.";
            this.lblInstructions.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblAttempts
            // 
            this.lblAttempts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAttempts.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.lblAttempts.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(37)))), ((int)(((byte)(68)))));
            this.lblAttempts.Location = new System.Drawing.Point(24, 128);
            this.lblAttempts.Margin = new System.Windows.Forms.Padding(0);
            this.lblAttempts.Name = "lblAttempts";
            this.lblAttempts.Size = new System.Drawing.Size(524, 44);
            this.lblAttempts.TabIndex = 4;
            this.lblAttempts.Text = "남은 기회: 10회";
            this.lblAttempts.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // numGuess
            // 
            this.numGuess.AccessibleName = "예상 숫자, 1부터 100까지";
            this.numGuess.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.numGuess.BackColor = System.Drawing.Color.White;
            this.numGuess.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.numGuess.Font = new System.Drawing.Font("맑은 고딕", 28F, System.Drawing.FontStyle.Bold);
            this.numGuess.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(37)))), ((int)(((byte)(68)))));
            this.numGuess.Location = new System.Drawing.Point(172, 189);
            this.numGuess.Margin = new System.Windows.Forms.Padding(0, 8, 0, 8);
            this.numGuess.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numGuess.Name = "numGuess";
            this.numGuess.Size = new System.Drawing.Size(228, 57);
            this.numGuess.TabIndex = 0;
            this.numGuess.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numGuess.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // lblHint
            // 
            this.lblHint.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(253)))));
            this.lblHint.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblHint.Font = new System.Drawing.Font("맑은 고딕", 14F, System.Drawing.FontStyle.Bold);
            this.lblHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(98)))), ((int)(((byte)(227)))));
            this.lblHint.Location = new System.Drawing.Point(24, 272);
            this.lblHint.Margin = new System.Windows.Forms.Padding(0, 8, 0, 8);
            this.lblHint.Name = "lblHint";
            this.lblHint.Padding = new System.Windows.Forms.Padding(12);
            this.lblHint.Size = new System.Drawing.Size(524, 128);
            this.lblHint.TabIndex = 5;
            this.lblHint.Text = "숫자를 입력하고 정답에 도전하세요!";
            this.lblHint.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblInputHelp
            // 
            this.lblInputHelp.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblInputHelp.Font = new System.Drawing.Font("맑은 고딕", 10F);
            this.lblInputHelp.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(105)))), ((int)(((byte)(130)))));
            this.lblInputHelp.Location = new System.Drawing.Point(24, 408);
            this.lblInputHelp.Margin = new System.Windows.Forms.Padding(0);
            this.lblInputHelp.Name = "lblInputHelp";
            this.lblInputHelp.Size = new System.Drawing.Size(524, 52);
            this.lblInputHelp.TabIndex = 6;
            this.lblInputHelp.Text = "확인 버튼 또는 Enter 키로 숫자를 제출할 수 있어요.";
            this.lblInputHelp.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnSubmit
            // 
            this.btnSubmit.AccessibleName = "예상 숫자 확인";
            this.btnSubmit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(98)))), ((int)(((byte)(227)))));
            this.btnSubmit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSubmit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSubmit.FlatAppearance.BorderSize = 0;
            this.btnSubmit.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(87)))), ((int)(((byte)(210)))));
            this.btnSubmit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSubmit.Font = new System.Drawing.Font("맑은 고딕", 13F, System.Drawing.FontStyle.Bold);
            this.btnSubmit.ForeColor = System.Drawing.Color.White;
            this.btnSubmit.Location = new System.Drawing.Point(24, 460);
            this.btnSubmit.Margin = new System.Windows.Forms.Padding(0);
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.Size = new System.Drawing.Size(524, 56);
            this.btnSubmit.TabIndex = 1;
            this.btnSubmit.Text = "확인";
            this.btnSubmit.UseVisualStyleBackColor = false;
            this.btnSubmit.Click += new System.EventHandler(this.SubmitGuess_Click);
            // 
            // NumberMatching
            // 
            this.AcceptButton = this.btnSubmit;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(572, 540);
            this.Controls.Add(this.gameLayout);
            this.MinimumSize = new System.Drawing.Size(520, 500);
            this.Name = "NumberMatching";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "숫자 맞히기";
            this.Load += new System.EventHandler(this.NumberMatching_Load);
            this.gameLayout.ResumeLayout(false);
            this.gameLayout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numGuess)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel gameLayout;
        private System.Windows.Forms.Label pageTitle;
        private System.Windows.Forms.Label lblInstructions;
        private System.Windows.Forms.Label lblAttempts;
        private System.Windows.Forms.NumericUpDown numGuess;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.Label lblInputHelp;
        private System.Windows.Forms.Button btnSubmit;
    }
}

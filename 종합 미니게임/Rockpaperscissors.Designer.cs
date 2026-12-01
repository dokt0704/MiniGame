namespace 종합_미니게임
{
    partial class Rockpaperscissors
    {
        /// <summary>
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 디자이너에서 생성한 코드

        /// <summary>
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Rockpaperscissors));
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.lblRound = new System.Windows.Forms.Label();
            this.gameLayout = new System.Windows.Forms.TableLayoutPanel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.scissors = new System.Windows.Forms.Button();
            this.Rock = new System.Windows.Forms.Button();
            this.paper = new System.Windows.Forms.Button();
            this.gameLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "paper.png");
            this.imageList1.Images.SetKeyName(1, "rock.png");
            this.imageList1.Images.SetKeyName(2, "scissors.png");
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // lblRound
            // 
            this.lblRound.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblRound.AutoSize = true;
            this.gameLayout.SetColumnSpan(this.lblRound, 3);
            this.lblRound.Font = new System.Drawing.Font("굴림", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblRound.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(37)))), ((int)(((byte)(68)))));
            this.lblRound.Location = new System.Drawing.Point(236, 24);
            this.lblRound.Margin = new System.Windows.Forms.Padding(3, 8, 3, 8);
            this.lblRound.Name = "lblRound";
            this.lblRound.Size = new System.Drawing.Size(147, 21);
            this.lblRound.TabIndex = 4;
            this.lblRound.Text = "현재 라운드: 1";
            // 
            // gameLayout
            // 
            this.gameLayout.BackColor = System.Drawing.Color.White;
            this.gameLayout.ColumnCount = 3;
            this.gameLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.gameLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.gameLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33334F));
            this.gameLayout.Controls.Add(this.lblRound, 0, 0);
            this.gameLayout.Controls.Add(this.pictureBox1, 0, 1);
            this.gameLayout.Controls.Add(this.scissors, 0, 2);
            this.gameLayout.Controls.Add(this.Rock, 1, 2);
            this.gameLayout.Controls.Add(this.paper, 2, 2);
            this.gameLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gameLayout.Location = new System.Drawing.Point(0, 0);
            this.gameLayout.Name = "gameLayout";
            this.gameLayout.Padding = new System.Windows.Forms.Padding(16);
            this.gameLayout.RowCount = 3;
            this.gameLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.gameLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 68F));
            this.gameLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 32F));
            this.gameLayout.Size = new System.Drawing.Size(620, 570);
            this.gameLayout.TabIndex = 0;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.White;
            this.gameLayout.SetColumnSpan(this.pictureBox1, 3);
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox1.Image = global::종합_미니게임.Properties.Resources.rock;
            this.pictureBox1.Location = new System.Drawing.Point(22, 59);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(6, 6, 6, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(576, 322);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 3;
            this.pictureBox1.TabStop = false;
            // 
            // scissors
            // 
            this.scissors.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("scissors.BackgroundImage")));
            this.scissors.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.scissors.Dock = System.Windows.Forms.DockStyle.Fill;
            this.scissors.Location = new System.Drawing.Point(22, 399);
            this.scissors.Margin = new System.Windows.Forms.Padding(6);
            this.scissors.Name = "scissors";
            this.scissors.Size = new System.Drawing.Size(183, 149);
            this.scissors.TabIndex = 0;
            this.scissors.UseVisualStyleBackColor = true;
            this.scissors.Click += new System.EventHandler(this.scissors_Click);
            // 
            // Rock
            // 
            this.Rock.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("Rock.BackgroundImage")));
            this.Rock.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.Rock.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Rock.Location = new System.Drawing.Point(217, 399);
            this.Rock.Margin = new System.Windows.Forms.Padding(6);
            this.Rock.Name = "Rock";
            this.Rock.Size = new System.Drawing.Size(183, 149);
            this.Rock.TabIndex = 1;
            this.Rock.UseVisualStyleBackColor = true;
            this.Rock.Click += new System.EventHandler(this.Rock_Click);
            // 
            // paper
            // 
            this.paper.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("paper.BackgroundImage")));
            this.paper.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.paper.Dock = System.Windows.Forms.DockStyle.Fill;
            this.paper.Location = new System.Drawing.Point(412, 399);
            this.paper.Margin = new System.Windows.Forms.Padding(6);
            this.paper.Name = "paper";
            this.paper.Size = new System.Drawing.Size(186, 149);
            this.paper.TabIndex = 2;
            this.paper.UseVisualStyleBackColor = true;
            this.paper.Click += new System.EventHandler(this.paper_Click);
            // 
            // Rockpaperscissors
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(620, 570);
            this.Controls.Add(this.gameLayout);
            this.MinimumSize = new System.Drawing.Size(360, 300);
            this.Name = "Rockpaperscissors";
            this.Text = "가위바위보";
            this.Load += new System.EventHandler(this.Rockpaperscissors_Load);
            this.gameLayout.ResumeLayout(false);
            this.gameLayout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button scissors;
        private System.Windows.Forms.Button Rock;
        private System.Windows.Forms.Button paper;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Label lblRound;
        private System.Windows.Forms.TableLayoutPanel gameLayout;
    }
}


namespace 종합_미니게임
{
    partial class main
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
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.end = new System.Windows.Forms.Button();
            this.gamestart = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 3;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20.5F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 59F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20.5F));
            this.tableLayoutPanel1.Controls.Add(this.label1, 0, 1);
            this.tableLayoutPanel1.SetColumnSpan(this.label1, 3);
            this.tableLayoutPanel1.Controls.Add(this.gamestart, 1, 3);
            this.tableLayoutPanel1.Controls.Add(this.end, 1, 5);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.Padding = new System.Windows.Forms.Padding(12);
            this.tableLayoutPanel1.RowCount = 7;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 35F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 64F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 12F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 64F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 65F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(434, 461);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // end
            // 
            this.end.BackColor = System.Drawing.Color.FromArgb(235, 238, 244);
            this.end.Dock = System.Windows.Forms.DockStyle.Fill;
            this.end.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(202, 210, 224);
            this.end.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(224, 230, 241);
            this.end.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.end.Font = new System.Drawing.Font("맑은 고딕", 15F, System.Drawing.FontStyle.Bold);
            this.end.ForeColor = System.Drawing.Color.FromArgb(23, 37, 68);
            this.end.Margin = new System.Windows.Forms.Padding(0);
            this.end.Name = "end";
            this.end.TabIndex = 2;
            this.end.Text = "종료";
            this.end.UseVisualStyleBackColor = false;
            // 
            // gamestart
            // 
            this.gamestart.BackColor = System.Drawing.Color.FromArgb(54, 98, 227);
            this.gamestart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gamestart.FlatAppearance.BorderSize = 0;
            this.gamestart.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(47, 87, 210);
            this.gamestart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.gamestart.Font = new System.Drawing.Font("맑은 고딕", 15F, System.Drawing.FontStyle.Bold);
            this.gamestart.ForeColor = System.Drawing.Color.White;
            this.gamestart.Margin = new System.Windows.Forms.Padding(0);
            this.gamestart.Name = "gamestart";
            this.gamestart.TabIndex = 1;
            this.gamestart.Text = "게임 시작";
            this.gamestart.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("맑은 고딕", 22F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(23, 37, 68);
            this.label1.Margin = new System.Windows.Forms.Padding(0);
            this.label1.Name = "label1";
            this.label1.TabIndex = 0;
            this.label1.Text = "미니게임 천국";
            // 
            // main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(434, 461);
            this.Controls.Add(this.tableLayoutPanel1);
            this.MinimumSize = new System.Drawing.Size(360, 340);
            this.Name = "main";
            this.Text = "종합게임";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Button end;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button gamestart;
    }
}

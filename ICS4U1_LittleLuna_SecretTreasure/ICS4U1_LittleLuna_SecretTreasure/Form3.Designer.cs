namespace ICS4U1_LittleLuna_SecretTreasure
{
    partial class Controls_Screen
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Controls_Screen));
            this.ReturnToMenu_Button = new System.Windows.Forms.Button();
            this.ChibiTutorial1 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.Controls_Instructions = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.ChibiTutorial1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Controls_Instructions)).BeginInit();
            this.SuspendLayout();
            // 
            // ReturnToMenu_Button
            // 
            this.ReturnToMenu_Button.BackColor = System.Drawing.Color.RoyalBlue;
            this.ReturnToMenu_Button.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ReturnToMenu_Button.ForeColor = System.Drawing.Color.Goldenrod;
            this.ReturnToMenu_Button.Location = new System.Drawing.Point(12, 493);
            this.ReturnToMenu_Button.Name = "ReturnToMenu_Button";
            this.ReturnToMenu_Button.Size = new System.Drawing.Size(171, 62);
            this.ReturnToMenu_Button.TabIndex = 4;
            this.ReturnToMenu_Button.Text = "Return To The Main Menu";
            this.ReturnToMenu_Button.UseVisualStyleBackColor = false;
            this.ReturnToMenu_Button.Click += new System.EventHandler(this.ReturnToMenu_Button_Click);
            // 
            // ChibiTutorial1
            // 
            this.ChibiTutorial1.BackColor = System.Drawing.Color.Transparent;
            this.ChibiTutorial1.BackgroundImage = global::ICS4U1_LittleLuna_SecretTreasure.Properties.Resources.LittleLuna_ChibiTutorial_GameArt;
            this.ChibiTutorial1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ChibiTutorial1.Location = new System.Drawing.Point(90, 102);
            this.ChibiTutorial1.Name = "ChibiTutorial1";
            this.ChibiTutorial1.Size = new System.Drawing.Size(219, 367);
            this.ChibiTutorial1.TabIndex = 5;
            this.ChibiTutorial1.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.pictureBox1.Location = new System.Drawing.Point(338, 45);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(554, 394);
            this.pictureBox1.TabIndex = 6;
            this.pictureBox1.TabStop = false;
            // 
            // Controls_Instructions
            // 
            this.Controls_Instructions.BackgroundImage = global::ICS4U1_LittleLuna_SecretTreasure.Properties.Resources.Controls_Instructions;
            this.Controls_Instructions.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.Controls_Instructions.Location = new System.Drawing.Point(363, 70);
            this.Controls_Instructions.Name = "Controls_Instructions";
            this.Controls_Instructions.Size = new System.Drawing.Size(506, 348);
            this.Controls_Instructions.TabIndex = 9;
            this.Controls_Instructions.TabStop = false;
            // 
            // Controls_Screen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::ICS4U1_LittleLuna_SecretTreasure.Properties.Resources.wallpaperflare_com_wallpaper;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(936, 567);
            this.Controls.Add(this.Controls_Instructions);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.ChibiTutorial1);
            this.Controls.Add(this.ReturnToMenu_Button);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Controls_Screen";
            this.Text = "Controls Screen";
            this.Load += new System.EventHandler(this.Controls_Screen_Load);
            ((System.ComponentModel.ISupportInitialize)(this.ChibiTutorial1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Controls_Instructions)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button ReturnToMenu_Button;
        private System.Windows.Forms.PictureBox ChibiTutorial1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox Controls_Instructions;
    }
}
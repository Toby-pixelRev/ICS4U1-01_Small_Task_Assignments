namespace ICS4U1_LittleLuna_SecretTreasure
{
    partial class HowToPlay_Screen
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HowToPlay_Screen));
            this.ReturnToMenu_Button = new System.Windows.Forms.Button();
            this.ChibiTutorial1 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.HowTo_Play_Instructions = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.ChibiTutorial1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.HowTo_Play_Instructions)).BeginInit();
            this.SuspendLayout();
            // 
            // ReturnToMenu_Button
            // 
            this.ReturnToMenu_Button.BackColor = System.Drawing.Color.RoyalBlue;
            this.ReturnToMenu_Button.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Bold);
            this.ReturnToMenu_Button.ForeColor = System.Drawing.Color.Goldenrod;
            this.ReturnToMenu_Button.Location = new System.Drawing.Point(12, 483);
            this.ReturnToMenu_Button.Name = "ReturnToMenu_Button";
            this.ReturnToMenu_Button.Size = new System.Drawing.Size(175, 68);
            this.ReturnToMenu_Button.TabIndex = 3;
            this.ReturnToMenu_Button.Text = "Return To The Main Menu";
            this.ReturnToMenu_Button.UseVisualStyleBackColor = false;
            this.ReturnToMenu_Button.Click += new System.EventHandler(this.ReturnToMenu_Button_Click);
            // 
            // ChibiTutorial1
            // 
            this.ChibiTutorial1.BackColor = System.Drawing.Color.Transparent;
            this.ChibiTutorial1.BackgroundImage = global::ICS4U1_LittleLuna_SecretTreasure.Properties.Resources.LittleLuna_ChibiTutorial_GameArt2;
            this.ChibiTutorial1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ChibiTutorial1.Location = new System.Drawing.Point(577, 103);
            this.ChibiTutorial1.Name = "ChibiTutorial1";
            this.ChibiTutorial1.Size = new System.Drawing.Size(206, 367);
            this.ChibiTutorial1.TabIndex = 6;
            this.ChibiTutorial1.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.pictureBox1.Location = new System.Drawing.Point(29, 38);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(524, 395);
            this.pictureBox1.TabIndex = 7;
            this.pictureBox1.TabStop = false;
            // 
            // HowTo_Play_Instructions
            // 
            this.HowTo_Play_Instructions.BackgroundImage = global::ICS4U1_LittleLuna_SecretTreasure.Properties.Resources.HowTo_Play_Instructions;
            this.HowTo_Play_Instructions.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.HowTo_Play_Instructions.Location = new System.Drawing.Point(46, 54);
            this.HowTo_Play_Instructions.Name = "HowTo_Play_Instructions";
            this.HowTo_Play_Instructions.Size = new System.Drawing.Size(488, 364);
            this.HowTo_Play_Instructions.TabIndex = 8;
            this.HowTo_Play_Instructions.TabStop = false;
            // 
            // HowToPlay_Screen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::ICS4U1_LittleLuna_SecretTreasure.Properties.Resources.wallpaperflare_com_wallpaper__1_;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(855, 563);
            this.Controls.Add(this.HowTo_Play_Instructions);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.ChibiTutorial1);
            this.Controls.Add(this.ReturnToMenu_Button);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "HowToPlay_Screen";
            this.Text = "How-To Play Screen";
            this.Load += new System.EventHandler(this.HowToPlay_Screen_Load);
            ((System.ComponentModel.ISupportInitialize)(this.ChibiTutorial1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.HowTo_Play_Instructions)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button ReturnToMenu_Button;
        private System.Windows.Forms.PictureBox ChibiTutorial1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox HowTo_Play_Instructions;
    }
}
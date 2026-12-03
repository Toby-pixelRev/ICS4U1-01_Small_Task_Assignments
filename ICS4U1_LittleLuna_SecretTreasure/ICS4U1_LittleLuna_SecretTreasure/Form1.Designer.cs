namespace ICS4U1_LittleLuna_SecretTreasure
{
    partial class TitleScreen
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TitleScreen));
            this.Start_TheGame_Button = new System.Windows.Forms.Button();
            this.HowToPlay_Button = new System.Windows.Forms.Button();
            this.Controls_Button = new System.Windows.Forms.Button();
            this.LittleLuna_Detailed_Portrait = new System.Windows.Forms.PictureBox();
            this.LittleLuna_Secret_TreasureLogo = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.LittleLuna_Detailed_Portrait)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.LittleLuna_Secret_TreasureLogo)).BeginInit();
            this.SuspendLayout();
            // 
            // Start_TheGame_Button
            // 
            this.Start_TheGame_Button.BackColor = System.Drawing.Color.MediumPurple;
            this.Start_TheGame_Button.Font = new System.Drawing.Font("Modern No. 20", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Start_TheGame_Button.ForeColor = System.Drawing.Color.Goldenrod;
            this.Start_TheGame_Button.Location = new System.Drawing.Point(599, 404);
            this.Start_TheGame_Button.Name = "Start_TheGame_Button";
            this.Start_TheGame_Button.Size = new System.Drawing.Size(241, 68);
            this.Start_TheGame_Button.TabIndex = 0;
            this.Start_TheGame_Button.Text = "Start The Adventure!!!";
            this.Start_TheGame_Button.UseVisualStyleBackColor = false;
            this.Start_TheGame_Button.Click += new System.EventHandler(this.Start_TheGame_Button_Click);
            // 
            // HowToPlay_Button
            // 
            this.HowToPlay_Button.BackColor = System.Drawing.Color.RoyalBlue;
            this.HowToPlay_Button.Font = new System.Drawing.Font("Modern No. 20", 15.75F, System.Drawing.FontStyle.Bold);
            this.HowToPlay_Button.ForeColor = System.Drawing.Color.Goldenrod;
            this.HowToPlay_Button.Location = new System.Drawing.Point(599, 502);
            this.HowToPlay_Button.Name = "HowToPlay_Button";
            this.HowToPlay_Button.Size = new System.Drawing.Size(241, 68);
            this.HowToPlay_Button.TabIndex = 1;
            this.HowToPlay_Button.Text = "How-To Play";
            this.HowToPlay_Button.UseVisualStyleBackColor = false;
            this.HowToPlay_Button.Click += new System.EventHandler(this.HowToPlay_Button_Click);
            // 
            // Controls_Button
            // 
            this.Controls_Button.BackColor = System.Drawing.Color.SlateBlue;
            this.Controls_Button.Font = new System.Drawing.Font("Modern No. 20", 15.75F, System.Drawing.FontStyle.Bold);
            this.Controls_Button.ForeColor = System.Drawing.Color.Goldenrod;
            this.Controls_Button.Location = new System.Drawing.Point(599, 589);
            this.Controls_Button.Name = "Controls_Button";
            this.Controls_Button.Size = new System.Drawing.Size(241, 68);
            this.Controls_Button.TabIndex = 2;
            this.Controls_Button.Text = "Controls";
            this.Controls_Button.UseVisualStyleBackColor = false;
            this.Controls_Button.Click += new System.EventHandler(this.Controls_Button_Click);
            // 
            // LittleLuna_Detailed_Portrait
            // 
            this.LittleLuna_Detailed_Portrait.BackColor = System.Drawing.Color.Transparent;
            this.LittleLuna_Detailed_Portrait.BackgroundImage = global::ICS4U1_LittleLuna_SecretTreasure.Properties.Resources.LittleLuna_TitleScreen_Artwork;
            this.LittleLuna_Detailed_Portrait.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.LittleLuna_Detailed_Portrait.Location = new System.Drawing.Point(12, 12);
            this.LittleLuna_Detailed_Portrait.Name = "LittleLuna_Detailed_Portrait";
            this.LittleLuna_Detailed_Portrait.Size = new System.Drawing.Size(457, 645);
            this.LittleLuna_Detailed_Portrait.TabIndex = 4;
            this.LittleLuna_Detailed_Portrait.TabStop = false;
            // 
            // LittleLuna_Secret_TreasureLogo
            // 
            this.LittleLuna_Secret_TreasureLogo.BackColor = System.Drawing.Color.Transparent;
            this.LittleLuna_Secret_TreasureLogo.BackgroundImage = global::ICS4U1_LittleLuna_SecretTreasure.Properties.Resources.LittleLuna_Secret_TreasureLogo;
            this.LittleLuna_Secret_TreasureLogo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.LittleLuna_Secret_TreasureLogo.Location = new System.Drawing.Point(494, 12);
            this.LittleLuna_Secret_TreasureLogo.Name = "LittleLuna_Secret_TreasureLogo";
            this.LittleLuna_Secret_TreasureLogo.Size = new System.Drawing.Size(580, 372);
            this.LittleLuna_Secret_TreasureLogo.TabIndex = 3;
            this.LittleLuna_Secret_TreasureLogo.TabStop = false;
            // 
            // TitleScreen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.BackgroundImage = global::ICS4U1_LittleLuna_SecretTreasure.Properties.Resources._2152970;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(943, 669);
            this.Controls.Add(this.LittleLuna_Detailed_Portrait);
            this.Controls.Add(this.LittleLuna_Secret_TreasureLogo);
            this.Controls.Add(this.Controls_Button);
            this.Controls.Add(this.HowToPlay_Button);
            this.Controls.Add(this.Start_TheGame_Button);
            this.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "TitleScreen";
            this.Text = "Title Screen";
            this.Load += new System.EventHandler(this.TitleScreen_Load);
            ((System.ComponentModel.ISupportInitialize)(this.LittleLuna_Detailed_Portrait)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.LittleLuna_Secret_TreasureLogo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button Start_TheGame_Button;
        private System.Windows.Forms.Button HowToPlay_Button;
        private System.Windows.Forms.Button Controls_Button;
        private System.Windows.Forms.PictureBox LittleLuna_Secret_TreasureLogo;
        private System.Windows.Forms.PictureBox LittleLuna_Detailed_Portrait;
    }
}


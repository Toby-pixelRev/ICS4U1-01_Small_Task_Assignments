using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Media;
using System.Windows.Forms;

namespace ICS4U1_LittleLuna_SecretTreasure
{
    public partial class Controls_Screen : Form
    {
        SoundPlayer ControlScreen_Music = new SoundPlayer(Properties.Resources.Chai_Tea);
        public Controls_Screen()
        {
            InitializeComponent();
        }

        private void ReturnToMenu_Button_Click(object sender, EventArgs e)
        {
            TitleScreen F1 = new TitleScreen();
            F1.Show();
            this.Hide();
        }

        private void Controls_Screen_Load(object sender, EventArgs e)
        {
            ControlScreen_Music.PlayLooping();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}

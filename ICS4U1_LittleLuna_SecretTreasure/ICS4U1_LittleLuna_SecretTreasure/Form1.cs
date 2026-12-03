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
    public partial class TitleScreen : Form
    {
        SoundPlayer TitleScreen_Music = new SoundPlayer(Properties.Resources.PIKASONIC__Couple_N___Shine);
        public TitleScreen()
        {
            InitializeComponent();
        }

        private void Start_TheGame_Button_Click(object sender, EventArgs e)
        {
            LittleLuna_Secret_Treasure F4 = new LittleLuna_Secret_Treasure();
            F4.Show();
            this.Hide();
        }

        private void Controls_Button_Click(object sender, EventArgs e)
        {
            Controls_Screen F3 = new Controls_Screen();
            F3.Show();
            this.Hide();
        }

        private void HowToPlay_Button_Click(object sender, EventArgs e)
        {
            HowToPlay_Screen F2 = new HowToPlay_Screen();
            F2.Show();
            this.Hide();
        }

        private void TitleScreen_Load(object sender, EventArgs e)
        {
            TitleScreen_Music.PlayLooping();
        }
    }
}

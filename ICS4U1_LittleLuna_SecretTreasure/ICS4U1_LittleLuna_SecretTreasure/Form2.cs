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
    public partial class HowToPlay_Screen : Form
    {
        SoundPlayer HowToPlay_Music= new SoundPlayer(Properties.Resources.Buttermilk);
        public HowToPlay_Screen()
        {
            InitializeComponent();
        }

        private void HowToPlay_Screen_Load(object sender, EventArgs e)
        {
            HowToPlay_Music.PlayLooping();
        }

        private void ReturnToMenu_Button_Click(object sender, EventArgs e)
        {
            TitleScreen F1 = new TitleScreen();
            F1.Show();
            this.Hide();
        }
    }
}

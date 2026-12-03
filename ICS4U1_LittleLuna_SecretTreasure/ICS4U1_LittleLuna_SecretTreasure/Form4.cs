using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using System.Windows.Forms;
using System.Media;

namespace ICS4U1_LittleLuna_SecretTreasure
{
    public partial class LittleLuna_Secret_Treasure : Form
    {
        //Sound Players For All Music and Sound Effects
        #region
        SoundPlayer CorrectPresentSound = new SoundPlayer(Properties.Resources.correct_answer);
        SoundPlayer WrongPresentSound = new SoundPlayer(Properties.Resources.wrong_answer);
        SoundPlayer LittleLuna_TresureHunt_Music = new SoundPlayer(Properties.Resources.Over_Easy);
        SoundPlayer GameOverMusic = new SoundPlayer(Properties.Resources.BigDisappointment_Anime_SoundEffect);
        SoundPlayer YouWonDaGameMusic = new SoundPlayer(Properties.Resources.AnimeMagic_Sparkle_SoundEffect);
        #endregion

        //Randomizing Treasure Locations, Number of Lives, and Score System
        #region
        string[] presents = { "magical charm necklace", "lunar basket with a bow", "cute lunar earrings", "nothing", "nothing", "nothing", "nothing", "nothing", "nothing" };
        string[] mixeduppresents = { "", "", "", "", "", "", "", "", "" };
        int fillspot = 0;
        int presentsfound = 0;
        int lives = 3;
        int score = 0;
        Random box = new Random();
        #endregion

        public LittleLuna_Secret_Treasure()
        {
            InitializeComponent();
        }

        private void LittleLuna_Secret_Treasure_Load(object sender, EventArgs e)
        {
            #region
            LittleLuna_TresureHunt_Music.PlayLooping();
            while (fillspot < presents.Length)
            {
                int num = box.Next(0, presents.Length);
                if (presents[num] != "spot already taken")
                {
                    mixeduppresents[fillspot] = presents[num];
                    presents[num] = "spot already taken";
                    fillspot++;
                }
            }
            #endregion
        }

        private void Randomize_Treasure_Locations(object sender, EventArgs e)
        {

            //shuffle locations of the secret treasures
            #region
            PictureBox OpenThePresent = (PictureBox)sender; //whatever present the user decides to click
            char[] present_name = OpenThePresent.Name.ToCharArray(); //break the name of the present into an array
            #endregion

            //get the integer from the present name
            #region
            int num_in_present = int.Parse(present_name[8].ToString()); //gets element 8 (the spot in the array)
            switch (mixeduppresents[num_in_present])
            {
                case "magical charm necklace":
                    CorrectPresentSound.Play();
                    OpenThePresent.BackgroundImage = Properties.Resources.magic_necklace;
                    Chibi_Picture1.BackgroundImage = Properties.Resources.Little_Luna_Excited;
                    Chibi_Picture2.BackgroundImage = Properties.Resources.Little_Luna_Excited;
                    Chibi_Picture3.BackgroundImage = Properties.Resources.Little_Luna_Excited;
                    Chibi_Picture4.BackgroundImage = Properties.Resources.Little_Luna_Excited;
                    MessageBox.Show("Little Luna: AWESOME!!! I found the Magical Charm Necklace necklace!!!");
                    presentsfound = presentsfound + 1;
                    score = score + 150;
                    LittleLuna_TresureHunt_Music.PlayLooping();
                    break;
                case "lunar basket with a bow":
                    CorrectPresentSound.Play();
                    OpenThePresent.BackgroundImage = Properties.Resources.fruitbasket_with_abow;
                    Chibi_Picture1.BackgroundImage = Properties.Resources.Little_Luna_Excited;
                    Chibi_Picture2.BackgroundImage = Properties.Resources.Little_Luna_Excited;
                    Chibi_Picture3.BackgroundImage = Properties.Resources.Little_Luna_Excited;
                    Chibi_Picture4.BackgroundImage = Properties.Resources.Little_Luna_Excited;
                    MessageBox.Show("Little Luna: WOAH, IS THAT THE LUNAR BOW BASKET???!!! I FINALLY FOUND IT!!!");
                    presentsfound = presentsfound + 1;
                    score = score + 150;
                    LittleLuna_TresureHunt_Music.PlayLooping();
                    break;
                case "cute lunar earrings":
                    CorrectPresentSound.Play();
                    OpenThePresent.BackgroundImage = Properties.Resources.moon_earrings;
                    Chibi_Picture1.BackgroundImage = Properties.Resources.Little_Luna_Excited;
                    Chibi_Picture2.BackgroundImage = Properties.Resources.Little_Luna_Excited;
                    Chibi_Picture3.BackgroundImage = Properties.Resources.Little_Luna_Excited;
                    Chibi_Picture4.BackgroundImage = Properties.Resources.Little_Luna_Excited;
                    MessageBox.Show("Little Luna: This is amazing!!! I found the lunar earrings, they are so cute!!!");
                    presentsfound = presentsfound + 1;
                    score = score + 150;
                    LittleLuna_TresureHunt_Music.PlayLooping();;
                    break;
                case "nothing":
                    WrongPresentSound.Play();
                    OpenThePresent.BackgroundImage = Properties.Resources.absolutely_nothing;
                    Chibi_Picture1.BackgroundImage = Properties.Resources.LittleLuna_VerySad;
                    Chibi_Picture2.BackgroundImage = Properties.Resources.LittleLuna_VerySad;
                    Chibi_Picture3.BackgroundImage = Properties.Resources.LittleLuna_VerySad;
                    Chibi_Picture4.BackgroundImage = Properties.Resources.LittleLuna_VerySad;
                    MessageBox.Show("Little Luna: Aww fudge... there's nothing here... Let's try again.");
                    lives = lives - 1;
                    score = score + 0;
                    if (lives == 2) heartlife1.Visible = false;
                    else if (lives == 1) heartlife2.Visible = false;
                    else if (lives == 0) heartlife3.Visible = false;
                    LittleLuna_TresureHunt_Music.PlayLooping();
                    break;
            }
            lblscorevalue.Text = score.ToString();
            #endregion

            //When All Secret Treasures Have Been Found By The User {WIN CONDITION}
            #region
            switch (presentsfound)
            {
                case 3:
                    YouWonDaGameMusic.Play();
                    Chibi_Picture1.BackgroundImage = Properties.Resources.Little_Luna_HappyDappy;
                    Chibi_Picture2.BackgroundImage = Properties.Resources.Little_Luna_HappyDappy;
                    Chibi_Picture3.BackgroundImage = Properties.Resources.Little_Luna_HappyDappy;
                    Chibi_Picture4.BackgroundImage = Properties.Resources.Little_Luna_HappyDappy;
                    MessageBox.Show("Little Luna: I finally found them all!!! So these are the secret treasures? They look so cool!!! [YOU WON!!!]");
                    Application.Exit();
                    break;
            }
            #endregion

            //When All Lives From The Health Window Is Gone In-Game {LOSE CONDITION}
            #region
            switch (lives)
            {
                case 0:
                    GameOverMusic.Play();
                    Chibi_Picture1.BackgroundImage = Properties.Resources.LittleLuna_VerySad;
                    Chibi_Picture2.BackgroundImage = Properties.Resources.LittleLuna_VerySad;
                    Chibi_Picture3.BackgroundImage = Properties.Resources.LittleLuna_VerySad;
                    Chibi_Picture4.BackgroundImage = Properties.Resources.LittleLuna_VerySad;
                    MessageBox.Show("Little Luna: Why can't I find them?.... *sigh* this sucks... I have to check again tomorrow I guess... [GAME OVER...]");
                    Application.Exit();
                    break;
            }
            #endregion
        }
    }
}
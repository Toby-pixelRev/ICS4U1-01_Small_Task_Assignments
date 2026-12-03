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
using System.Threading;

namespace ICS4U1_01_AnimeJumble_Game
{
    public partial class AnimeJumble_MainGame : Form
    {
        string[] animeChoices = { "inuyasha: the final act","naruto", "boruto: naruto next generations", "toradora", "my hero academia", "hunterxhunter", "a silent voice", "lucky star", "dokidoki precure", "aikatsu stars", "pretty rhythm: dear my future", "itazura na kiss", "lost song", "hugtto precure", "asobi asobase", "clannad", "violet evergarden", "attack on titan", "shugo chara", "fresh precure", "suite precure", "heartcatch precure", "smile precure", "healin' good precure"};
        string[] mixedupAnimeChoices = { "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", ""};
        int fillspot = 0;
        int score = 0;
        int currentwordspot = 0;
        Random box = new Random();

        SoundPlayer Anime_Jumble_Music = new SoundPlayer(Properties.Resources.Over_Easy);
        SoundPlayer CorrectAnswer_SoundEffect = new SoundPlayer(Properties.Resources.correct_answer);
        public AnimeJumble_MainGame()
        {
            InitializeComponent();
        }

        private void txtEnterWord_TextChanged(object sender, EventArgs e)
        {
            string answer = txtEnterWord.Text.ToLower();
            if (answer == mixedupAnimeChoices[currentwordspot])
            {
                switch (answer)
                {
                    case "toradora":
                        pb1.BackgroundImage = Properties.Resources.Toradora_Image_Cover;
                        pb2.BackgroundImage = Properties.Resources.Toradora_Image_Cover;
                        break;
                    case "inuyasha: the final act":
                        pb1.BackgroundImage = Properties.Resources.InuyashaFinalAct_Image_Cover;
                        pb2.BackgroundImage = Properties.Resources.InuyashaFinalAct_Image_Cover;
                        break;
                    case "boruto: naruto next generations":
                        pb1.BackgroundImage = Properties.Resources.BorutoNextGeneration_Image_Cover;
                        pb2.BackgroundImage = Properties.Resources.BorutoNextGeneration_Image_Cover;
                        break;
                    case "my hero academia":
                        pb1.BackgroundImage = Properties.Resources.MyHeroAcademia_Image_Cover;
                        pb2.BackgroundImage = Properties.Resources.MyHeroAcademia_Image_Cover;
                        break;
                    case "hunterxhunter":
                        pb1.BackgroundImage = Properties.Resources.HunterxHunter_Image_Cover;
                        pb2.BackgroundImage = Properties.Resources.HunterxHunter_Image_Cover;
                        break;
                    case "a silent voice":
                        pb1.BackgroundImage = Properties.Resources.ASilentVoice_Image_Cover;
                        pb2.BackgroundImage = Properties.Resources.ASilentVoice_Image_Cover;
                        break;
                    case "lucky star":
                        pb1.BackgroundImage = Properties.Resources.LuckyStar_Image_Cover;
                        pb2.BackgroundImage = Properties.Resources.LuckyStar_Image_Cover;
                        break;
                    case "dokidoki precure":
                        pb1.BackgroundImage = Properties.Resources.DokiDokiPrecure_Image_Cover;
                        pb2.BackgroundImage = Properties.Resources.DokiDokiPrecure_Image_Cover;
                        break;
                    case "aikatsu stars":
                        pb1.BackgroundImage = Properties.Resources.AikatsuStars_Image_Cover;
                        pb2.BackgroundImage = Properties.Resources.AikatsuStars_Image_Cover;
                        break;
                    case "pretty rhythm: dear my future":
                        pb1.BackgroundImage = Properties.Resources.PrettyRhythm_DearMyFuture_ImageCover;
                        pb2.BackgroundImage = Properties.Resources.PrettyRhythm_DearMyFuture_ImageCover;
                        break;
                    case "itazura na kiss":
                        pb1.BackgroundImage = Properties.Resources.ItazuraNaKiss_Image_Cover;
                        pb2.BackgroundImage = Properties.Resources.ItazuraNaKiss_Image_Cover;
                        break;
                    case "lost song":
                        pb1.BackgroundImage = Properties.Resources.LostSong_Image_Cover;
                        pb2.BackgroundImage = Properties.Resources.LostSong_Image_Cover;
                        break;
                    case "hugtto precure":
                        pb1.BackgroundImage = Properties.Resources.HugttoPrecure_Image_Cover;
                        pb2.BackgroundImage = Properties.Resources.HugttoPrecure_Image_Cover;
                        break;
                    case "asobi asobase":
                        pb1.BackgroundImage = Properties.Resources.AsobiAsobase_Image_Cover;
                        pb2.BackgroundImage = Properties.Resources.AsobiAsobase_Image_Cover;
                        break;
                    case "clannad":
                        pb1.BackgroundImage = Properties.Resources.Clannad_Image_Cover;
                        pb2.BackgroundImage = Properties.Resources.Clannad_Image_Cover;
                        break;
                    case "violet evergarden":
                        pb1.BackgroundImage = Properties.Resources.VioletEvergarden_Image_Cover;
                        pb2.BackgroundImage = Properties.Resources.VioletEvergarden_Image_Cover;
                        break;
                    case "attack on titan":
                        pb1.BackgroundImage = Properties.Resources.AttackOnTitan_Image_Cover;
                        pb2.BackgroundImage = Properties.Resources.AttackOnTitan_Image_Cover;
                        break;
                    case "shugo chara":
                        pb1.BackgroundImage = Properties.Resources.ShugoChara_Image_Cover;
                        pb2.BackgroundImage = Properties.Resources.ShugoChara_Image_Cover;
                        break;
                    case "fresh precure":
                        pb1.BackgroundImage = Properties.Resources.FreshPrecure_Image_Cover;
                        pb2.BackgroundImage = Properties.Resources.FreshPrecure_Image_Cover;
                        break;
                    case "suite precure":
                        pb1.BackgroundImage = Properties.Resources.SuitePrecure_Image_Cover;
                        pb2.BackgroundImage = Properties.Resources.SuitePrecure_Image_Cover;
                        break;
                    case "heartcatch precure":
                        pb1.BackgroundImage = Properties.Resources.HeartcatchPrecure_Image_Cover;
                        pb2.BackgroundImage = Properties.Resources.HeartcatchPrecure_Image_Cover;
                        break;
                    case "smile precure":
                        pb1.BackgroundImage = Properties.Resources.SmilePrecure_Image_Cover;
                        pb2.BackgroundImage = Properties.Resources.SmilePrecure_Image_Cover;
                        break;
                    case "healin' good precure":
                        pb1.BackgroundImage = Properties.Resources.HealinGoodPrecure_Image_Cover;
                        pb2.BackgroundImage = Properties.Resources.HealinGoodPrecure_Image_Cover;
                        break;
                }
                Thread.Sleep(500);
                CorrectAnswer_SoundEffect.Play();
                MessageBox.Show("You are correct!!! Keep up the great work!!!");
                Anime_Jumble_Music.PlayLooping();
                currentwordspot++;
                mixit(mixedupAnimeChoices[currentwordspot]);
                score = score + 120;
                lblScoreValue.Text = score.ToString();
                switch (score)
                {
                    case 2880:
                        MessageBox.Show("You did great!!! I'm surprised you knew about the anime listed here since some of them are not well known. Anyways, good job!!!");
                        Application.Exit();
                        break;
                }
            }
        }

        private void mixit(string word)
        {
            char[] letters = word.ToCharArray();
            string mixedword = "";
            fillspot = 0;
            while (fillspot < word.Length)
            {
                int num = box.Next(0, letters.Length);
                if (letters[num] != '@')
                {
                    mixedword = mixedword + letters[num];
                    letters[num] = '@';
                    fillspot++;
                }
            }
            //display mixedword
            lblrandomizedanimeword.Text = mixedword;
        }

        private void AnimeJumbleMain_Load(object sender, EventArgs e)
        {
            Anime_Jumble_Music.PlayLooping();
            //CODE TO RANDOMLY SELECT WORD CHOICES
            while (fillspot < animeChoices.Length)
            {
                int num = box.Next(0, animeChoices.Length);
                if (animeChoices[num] != "already selected")
                {
                    mixedupAnimeChoices[fillspot] = animeChoices[num];
                    animeChoices[num] = "already selected";
                    fillspot++;
                }
            }
            mixit(mixedupAnimeChoices[currentwordspot]);
        }
    }
}

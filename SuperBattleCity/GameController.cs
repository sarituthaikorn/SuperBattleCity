using SuperBattleCity.Properties;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Windows.Forms;
using System.IO;

namespace SuperBattleCity
{
    enum GameState
    {
        Running,
        GameOver
    }
    internal class GameController
    {
        public static Graphics g;
        private static GameState gameState = GameState.Running;
        public static int Level = 1; // ตัวแปรระดับด่าน
        public static int Score = 0; // ตัวแปรเก็บคะแนน
        public static int Lives = 3; // ตัวแปรเก็บชีวิตผู้เล่น เริ่มต้นที่ 3 ชีวิต
        public static string player;
        public static bool  finish=false; 
        private static bool isHighscoreSaved = false;
        public static void Start()
        {
            SoundManager.InitSound();
            LoadLevel(Level);
            SoundManager.PlayStart();
        }
        public static void LoadLevel(int level)
        {
            if (level == 1)
            {
                BattleFiled.Start();
            }
            BattleFiled.CreateMap(level);
            if (level == 1) 
            {
                BattleFiled.CreateMyTank();
            }
        }

        public static void Update()
        {

            if (gameState == GameState.Running)
            {
                BattleFiled.Update();
                DrawHUD();
            }
            else if (gameState == GameState.GameOver)
            {
                if(finish == false)
                {
                    GameOverUpdate();
                }
                else
                {
                    GameOverUpdate(4);
                }
            }
        }
        private static void GameOverUpdate()
        {
            Bitmap bmp = Properties.Resources.GameOver;
            bmp.MakeTransparent(Color.Black);
            int x = 450 / 2 - Properties.Resources.GameOver.Width / 2;
            int y = 450 / 2 - Properties.Resources.GameOver.Height / 2;
            g.DrawImage(bmp, x, y);
            Task.Delay(2000).ContinueWith(t =>
            {
                SaveHighscore(player, Score);
            });            
        }
        private static void GameOverUpdate(int num)
        {
            Bitmap bmp = Properties.Resources.Win;
            bmp.MakeTransparent(Color.Black);
            int x = 450 / 2 - Properties.Resources.Win.Width / 2;
            int y = 450 / 2 - Properties.Resources.Win.Height / 2;
            g.DrawImage(bmp, x, y);
            Task.Delay(2000).ContinueWith(t =>
            {
                SaveHighscore(player, Score);
            });
        }
        
        
        private static void SaveHighscore(string player, int score)
        {
            // สร้างข้อมูลคะแนนและชื่อผู้เล่น
            if(!isHighscoreSaved)
            {
                isHighscoreSaved = true;
                string highscoreData = $"{player}:{score}";


                // เปิดหรือสร้างแฟ้มข้อมูล Highscores.txt เพื่อบันทึกข้อมูล
                using (StreamWriter writer = new StreamWriter("Highscores.txt", true))
                {
                    writer.WriteLine(highscoreData);
                }
                FormHighScore option = new FormHighScore();
                option.ShowDialog();
                Form2 instance = Application.OpenForms.OfType<Form2>().FirstOrDefault();
                if (instance != null)
                {
                    if (instance.InvokeRequired)
                    {
                        instance.Invoke(new Action(() => instance.Close()));
                    }
                    else
                    {
                        instance.Close();
                    }
                }
            }

        }
        public static void NextLevel()

        {
            if (Level < 3) // จำกัดให้สูงสุดที่ด่าน 4
            {
                Level++;
                LoadLevel(Level); // โหลดด่านถัดไป
            }
            else
            {
                finish = true;
                ChangeToGameOver(); // จบเกมหากถึงด่านสูงสุดแล้ว
            }
        }

        public static void IncreaseScore(int points)
        {
            Score += points; // เพิ่มคะแนนเมื่อกำจัดศัตรูหรือบรรลุเป้าหมาย
        }
        private static void DrawHUD()
        {
            Form2.setlabel(Level, Score, Lives);
        }



        public static void ChangeToGameOver()
        {
            gameState = GameState.GameOver;
        }
    }
}

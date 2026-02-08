using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SuperBattleCity
{
    public partial class Form2 : Form
    {
        public static Thread t;
        private static Graphics windowG;

        private static Bitmap tempBmp;
        public Form2()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            windowG = this.CreateGraphics();

            tempBmp = new Bitmap(450, 450);
            Graphics bmpG = Graphics.FromImage(tempBmp);
            GameController.g = bmpG;




            t = new Thread(new ThreadStart(GameMainThread));
            t.Start();
        }
        public static void setlabel(int level,int score,int lives)
        {
            if (Application.OpenForms["Form2"] is Form2 form)
            {
                form.Invoke(new Action(() =>
                {
                    form.labelLevel.Text = $"Level: {level}";
                    form.labelScore.Text = $"Score: {score}";
                    form.labelLive.Text = $"Lives: {lives}";
                }));
            }
        }
        private static void GameMainThread()
        {
            GameController.Start();

            int sleepTime = 1000 / 60; 

            while (true)
            {
                GameController.g.Clear(Color.FromArgb(12,22,29));
                GameController.Update();
                windowG.DrawImage(tempBmp, 0, 0);

                Thread.Sleep(sleepTime); 
            }
        }
        private void Form2_KeyDown(object sender, KeyEventArgs e)
        {
            BattleFiled.KeyDown(e);
        }
        private void Form2_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (t != null && t.IsAlive)
            {
                t.Abort(); // Use with caution, or ideally find a safer way to stop the thread
            }
        }

        private void Form2_KeyUp(object sender, KeyEventArgs e)
        {
            BattleFiled.KeyUp(e);
        }
    }
}

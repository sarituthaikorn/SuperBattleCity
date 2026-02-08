using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SuperBattleCity
{
    public partial class FormHighScore : Form
    {
        public FormHighScore()
        {
            InitializeComponent();
        }

        private void FormHighScore_Load(object sender, EventArgs e)
        {
            ShowHighscores();
        }
        private void ShowHighscores()
        {
            string Name = "Player" + Environment.NewLine;
            string scoreN = "Score" + Environment.NewLine;
            try
            {
                // อ่านข้อมูลจากแฟ้ม Highscores.txt
                List<string> highscores = File.ReadAllLines("Highscores.txt").ToList();

                // เรียงลำดับคะแนนและชื่อผู้เล่นตามคะแนน
                highscores.Sort((a, b) =>
                {
                    int scoreA, scoreB;
                    string[] splitA = a.Split(':');
                    string[] splitB = b.Split(':');

                    // ตรวจสอบว่าสตริงที่แยกออกมามีสองส่วนหรือไม่
                    if (splitA.Length == 2 && splitB.Length == 2)
                    {
                        // แปลงสตริงที่เป็นคะแนนเป็นตัวเลขและเปรียบเทียบ
                        if (int.TryParse(splitA[1].Trim(), out scoreA) && int.TryParse(splitB[1].Trim(), out scoreB))
                        {
                            return scoreB.CompareTo(scoreA);
                        }
                    }

                    // หากไม่สามารถแปลงเป็นตัวเลขได้หรือข้อมูลไม่ครบถ้วน ให้คืนค่า 0
                    return 0;
                });

                // แสดงผลลัพธ์ใน ListBox
                foreach (string highscore in highscores.Take(5))
                {
                    // ถอดรหัสข้อมูลก่อนแสดงผล
                    string decodedHighscore = highscore;
                    string[] parts = decodedHighscore.Split(':');
                    if (parts.Length == 2)
                    {
                        Name += parts[0] + Environment.NewLine;    // ชื่อผู้เล่น
                        scoreN += parts[1] + Environment.NewLine;  // คะแนน
                    }

                }
            }
            catch (Exception ex)
            {
                // แสดงข้อความข้อผิดพลาดหากเกิดข้อผิดพลาดในการอ่านข้อมูล
                MessageBox.Show("Error reading highscores: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            labelName.Text = Name;
            labelScore.Text = scoreN;
        }


        private void FormHighScore_MouseClick(object sender, MouseEventArgs e)
        {
            Close();
        }

        private void FormHighScore_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                Close();
            }
            else if (e.KeyCode == Keys.Enter)
            {
                Close();
            }
        }
    }
}

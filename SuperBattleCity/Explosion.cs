using SuperBattleCity.Properties;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperBattleCity
{
    internal class Explosion : GameObject
    {
        public bool IsNeedDestory { get; set; }
        private int playSpeed = 1;
        private int playCount = 0;
        private int index = 0;

        private Bitmap[] bmpArray = new Bitmap[]
        {
        Resources.EXP1,
        Resources.EXP2,
        Resources.EXP3,
        Resources.EXP4,
        Resources.EXP5
      };
        public Explosion(int x, int y)
        {
            foreach (Bitmap bmp in bmpArray)
            {
                bmp.MakeTransparent(Color.Black);

            }
            this.X = x - bmpArray[0].Width / 2; 
            this.Y = y - bmpArray[0].Height / 2;
            IsNeedDestory = false;

        }
        protected override Image GetImage()
        {
            //throw new NotImplementedException();           
            if (index > 4) return bmpArray[4];
            return bmpArray[index];
        }
        public override void Update()
        {
            playCount++;
            int index = (playCount - 1) / playSpeed;
            if (index > 4)
            {
                IsNeedDestory = true;
            }

            base.Update();
        }
    }
}

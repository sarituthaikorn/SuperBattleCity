using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperBattleCity
{
    internal class BossMap : MoveThing
    {
        public int ChangeDirSpeed { get; set; }
        private int changeDirCount = 0;
        public int AttackSpeed { get; set; }
        private int attackCount = 0;
        private int Atk;
        public int HP { get; set; }
        public int Score { get; set; }
        private Random r = new Random();
        //public int EnemyHP { get; set; }
        public BossMap(int x, int y, int speed, int atk, int hp, int score, Bitmap bmpDown, Bitmap bmpUp,
           Bitmap bmpLeft, Bitmap bmpRight)
        {
            this.X = x;
            this.Y = y;
            this.Speed = speed;
            this.Atk = atk;
            this.HP = hp;
            this.Score = score;
            BitmapDown = bmpDown;
            BitmapUp = bmpUp;
            BitmapRight = bmpRight;
            BitmapLeft = bmpLeft;
            AttackSpeed = 60;
            this.Dir = Direction.Down;
            ChangeDirSpeed = 70;
        }


        public override void Update()
        {
            MoveCheck();
            Move();
            AttackCheck();
            AutoChangeDirection();
            base.Update();

        }
        private void AutoChangeDirection()
        {
            changeDirCount++;
            if (changeDirCount < ChangeDirSpeed) return;
            ChangeDirection();
            changeDirCount = 0;
        }
        private void MoveCheck()
        {

            if (Dir == Direction.Up)
            {
                if (Y - Speed < 0)
                {
                    ChangeDirection(); return;
                }
            }
            else if (Dir == Direction.Down)
            {
                if (Y + Speed + Height > 450)
                {
                    ChangeDirection(); return;
                }
            }
            else if (Dir == Direction.Left)
            {
                if (X - Speed < 0)
                {
                    ChangeDirection(); return;
                }
            }
            else if (Dir == Direction.Right)
            {
                if (X + Speed + Width > 450)
                {
                    ChangeDirection(); return;
                }
            }


            Rectangle rect = GetRectangle();

            switch (Dir)
            {
                case Direction.Up:
                    rect.Y -= Speed;
                    break;
                case Direction.Down:
                    rect.Y += Speed;
                    break;
                case Direction.Left:
                    rect.X -= Speed;
                    break;
                case Direction.Right:
                    rect.X += Speed;
                    break;
            }

            if (BattleFiled.IsCollidedWall(rect) != null)
            {
                ChangeDirection(); return;
            }


            if (BattleFiled.IsCollidedSteel(rect) != null)
            {
                ChangeDirection(); return;
            }
            if (BattleFiled.IsCollidedHQSW(rect) != null)
            {
                ChangeDirection(); return;
            }

            if (BattleFiled.IsCollidedWater(rect) != null)
            {
                ChangeDirection(); return;
            }

            if (BattleFiled.IsCollidedBoss(rect))
            {
                ChangeDirection(); return;
            }

        }
        private void ChangeDirection()
        {
            while (true)
            {
                Direction dir = (Direction)r.Next(0, 4);
                if (dir == Dir)
                {
                    continue;

                }
                {
                    Dir = dir; break;
                }
            }
            MoveCheck();

        }

        private void Move()
        {
            switch (Dir)
            {
                case Direction.Up:
                    Y -= Speed;
                    break;
                case Direction.Down:
                    Y += Speed;
                    break;
                case Direction.Left:
                    X -= Speed;
                    break;
                case Direction.Right:
                    X += Speed;
                    break;
            }
        }

        private void AttackCheck()
        {
            attackCount++;
            if (attackCount < AttackSpeed) return;

            Attack();
            attackCount = 0;
        }

        private void Attack()
        {
            int x = this.X;
            int y = this.Y;
            int centerX = this.X + Width / 2;
            int centerY = this.Y + Height / 2;
            switch (Dir)
            {
                case Direction.Up:
                    x = x + Width / 2;
                    break;
                case Direction.Down:
                    x = x + Width / 2;
                    y = y + Height;
                    break;
                case Direction.Left:
                    y = y + Height / 2;
                    break;
                case Direction.Right:
                    x += Width;
                    y = y + Height / 2;
                    break;

            }
            BattleFiled.CreateBullet(x, y, Tag.EnemyTank, Dir, Atk);
            BattleFiled.CreateBullet(centerX, this.Y, Tag.EnemyTank, Direction.Up, Atk);       // Up
            BattleFiled.CreateBullet(centerX, this.Y + Height, Tag.EnemyTank, Direction.Down, Atk); // Down
            BattleFiled.CreateBullet(this.X, centerY, Tag.EnemyTank, Direction.Left, Atk);      // Left
            BattleFiled.CreateBullet(this.X + Width, centerY, Tag.EnemyTank, Direction.Right, Atk); // Right
        }
    }
}

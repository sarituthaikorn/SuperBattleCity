using SuperBattleCity.Properties;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace SuperBattleCity
{
    enum Tag
    {
        MyTank,
        EnemyTank,
        BossMap
    }
    internal class Bullet : MoveThing
    {
        public Tag Tag { get; set; }
        public bool IsDestory { get; set; }
        public int Atk { get; set; }
        public bool SteelDestory { get; set; }
        public Bullet(int x, int y, int speed, Direction dir, Tag tag,int atk)
        {
            IsDestory = false;
            this.X = x;
            this.Y = y;
            this.Speed = speed;
            this.Atk = atk;
            this.SteelDestory = false;
            if (Atk >= 5)
            {
                this.SteelDestory=true;
            }
            BitmapDown = Resources.BulletDown;
            BitmapUp = Resources.BulletUp;
            BitmapRight = Resources.BulletRight;
            BitmapLeft = Resources.BulletLeft;
            this.Dir = dir;
            this.Tag = tag;

            this.X -= Width / 2;
            this.Y -= Height / 2;
        }
        public override void DrawSelf()
        {
            base.DrawSelf();
        }

        public override void Update()
        {
            MoveCheck();
            Move();
            base.Update();
        }

        private void MoveCheck()
        {
            if (Dir == Direction.Up)
            {
                if (Y + Height / 2 + 3 < 0)
                {
                    IsDestory = true; return;
                }
            }
            else if (Dir == Direction.Down)
            {
                if (Y + Height / 2 - 3 > 450)
                {
                    IsDestory = true; return;
                }
            }
            else if (Dir == Direction.Left)
            {
                if (X + Width / 2 - 3 < 0)
                {
                    IsDestory = true; return;
                }
            }
            else if (Dir == Direction.Right)
            {
                if (X + Width / 2 + 3 > 450)
                {
                    IsDestory = true; return;
                }
            }
            Rectangle rect = GetRectangle();

            rect.X = X + Width / 2 - 3;
            rect.Y = Y + Height / 2 - 3;
            rect.Height = 3; 
            rect.Width = 3;

            int xExplosion = this.X + Width / 2;
            int yExplosion = this.Y + Height / 2;

            Wall wall = null;
            if ((wall = BattleFiled.IsCollidedWall(rect)) != null)
            {
                IsDestory = true;
                BattleFiled.DestoryWall(wall);
                BattleFiled.CreateExplosion(xExplosion, yExplosion);
                SoundManager.PlayBlast();
                return;
            }


            if ((wall = BattleFiled.IsCollidedSteel(rect))!= null) 
            {
                if (SteelDestory == false)
                {
                    BattleFiled.CreateExplosion(xExplosion, yExplosion);
                    IsDestory = true; return;
                }
                else
                {
                    IsDestory = true;
                    BattleFiled.DestoryWall(wall);
                    BattleFiled.CreateExplosion(xExplosion, yExplosion);
                    SoundManager.PlayBlast();
                    return;
                }

            }
            if (BattleFiled.IsCollidedHQSW(rect) != null)
            {
                BattleFiled.CreateExplosion(xExplosion, yExplosion);
                IsDestory = true; return;

            }

            if (BattleFiled.IsCollidedBoss(rect))
            {
                SoundManager.PlayBlast();
                GameController.ChangeToGameOver(); return;

            }
            if (Tag == Tag.BossMap)
            {
                BossMap boss = null;
                if((boss = BattleFiled.IsCollidedBossMap(rect)) != null)
                {
                    IsDestory = true;
                    BattleFiled.DestoryBoss(boss);
                    BattleFiled.CreateExplosion(xExplosion, yExplosion);
                    SoundManager.Playhit();
                    return;
                }
            }
            if (Tag == Tag.MyTank)
            {
                EnemyTank tank = null;
                if ((tank = BattleFiled.IsCollidedEnemyTank(rect)) != null)
                {
                    IsDestory = true;
                    BattleFiled.DestoryTank(tank);
                    BattleFiled.CreateExplosion(xExplosion, yExplosion);
                    SoundManager.Playhit();
                    return;
                }
            }
            else if (Tag == Tag.EnemyTank)
            {
                PlayerTank mytank = null;
                if ((mytank = BattleFiled.IsCollidedMyTank(rect)) != null)
                {
                    IsDestory = true;
                    BattleFiled.CreateExplosion(xExplosion, yExplosion);
                    SoundManager.PlayBlast();
                    mytank.TakeDamage(Atk);
                    return;
                }


            }

        }
        private void ChangeDirection()
        {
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
    }
}

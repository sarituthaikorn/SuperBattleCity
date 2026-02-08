using SuperBattleCity.Properties;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SuperBattleCity
{
    internal class PlayerTank : MoveThing
    {
        public bool IsMoving { get; set; }
        public bool IsDamage { get; set; }
        public bool Morethan { get; set; }

        public int HP { get; set; }
        public int Atk { get; set; }
        private int originalX;
        private int originalY;
        private bool IceArea;

        public PlayerTank(int x, int y, int speed)
        {
            Morethan = false;
            IsMoving = false;
            IsDamage = true;
            this.X = x; 
            this.Y = y;
            originalX = x;
            originalY = y;
            this.Speed = speed;

            BitmapDown = Resources.MyTankDown;
            BitmapUp = Resources.MyTankUp;
            BitmapRight = Resources.MyTankRight;
            BitmapLeft = Resources.MyTankLeft;
            this.Dir = Direction.Up; 
            HP = 5;
            Atk = 1;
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
                if (Y - Speed < 0)
                {
                    IsMoving = false; return;
                }
            }
            else if (Dir == Direction.Down)
            {
                if (Y + Speed + Height > 450)
                {
                    IsMoving = false; return;
                }
            }
            else if (Dir == Direction.Left)
            {
                if (X - Speed < 0)
                {
                    IsMoving = false; return;
                }
            }
            else if (Dir == Direction.Right)
            {
                if (X + Speed + Width > 450)
                {
                    IsMoving = false; return;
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
                IsMoving = false; return;
            }
            if (BattleFiled.IsCollidedSteel(rect) != null)
            {
                IsMoving = false; return;
            }
            if (BattleFiled.IsCollidedHQSW(rect) != null)
            {
                IsMoving = false; return;
            }
            if (BattleFiled.IsCollidedHQSD(rect) != null)
            {
                BattleFiled.CheckAndCreateSteelWallOnCollideWithHQ();
                return;
            }
            if (BattleFiled.IsCollidedTree(rect) != null)
            {
                return;
            }
            if (BattleFiled.IsCollidedTree(rect) != null)
            {
                return;
            }
            if (BattleFiled.IsCollidedIce(rect) != null)
            {
                IceArea = true;
            }
            else
            {
                IceArea = false;
            }
            if (BattleFiled.IsCollidedWater(rect) != null)
            {
                IsMoving = false; return;
            }
            if (BattleFiled.IsCollidedBoss(rect))
            {
                IsMoving = false; return;
            }
            if (BattleFiled.IsCollidedTankShield(rect) != null)
            {
                BattleFiled.CheckTankShield();
                return;
            }
            if (BattleFiled.IsCollidedStar(rect) != null)
            {
                BattleFiled.CheckStar();
                return;
            }
            
            if(BattleFiled.IsCollidedExtra(rect) != null)
            {
                BattleFiled.CheckExtra();
                return;
            }
            if(BattleFiled.IsCollidedGrenede(rect) != null)
            {
                BattleFiled.CheckGrenade();
                return;
            }
            if(BattleFiled.IsCollidedMore(rect) != null)
            {
                BattleFiled.CheckMore();
                return;
            }
            if(BattleFiled.IsCollidedFreeze(rect) != null)
            {
                BattleFiled.CheckFreeze();
                return;
            }

        }


        private void Move()
        {
            if (IsMoving == false) return;
            int currentSpeed = IceArea ? Speed * 2 : Speed;  //
            switch (Dir)
            {
                case Direction.Up:
                    Y -= currentSpeed;
                    break;
                case Direction.Down:
                    Y += currentSpeed;
                    break;
                case Direction.Left:
                    X -= currentSpeed;
                    break;
                case Direction.Right:
                    X += currentSpeed;
                    break;
            }
        }
        public void KeyDown(KeyEventArgs args)
        {
            switch (args.KeyCode)
            {
                case Keys.W:
                    Dir = Direction.Up;
                    IsMoving = true;
                    break;
                case Keys.S:
                    Dir = Direction.Down;
                    IsMoving = true;
                    break;
                case Keys.A:
                    Dir = Direction.Left;
                    IsMoving = true;
                    break;
                case Keys.D:
                    Dir = Direction.Right;
                    IsMoving = true;
                    break;
                case Keys.Space:
                    Attack();
                    break;

            }
        }

        private void Attack()
        {
            SoundManager.PlayFire();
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
                    y += Height;
                    break;
                case Direction.Left:
                    y = y + Height / 2;
                    break;
                case Direction.Right:
                    x += Width;
                    y = y + Height / 2;
                    break;

            }
            if (Morethan == false)
            {
                BattleFiled.CreateBullet(x, y, Tag.MyTank, Dir, Atk);
            }
            else
            {
                BattleFiled.CreateBullet(x, y, Tag.EnemyTank, Dir, Atk);
                BattleFiled.CreateBullet(centerX, this.Y, Tag.EnemyTank, Direction.Up, Atk);       // Up
                BattleFiled.CreateBullet(centerX, this.Y + Height, Tag.EnemyTank, Direction.Down, Atk); // Down
                BattleFiled.CreateBullet(this.X, centerY, Tag.EnemyTank, Direction.Left, Atk);      // Left
                BattleFiled.CreateBullet(this.X + Width, centerY, Tag.EnemyTank, Direction.Right, Atk); // Right
            }
        }

        public void KeyUp(KeyEventArgs args)
        {
            switch (args.KeyCode)
            {
                case Keys.W:
                    IsMoving = false;
                    break;
                case Keys.S:
                    IsMoving = false;
                    break;
                case Keys.A:
                    IsMoving = false;
                    break;
                case Keys.D:
                    IsMoving = false;
                    break;


            }
        }

        public void TakeDamage(int Damage)
        {
            if (IsDamage == true)
            {
                HP = HP - Damage;
            }
            if (HP <= 0)
            {
                BattleFiled.CreateMyTank();
            }
        }
    }
}

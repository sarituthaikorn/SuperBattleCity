using SuperBattleCity.Properties;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Windows.Forms;
using System.Reflection.Emit;
using System.Reflection;

namespace SuperBattleCity
{
    internal class BattleFiled 
    {
        private static bool Extraon=false;
        private static List<Wall> wallList = new List<Wall>();
        private static List<Wall> steelList = new List<Wall>();
        private static List<Wall> treeList = new List<Wall>();
        private static List<Wall> waterList = new List<Wall>();
        private static List<Wall> iceList = new List<Wall>();
        private static List<HQShieldWall> HQSWList = new List<HQShieldWall>();
        private static HeadQuarter boss;
        private static PlayerTank myTank;
        private static List<HQShield> hqShieldList = new List<HQShield>();
        private static List<TankShield> tankShieldList = new List<TankShield>();
        private static List<StarUpgrade> StarUpgradeList = new List<StarUpgrade>();
        private static List<BossMap> Bosslist = new List<BossMap>(); //BossMap
        private static List<ExtraPoint>ExtraList = new List<ExtraPoint>();//Extrapoint
        private static List<Grenade>GrenadeList = new List<Grenade>();//Grenade
        private static List<MoreBullet>MoreList = new List<MoreBullet>();//MoreBUllet
        private static List<TimeFreeze>FreezesList = new List<TimeFreeze>();//FreezeTime

        private static List<EnemyTank> tankList = new List<EnemyTank>();
        private static List<Bullet> bulletList = new List<Bullet>();
        private static Object _bulletLock = new object();

        private static List<Explosion> expList = new List<Explosion>();

        private static int enemyBornSpeed = 180; 
        private static int enemyBornCount = 60;
        private static int enemyCount = 5;

        private static Point[] points = new Point[3];

        public static void Start()
        {

            points[0].X = 0; points[0].Y = 0;

            points[1].X = 7 * 30; points[1].Y = 0;

            points[2].X = 14 * 30; points[2].Y = 0;

        }

        public static void Update()
        {
            foreach (Wall nm in wallList)
            {
                nm.Update();
            }
            foreach (Wall nm in steelList)
            {
                nm.Update();
            }
            foreach (Wall nm in waterList)
            {
                nm.Update();
            }
            foreach (Wall nm in iceList)
            {
                nm.Update();
            }
            if (HQSWList.Count > 0)
            {
                foreach (HQShieldWall nm in HQSWList)
                {
                    nm.Update();
                }
            }
            if (StarUpgradeList.Count > 0)
            {
                foreach (StarUpgrade nm in StarUpgradeList)
                {
                    nm.Update();
                }
            }

            if (tankShieldList.Count > 0)
            {
                foreach (TankShield nm in tankShieldList)
                {
                    nm.Update();
                }
            }
            if (ExtraList.Count > 0)
            {
                foreach (ExtraPoint nm in ExtraList)
                {
                    nm.Update();
                }
            }
            if (GrenadeList.Count > 0)
            {
                foreach (Grenade nm in GrenadeList)
                {
                    nm.Update();
                }
            }
            if (MoreList.Count > 0)
            {
                foreach (MoreBullet nm in MoreList)
                {
                    nm.Update();
                }
            }
            if (FreezesList.Count > 0)
            {
                foreach (TimeFreeze nm in FreezesList)
                {
                    nm.Update();
                }
            }
            if (Bosslist.Count > 0)
            {
                foreach (BossMap nm in Bosslist)
                {
                    nm.Update();
                }
            }
            foreach (EnemyTank tank in tankList)
            {
                tank.Update();
            }
            CheckAndDestoryBullet();
            for (int i = 0; i < bulletList.Count; i++)
            {
                Bullet bullet = bulletList[i];
                bullet.Update();
            }
            if (hqShieldList.Count > 0)
            {
                foreach (HQShield hQ in hqShieldList)
                {
                    hQ.Update();
                }
            }
            

            foreach (Explosion exp in expList)
            {
                exp.Update();
            }

            CheckAndDestoryExposion();

            boss.Update();
            myTank.Update();
            EnemyBorn();
            foreach (Wall nm in treeList)
            {
                nm.Update();
            }

        }


        private static void CheckAndDestoryBullet()
        {
            List<Bullet> needToDestory = new List<Bullet>();
            foreach (Bullet bullet in bulletList)
            {
                if (bullet.IsDestory == true)
                {
                    needToDestory.Add(bullet);
                }
            }
            foreach (Bullet bullet in needToDestory)
            {
                bulletList.Remove(bullet);

            }
        }

        private static void CheckAndDestoryExposion()
        {
            List<Explosion> needToDestory = new List<Explosion>();
            foreach (Explosion exp in expList)
            {
                if (exp.IsNeedDestory == true)
                {
                    needToDestory.Add(exp);
                }
            }
            foreach (Explosion exp in needToDestory)
            {
                expList.Remove(exp);

            }
        }

        public static void CreateExplosion(int x, int y)
        {
            Explosion exp = new Explosion(x, y);
            expList.Add(exp);
        }


        public static void CreateBullet(int x, int y, Tag tag, Direction dir,int Atk)
        {
            Bullet bullet = new Bullet(x, y, 7, dir, tag,Atk);
            bulletList.Add(bullet);

        }

        public static void DestoryWall(Wall wall)
        {
            wallList.Remove(wall);
            steelList.Remove(wall);
        }

        public static void DestoryBoss(BossMap tank)
        {
            tank.HP -= myTank.Atk;
            if (tank.HP <= 0)
            {
                Bosslist.Remove(tank);
                if (Extraon == true)
                {
                    GameController.IncreaseScore((tank.Score) * 2);
                }
                else
                {
                    GameController.IncreaseScore(tank.Score);
                }
            }
        }
        public static void DestoryTank(EnemyTank tank)
        {
            tank.HP -= myTank.Atk;
            Random rd = new Random();
            if (tank.HP <= 0)
            {
                tankList.Remove(tank);
                int index = rd.Next(0, 3);
                int Bonus = rd.Next(1, 5);
                Point position = points[index];
                if (Bonus == 1)
                {
                    int item_Bonus = rd.Next(1, 8);
                    switch (item_Bonus)
                    {
                        case 1:
                            CreateIHQSheild(position.X, position.Y, Resources.GEMARROW);
                            break;
                        case 2:
                            CreateIStarUpgrade(position.X, position.Y, Resources.GEMSTAR);
                            break;
                        case 3:
                            CreateITankSheild(position.X, position.Y, Resources.GEMHAT);
                            break;
                        case 4:
                            CreateExTra(position.X, position.Y, Resources.x2);
                            break;
                        case 5:
                            CreateGrenade (position.X, position.Y, Resources.GEMGRENADE);
                            break;
                        case 6:
                            CreateMoreBullet(position.X, position.Y, Resources.GEMTANK);
                            break;
                        case 7:
                            CreateFreezeTime(position.X, position.Y, Resources.GEMCLOCK);
                            break;
                    }

                }
                if (Extraon == true)
                {
                    GameController.IncreaseScore((tank.Score)*2);
                }
                else
                {
                    GameController.IncreaseScore(tank.Score);
                }
                
            }
        }
        public static void DestroyAllTanks()
        {
            Random rd = new Random();

            // Loop through a copy of the tankList to avoid modifying the collection during iteration
            foreach (var tank in tankList.ToList())
            {
                // Damage the tank
                tank.HP -= tank.HP;

                // If the tank is destroyed
                if (tank.HP <= 0)
                {
                    tankList.Remove(tank); // Remove the tank from the list
                    int index = rd.Next(0, 3);
                    int Bonus = rd.Next(1, 5);
                    Point position = points[index];

                    // Generate random bonus if applicable
                    if (Bonus == 1)
                    {
                        int item_Bonus = rd.Next(1, 8);
                        switch (item_Bonus)
                        {
                            case 1:
                                CreateIHQSheild(position.X, position.Y, Resources.GEMARROW);
                                break;
                            case 2:
                                CreateIStarUpgrade(position.X, position.Y, Resources.GEMSTAR);
                                break;
                            case 3:
                                CreateITankSheild(position.X, position.Y, Resources.GEMHAT);
                                break;
                            case 4:
                                CreateExTra(position.X, position.Y, Resources.x2);
                                break;
                            case 5:
                                CreateGrenade(position.X, position.Y, Resources.GEMGRENADE);
                                break;
                            case 6:
                                CreateMoreBullet(position.X, position.Y, Resources.GEMTANK);
                                break;
                            case 7:
                                CreateFreezeTime(position.X, position.Y, Resources.GEMCLOCK);
                                break;
                        }
                    }

                    // Update the score
                    if (Extraon == true)
                    {
                        GameController.IncreaseScore((tank.Score) * 2);
                    }
                    else
                    {
                        GameController.IncreaseScore(tank.Score);
                    }
                }
            }
        }
        private static void CreateIHQSheild(int x, int y,Image img)
        {
            hqShieldList.Clear();
            int xPosition = x ;
            int yPosition = y ;
            HQShield Item = new HQShield(xPosition, yPosition, img);
            hqShieldList.Add(Item);
        }
        private static void CreateIStarUpgrade(int x, int y,Image img)
        {
            StarUpgradeList.Clear();
            int xPosition = x;
            int yPosition = y;
            StarUpgrade Item = new StarUpgrade(xPosition, yPosition, img);
            StarUpgradeList.Add(Item);
        }
        private static void CreateITankSheild(int x, int y, Image img)
        {
            tankShieldList.Clear();
            int xPosition = x;
            int yPosition = y;
            TankShield Item = new TankShield(xPosition, yPosition, img);
            tankShieldList.Add(Item);
        }
        private static void EnemyBorn()
        {
            if (enemyCount > 0)
            {
                enemyBornCount++;
                if (enemyBornCount < enemyBornSpeed) return;

                SoundManager.PlayAdd();

                Random rd = new Random();
                int index = rd.Next(0, 3);
                Point position = points[index];

                int enemyType = rd.Next(1, 5);
                switch (enemyType)
                {
                    case 1:
                        CreateEnemyTank1(position.X, position.Y);
                        break;
                    case 2:
                        CreateEnemyTank2(position.X, position.Y);
                        break;
                    case 3:
                        CreateEnemyTank3(position.X, position.Y);
                        break;
                    case 4:
                        CreateEnemyTank4(position.X, position.Y);
                        break;
                }


                enemyBornCount = 0;
                enemyCount -= 1;
            }
            
            else if ((enemyCount <= 0)&& tankList.Count == 0) 
            {
                ClearMap();
                enemyCount = 10* GameController.Level;
                GameController.NextLevel();
            }


        }
        private static void CreateExTra(int x, int y, Image img)
        {
            ExtraList.Clear();
            int xPosition = x;
            int yPosition = y;
            ExtraPoint Item = new ExtraPoint(xPosition, yPosition, img);
            ExtraList.Add(Item);
        }
        private static void CreateGrenade(int x, int y, Image img)
        {
            GrenadeList.Clear();
            int xPosition = x;
            int yPosition = y;
            Grenade Item = new Grenade(xPosition, yPosition, img);
            GrenadeList.Add(Item);
        }
        private static void CreateMoreBullet(int x, int y, Image img)
        {
            MoreList.Clear();
            int xPosition = x;
            int yPosition = y;
            MoreBullet Item = new MoreBullet(xPosition, yPosition, img);
            MoreList.Add(Item);
        }
        private static void CreateFreezeTime(int x, int y, Image img)
        {
            FreezesList.Clear();
            int xPosition = x;
            int yPosition = y;
            TimeFreeze Item = new TimeFreeze(xPosition, yPosition, img);
            FreezesList.Add(Item);
        }
        private static void CreateBossMap(int x, int y)
        {
            BossMap tank = new BossMap(x, y, 4, 4, 100, 2500, Resources.YellowDown, Resources.YellowUp
                , Resources.YellowLeft, Resources.YellowRight);
            Bosslist.Add(tank);
        }
        private static void CreateEnemyTank1(int x, int y)
        {
            EnemyTank tank = new EnemyTank(x, y, 2,2,1,5, Resources.GrayDown, Resources.GrayUp
                , Resources.GrayLeft, Resources.GrayRight);
            tankList.Add(tank);
        }

        private static void CreateEnemyTank2(int x, int y)
        {
            EnemyTank tank = new EnemyTank(x, y, 2,2,4,15,Resources.GreenDown, Resources.GreenUp
                , Resources.GreenLeft, Resources.GreenRight);
            tankList.Add(tank);
        }

        private static void CreateEnemyTank3(int x, int y)
        {
            EnemyTank tank = new EnemyTank(x, y, 4,1,1,10 ,Resources.QuickDown, Resources.QuickUp
                , Resources.QuickLeft, Resources.QuickRight);
            tankList.Add(tank);
        }

        private static void CreateEnemyTank4(int x, int y)
        {
            EnemyTank tank = new EnemyTank(x, y, 2, 2, 1,10, Resources.SlowDown, Resources.SlowUp
                , Resources.SlowLeft, Resources.SlowRight);
            tankList.Add(tank);
        }

        public static Wall IsCollidedWall(Rectangle rt)
        {
            foreach (Wall wall in wallList)
            {
                if (wall.GetRectangle().IntersectsWith(rt))
                {
                    return wall;
                }

            }
            return null;
        }
        public static Wall IsCollidedSteel(Rectangle rt)
        {
            foreach (Wall wall in steelList)
            {
                if (wall.GetRectangle().IntersectsWith(rt))
                {
                    return wall;
                }

            }
            return null;
        }
        public static HQShieldWall IsCollidedHQSW(Rectangle rt)
        {
            foreach (HQShieldWall wall in HQSWList)
            {
                if (wall.GetRectangle().IntersectsWith(rt))
                {
                    return wall;
                }

            }
            return null;
        }
        public static Wall IsCollidedTree(Rectangle rt)
        {
            foreach (Wall wall in treeList)
            {
                if (wall.GetRectangle().IntersectsWith(rt))
                {
                    return wall;
                }

            }
            return null;
        }
        public static Wall IsCollidedIce(Rectangle rt)
        {
            foreach (Wall wall in iceList)
            {
                if (wall.GetRectangle().IntersectsWith(rt))
                {
                    return wall;
                }

            }
            return null;
        }
        public static Wall IsCollidedWater(Rectangle rt)
        {
            foreach (Wall wall in waterList)
            {
                if (wall.GetRectangle().IntersectsWith(rt))
                {
                    return wall;
                }

            }
            return null;
        }
        public static HQShield IsCollidedHQSD(Rectangle rt)
        {
            foreach (HQShield hQ in hqShieldList)
            {
                if (hQ.GetRectangle().IntersectsWith(rt))
                {
                    return hQ;
                }

            }
            return null;
        }
        public static TankShield IsCollidedTankShield(Rectangle rt)
        {
            foreach (TankShield hQ in tankShieldList)
            {
                if (hQ.GetRectangle().IntersectsWith(rt))
                {
                    return hQ;
                }

            }
            return null;
        }
        public static StarUpgrade IsCollidedStar(Rectangle rt)
        {
            foreach (StarUpgrade hQ in StarUpgradeList)
            {
                if (hQ.GetRectangle().IntersectsWith(rt))
                {
                    return hQ;
                }

            }
            return null;
        }
        public static ExtraPoint IsCollidedExtra(Rectangle rt)
        {
            foreach (ExtraPoint hQ in ExtraList)
            {
                if (hQ.GetRectangle().IntersectsWith(rt))
                {
                    return hQ;
                }

            }
            return null;
        }
        public static Grenade IsCollidedGrenede(Rectangle rt)
        {
            foreach (Grenade hQ in GrenadeList)
            {
                if (hQ.GetRectangle().IntersectsWith(rt))
                {
                    return hQ;
                }

            }
            return null;
        }
        public static MoreBullet IsCollidedMore(Rectangle rt)
        {
            foreach (MoreBullet hQ in MoreList)
            {
                if (hQ.GetRectangle().IntersectsWith(rt))
                {
                    return hQ;
                }

            }
            return null;
        }

        public static TimeFreeze IsCollidedFreeze(Rectangle rt)
        {
            foreach (TimeFreeze hQ in FreezesList)
            {
                if (hQ.GetRectangle().IntersectsWith(rt))
                {
                    return hQ;
                }

            }
            return null;
        }
        public static bool IsCollidedBoss(Rectangle rt)
        {
            return boss.GetRectangle().IntersectsWith(rt);

        }

        public static PlayerTank IsCollidedMyTank(Rectangle rt)
        {
            if (myTank.GetRectangle().IntersectsWith(rt)) return myTank;
            else return null;
        }

        public static EnemyTank IsCollidedEnemyTank(Rectangle rt)
        {
            foreach (EnemyTank tank in tankList)
            {
                if (tank.GetRectangle().IntersectsWith(rt))
                {
                    return tank;
                }

            }
            return null;
        }
        public static BossMap IsCollidedBossMap(Rectangle rt)
        {
            foreach (BossMap tank in Bosslist)
            {
                if (tank.GetRectangle().IntersectsWith(rt))
                {
                    return tank;
                }

            }
            return null;
        }

        public static void CreateMyTank()
        {
            if (GameController.Lives > 1)
            {
                int x = 5 * 30;
                int y = 14 * 30;
                myTank = new PlayerTank(x, y, 2);
                GameController.Lives--;
            }
            else
            {
                SoundManager.PlayBlast();
                GameController.ChangeToGameOver(); return;
            }
        }
        private static void ClearMap()
        {
            wallList.Clear();
            steelList.Clear();
            treeList.Clear();
            waterList.Clear();
            iceList.Clear();
            tankList.Clear();
            bulletList.Clear();
            expList.Clear();
            hqShieldList.Clear();
            tankShieldList.Clear();
            StarUpgradeList.Clear();
            myTank.SetPosition(5 * 30, 14 * 30);
        }

        public static void CreateMap(int level)
        {
            // สร้างแผนที่ตามด่าน
            switch (level)
            {
                case 1:
                    //SoundManager.PlayAdd();

                    //Random rd = new Random();
                    //int index = rd.Next(0, 3);
                    //Point position = points[index];
                    //CreateBossMap(position.X, position.Y);
                    CreateWall(1, 1, 5, Resources.wall, wallList);
                    CreateWall(3, 1, 5, Resources.wall, wallList);
                    CreateWall(5, 1, 5, Resources.wall, wallList);
                    CreateWall(7, 1, 5, Resources.wall, wallList);
                    CreateWall(9, 1, 5, Resources.wall, wallList);
                    CreateWall(11, 1, 5, Resources.wall, wallList);
                    CreateWall(13, 1, 5, Resources.wall, wallList);
                    CreateWall(7, 5, 1, Resources.water, waterList);
                    CreateWall(2, 7, 1, Resources.wall, wallList);
                    CreateWall(3, 7, 1, Resources.wall, wallList);
                    CreateWall(4, 7, 1, Resources.wall, wallList);
                    CreateWall(6, 7, 1, Resources.wall, wallList);
                    CreateWall(7, 6, 2, Resources.wall, wallList);
                    CreateWall(8, 7, 1, Resources.wall, wallList);
                    CreateWall(10, 7, 1, Resources.wall, wallList);
                    CreateWall(11, 7, 1, Resources.wall, wallList);
                    CreateWall(12, 7, 1, Resources.wall, wallList);

                    CreateWall(1, 9, 5, Resources.wall, wallList);
                    CreateWall(0, 7, 1, Resources.steel, steelList);
                    CreateWall(14, 7, 1, Resources.steel, steelList);
                    CreateWall(3, 9, 5, Resources.wall, wallList);
                    CreateWall(5, 9, 3, Resources.wall, wallList);
                    CreateWall(9, 9, 3, Resources.wall, wallList);
                    CreateWall(6, 10, 1, Resources.wall, wallList);
                    CreateWall(7, 10, 2, Resources.wall, wallList);
                    CreateWall(8, 10, 1, Resources.wall, wallList);
                    CreateWall(11, 9, 5, Resources.wall, wallList);
                    CreateWall(13, 9, 5, Resources.wall, wallList);

                    CreateWall(6, 13, 2, Resources.wall, wallList);
                    CreateWall(7, 13, 1, Resources.wall, wallList);
                    CreateWall(8, 13, 2, Resources.wall, wallList);

                    CreateBoss(7, 14, Resources.Boss);
                    break;
                    
                case 2:
                    CreateWall(1, 1, 2, Resources.wall, wallList);
                    CreateWall(0, 4, 2, Resources.trees, treeList);
                    CreateWall(1, 5, 1, Resources.trees, treeList);
                    CreateWall(3, 1, 2, Resources.steel, steelList);
                    CreateWall(1, 6, 1, Resources.wall, wallList);
                    CreateWall(2, 6, 1, Resources.wall, wallList);
                    CreateWall(3, 6, 1, Resources.wall, wallList);
                    CreateWall(3, 4, 1, Resources.wall, wallList);
                    CreateWall(6, 2, 1, Resources.wall, wallList);
                    CreateWall(6, 4, 1, Resources.steel, steelList);
                    CreateWall(7, 1, 1, Resources.steel, steelList);
                    CreateWall(7, 2, 1, Resources.wall, wallList);
                    CreateWall(9, 4, 1, Resources.trees, treeList);
                    CreateWall(9, 2, 1, Resources.wall, wallList);
                    CreateWall(10, 2, 1, Resources.wall, wallList);
                    CreateWall(10, 4, 1, Resources.trees, treeList);
                    CreateWall(8, 4, 1, Resources.trees, treeList);
                    CreateWall(11, 2, 3, Resources.wall, wallList);
                    CreateWall(13, 1, 3, Resources.wall, wallList);
                    CreateWall(12, 3, 2, Resources.steel, steelList);
                    CreateWall(7, 5, 1, Resources.water, waterList);
                    CreateWall(6, 5, 1, Resources.water, waterList);
                    CreateWall(8, 5, 1, Resources.water, waterList);

                    CreateWall(3, 7, 2, Resources.steel, steelList);
                    CreateWall(5, 7, 1, Resources.trees, treeList);
                    CreateWall(6, 7, 1, Resources.trees, treeList);
                    CreateWall(7, 6, 2, Resources.trees, treeList);
                    CreateWall(8, 7, 1, Resources.steel, steelList);
                    CreateWall(10, 7, 1, Resources.water, waterList);
                    CreateWall(11, 7, 1, Resources.water, waterList);
                    CreateWall(12, 7, 1, Resources.water, waterList);

                    CreateWall(1, 8, 7, Resources.wall, wallList);
                    CreateWall(0, 8, 1, Resources.steel, steelList);
                    CreateWall(14, 6, 1, Resources.steel, steelList);

                    CreateWall(3, 9, 4, Resources.wall, wallList);
                    CreateWall(4, 7, 2, Resources.trees, treeList);
                    CreateWall(3, 14, 1, Resources.wall, wallList);
                    CreateWall(5, 9, 3, Resources.wall, wallList);
                    CreateWall(9, 8, 2, Resources.trees, treeList);
                    CreateWall(10, 8, 1, Resources.trees, treeList);
                    CreateWall(10, 9, 5, Resources.wall, wallList);
                    CreateWall(11, 12, 1, Resources.wall, wallList);
                    CreateWall(12, 12, 1, Resources.wall, wallList);
                    CreateWall(13, 12, 1, Resources.wall, wallList);
                    CreateWall(12, 6, 1, Resources.trees, treeList);
                    CreateWall(13, 6, 1, Resources.trees, treeList);




                    CreateWall(7, 10, 2, Resources.steel, steelList);
                    CreateWall(8, 8, 4, Resources.wall, wallList);
                    CreateWall(12, 9, 2, Resources.steel, steelList);
                    CreateWall(13, 9, 2, Resources.steel, steelList);

                    CreateWall(6, 13, 2, Resources.wall, wallList);
                    CreateWall(7, 13, 1, Resources.wall, wallList);
                    CreateWall(8, 13, 2, Resources.wall, wallList);

                    CreateBoss(7, 14, Resources.Boss);
                    break;
                case 3:
                    // สร้างแผนที่สำหรับด่าน 3
                    CreateWall(0, 2, 1, Resources.trees, treeList);
                    CreateWall(1, 3, 1, Resources.trees, treeList);
                    CreateWall(2, 3, 1, Resources.trees, treeList);
                    CreateWall(3, 3, 1, Resources.trees, treeList);
                    CreateWall(4, 2, 1, Resources.trees, treeList);
                    CreateWall(5, 1, 3, Resources.wall, wallList);
                    CreateWall(6, 2, 1, Resources.trees, treeList);
                    CreateWall(7, 1, 3, Resources.wall, wallList);
                    CreateWall(8, 2, 1, Resources.trees, treeList);
                    CreateWall(9, 3, 1, Resources.trees, treeList);
                    CreateWall(10, 3, 1, Resources.trees, treeList);
                    CreateWall(11, 3, 1, Resources.trees, treeList);
                    CreateWall(12, 2, 1, Resources.trees, treeList);
                    CreateWall(13, 3, 3, Resources.trees, treeList);
                    CreateWall(14, 6, 2, Resources.trees, treeList);
                    CreateWall(12, 5, 2, Resources.water, waterList);
                    CreateWall(11, 5, 1, Resources.water, waterList);
                    CreateWall(10, 5, 1, Resources.water, waterList);
                    CreateWall(13, 6, 1, Resources.water, waterList);
                    CreateWall(9, 5, 1, Resources.trees, treeList);
                    CreateWall(0, 3, 2, Resources.wall, wallList);
                    CreateWall(0, 5, 2, Resources.water, waterList);
                    CreateWall(1, 5, 1, Resources.water, waterList);
                    CreateWall(2, 5, 1, Resources.water, waterList);
                    CreateWall(3, 5, 1, Resources.trees, treeList);
                    CreateWall(1, 6, 3, Resources.wall, wallList);
                    CreateWall(3, 6, 1, Resources.wall, wallList);
                    CreateWall(2, 6, 2, Resources.wall, wallList);
                    CreateWall(9, 6, 1, Resources.wall, wallList);
                    CreateWall(10, 6, 2, Resources.wall, wallList);
                    CreateWall(11, 6, 3, Resources.wall, wallList);
                    CreateWall(12, 7, 2, Resources.wall, wallList);
                    CreateWall(13, 7, 3, Resources.ice, iceList);
                    CreateWall(14, 8, 1, Resources.ice, iceList);
                    CreateWall(1, 9, 1, Resources.ice, iceList);
                    CreateWall(2, 8, 2, Resources.ice, iceList);
                    CreateWall(3, 7, 2, Resources.ice, iceList);
                    CreateWall(4, 7, 2, Resources.ice, iceList);
                    CreateWall(5, 8, 1, Resources.ice, iceList);
                    CreateWall(7, 8, 1, Resources.ice, iceList);
                    CreateWall(8, 7, 2, Resources.ice, iceList);
                    CreateWall(9, 7, 2, Resources.ice, iceList);
                    CreateWall(10, 8, 2, Resources.ice, iceList);
                    CreateWall(11, 9, 1, Resources.ice, iceList);
                    CreateWall(14, 9, 1, Resources.trees, treeList);
                    CreateWall(12, 10, 3, Resources.wall, wallList);
                    CreateWall(13, 10, 2, Resources.wall, wallList);
                    CreateWall(14, 10, 1, Resources.wall, wallList);
                    CreateWall(0, 10, 3, Resources.wall, wallList);
                    CreateWall(10, 10, 1, Resources.wall, wallList);
                    CreateWall(1, 10, 2, Resources.wall, wallList);
                    CreateWall(2, 10, 1, Resources.wall, wallList);
                    CreateWall(11, 10, 2, Resources.wall, wallList);
                    CreateWall(3, 9, 3, Resources.wall, wallList);
                    CreateWall(4, 9, 2, Resources.wall, wallList);
                    CreateWall(5, 9, 1, Resources.steel, steelList);
                    CreateWall(7, 9, 1, Resources.steel, steelList);
                    CreateWall(8, 9, 2, Resources.wall, wallList);
                    CreateWall(9, 9, 3, Resources.wall, wallList);

                    CreateWall(12, 9, 2, Resources.wall, wallList);

                    CreateWall(1, 4, 1, Resources.wall, wallList);
                    CreateWall(2, 4, 1, Resources.wall, wallList);
                    CreateWall(3, 4, 1, Resources.wall, wallList);
                    CreateWall(4, 3, 4, Resources.wall, wallList);
                    CreateWall(1, 4, 2, Resources.wall, wallList);
                    CreateWall(8, 3, 4, Resources.wall, wallList);
                    CreateWall(9, 4, 1, Resources.wall, wallList);
                    CreateWall(10, 4, 1, Resources.wall, wallList);
                    CreateWall(11, 4, 1, Resources.wall, wallList);
                    CreateWall(12, 3, 2, Resources.wall, wallList);
                    CreateWall(6, 3, 7, Resources.wall, wallList);
                    CreateWall(5, 5, 3, Resources.wall, wallList);
                    CreateWall(7, 5, 3, Resources.wall, wallList);
                    CreateWall(5, 4, 1, Resources.steel, steelList);
                    CreateWall(7, 4, 1, Resources.steel, steelList);
                    CreateWall(0, 7, 2, Resources.wall, wallList);
                    CreateWall(0, 9, 1, Resources.trees, treeList);


                    CreateWall(6, 13, 2, Resources.wall, wallList);
                    CreateWall(7, 13, 1, Resources.wall, wallList);
                    CreateWall(8, 13, 2, Resources.wall, wallList);

                    //CreateBoss(7, 14, Resources.Boss);

                    break;

                default:
                    throw new ArgumentOutOfRangeException("Invalid level number");
            }
            





        }
        private static void CreateBoss(int x, int y, Image img)
        {
            int xPosition = x * 30;
            int yPosition = y * 30;
            boss = new HeadQuarter(xPosition, yPosition, img);
        }

        private static void CreateWall(int x, int y, int count, Image img, List<Wall> wallList)
        {

            int xPosition = x * 30;
            int yPosition = y * 30;
            for (int i = yPosition; i < yPosition + count * 30; i += 15)
            {
                Wall wall1 = new Wall(xPosition, i, img);
                Wall wall2 = new Wall(xPosition + 15, i, img);
                wallList.Add(wall1);
                wallList.Add(wall2);

            }


        }
        private static void CreateHQSW(int x, int y, int count, Image img, List<HQShieldWall> wallList)
        {

            int xPosition = x * 30;
            int yPosition = y * 30;
            for (int i = yPosition; i < yPosition + count * 30; i += 15)
            {
                HQShieldWall wall1 = new HQShieldWall(xPosition, i, img);
                HQShieldWall wall2 = new HQShieldWall(xPosition + 15, i, img);
                HQSWList.Add(wall1);
                HQSWList.Add(wall2);

            }


        }
        public static void CheckAndCreateSteelWallOnCollideWithHQ()
        {
            // ตรวจสอบว่า myTank ชนกับ HQShield หรือไม่
            HQShield collidedHQShield = IsCollidedHQSD(myTank.GetRectangle());

            if (collidedHQShield != null)
            {
                hqShieldList.Clear();
                // ถ้าชน ให้สร้างกำแพง steel ที่ตำแหน่งของ HQShield
                CreateHQSW(6, 13, 2, Resources.steel, HQSWList);
                CreateHQSW(7, 13, 1, Resources.steel, HQSWList);
                CreateHQSW(8, 13, 2, Resources.steel, HQSWList); ;

                // เริ่มเวลาหน่วง 10 วินาทีเพื่อทำการลบกำแพง steel
                Task.Delay(10000).ContinueWith(t =>
                {
                    // ลบกำแพง steel หลังจาก 10 วินาที
                    HQSWList.Clear();
                });
            }
        }
        public static void CheckTankShield()
        {
            // ตรวจสอบว่า myTank ชนกับ HQShield หรือไม่
            TankShield collidedTankShield = IsCollidedTankShield(myTank.GetRectangle());

            if (collidedTankShield != null)
            {
                tankShieldList.Clear();
                myTank.IsDamage = false;
            
                Task.Delay(10000).ContinueWith(t =>
                {
                    myTank.IsDamage = true;
                });
            }
        }

        public static void CheckStar()
        {
            // ตรวจสอบว่า myTank ชนกับ HQShield หรือไม่
            StarUpgrade collidedStar = IsCollidedStar(myTank.GetRectangle());

            if (collidedStar != null)
            {
                StarUpgradeList.Clear();
                myTank.Atk += 1;
                myTank.HP += 1;
            }
        }
        public static void CheckExtra()
        {
            // ตรวจสอบว่า myTank ชนกับ HQShield หรือไม่
            ExtraPoint collidedTankShield = IsCollidedExtra(myTank.GetRectangle());

            if (collidedTankShield != null)
            {
                ExtraList.Clear();
                Extraon=true;
                Task.Delay(10000).ContinueWith(t =>
                {
                    Extraon = false;
                });
            }
        }
        public static void CheckGrenade()
        {
            Grenade collidedTankShield = IsCollidedGrenede(myTank.GetRectangle());

            if (collidedTankShield != null)
            {
                GrenadeList.Clear();
                DestroyAllTanks();
            }
        }
        public static void CheckMore() 
        {
            // ตรวจสอบว่า myTank ชนกับ HQShield หรือไม่
            MoreBullet collidedTankShield = IsCollidedMore(myTank.GetRectangle());

            if (collidedTankShield != null)
            {
                MoreList.Clear();
                myTank.Morethan=true;

                Task.Delay(10000).ContinueWith(t =>
                {
                    myTank.Morethan = false;
                });
            }
        }
        public static void CheckFreeze()
        {
            // ตรวจสอบว่า myTank ชนกับ HQShield หรือไม่
            TimeFreeze collidedTankShield = IsCollidedFreeze(myTank.GetRectangle());

            if (collidedTankShield != null)
            {
                FreezesList.Clear();
                foreach (var tank in tankList.ToList())
                {
                    tank.Freeze=true;
                }

                Task.Delay(10000).ContinueWith(t =>
                {
                    foreach (var tank in tankList.ToList())
                    {
                        tank.Freeze = false;
                    }
                });
            }
        }
        public static void KeyDown(KeyEventArgs args)
        {
            myTank.KeyDown(args);
        }

        public static void KeyUp(KeyEventArgs args)
        {
            myTank.KeyUp(args);
        }

    }
}

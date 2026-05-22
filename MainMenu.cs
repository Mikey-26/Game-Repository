using System;
using System.Threading;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace C__11일차_GM_07_송준빈
{
    internal class MainMenu
    {
        static void Story()
        {
            Console.Clear();

            Console.WriteLine("엔터를 눌러주세요!");
            Console.ReadKey();
            Console.WriteLine();

            Console.WriteLine("장르 : RPG 턴제게임 / 세계관 : 브리튼 왕국 / 캐릭터 : 원탁의 기사 아서왕");
            Console.ReadKey();
            Console.WriteLine();

            Console.WriteLine("브리튼,,,");
            Console.ReadKey();
            Console.WriteLine();

            Console.WriteLine("이곳은 지금 아서왕이 다스리는 나라,,,");
            Console.ReadKey();
            Console.WriteLine();

            Console.WriteLine("아서는 숲으로 잠깐 산책을 나갔다.");
            Console.ReadKey();
            Console.WriteLine();

            Console.WriteLine("산책을 하다 어느덧 밤이 되었다.");
            Console.ReadKey();
            Console.WriteLine();

            Console.WriteLine("어두운 숲속에서 갑자기 몬스터들이 나오기 시작했다!");
            Console.ReadKey();
            Console.WriteLine();

            Console.WriteLine("계속하려면 아무키나 누르세요!");
            Console.ReadKey();
        }
        static void Main(string[] args)
        {
            Story();

            bool isRunning = true;

            while(isRunning)
            {
                Console.Clear();

                Console.WriteLine("========== 아서왕의 전설 ==========");
                Console.WriteLine();
                Console.WriteLine("1. Start!");
                Console.WriteLine();
                Console.WriteLine("2. Exit");

                string input = Console.ReadLine();

                switch(input)
                {
                    case "1":
                       StartGame();
                       break;
                    case "2":
                       Console.WriteLine("게임 종료");
                       isRunning = false;
                       break;
                }
                Console.ReadKey();
            }
        }
        static Monster RandMonster()
        {
            List<Monster> monsters = new List<Monster>()
            {
                new Slime("슬라임", 60, 5),
                new Orc("고블린", 50, 6),
                new Snake("스네이크", 40, 3)
            };
            Random rand = new Random();

            int index = rand.Next(monsters.Count);

            return monsters[index];
        }
        static void StartGame()
        {
            PlayerAtk playAtk = new PlayerAtk("아서", 100, 10, 100);

            Monster monster = RandMonster();

            while (playAtk.Hp > 0)
            {
                Console.Clear();
                Console.WriteLine("======================");
                playAtk.ShowInfo();
                Console.WriteLine("======================");
                Console.WriteLine();
                Console.WriteLine($"어두운 숲에서 {monster.Name}이(가) 튀어나왔다! 체력 : {monster.Hp}");
                Console.WriteLine();
                while (monster.Hp > 0 && playAtk.Hp > 0)
                {
                    Console.WriteLine("1. 공격");
                    Console.WriteLine();
                    Console.WriteLine("2. 회복");

                    string input = Console.ReadLine();

                    if (input == "1")
                    {
                        playAtk.Use();
                        monster.TakeDamage(playAtk.Damage);

                        Console.WriteLine("=========================");

                        monster.Mons();
                        playAtk.TakeDamage(monster.Damage);
                    }
                    if (input == "2")
                    {
                        playAtk.Heal(20);
                        Console.WriteLine("체력을 회복했다!");

                        Console.WriteLine("=========================");

                        monster.Mons();
                        playAtk.TakeDamage(monster.Damage);
                    }
                    if (monster.Hp <= 0)
                    {
                        Console.WriteLine($"{monster.Name}이(가) 쓰러졌다!");

                        monster = RandMonster();

                        break;
                    }
                    Console.WriteLine("=========================");
                    if (playAtk.Hp <= 0)
                    {
                        Console.WriteLine("사망 했습니다,,,,,,");
                    }
                }
            }
        }
    }
}



namespace C__11일차_GM_07_송준빈
{
   abstract class Monster
    {
        public string Name { get; private set; }
        public int Hp { get; private set; }
        public int Damage { get; private set; }

        public Monster(string name, int hp, int damage)
        {
            Name = name;
            Hp = hp;
            Damage = damage;
        }
        public void ShowInfo()
        {
            Console.WriteLine($"{Name} / 체력 : {Hp} / 공격력 : {Damage}");
        }
        public void TakeDamage(int damage)
        {
            Hp -= damage;
            Console.WriteLine($"{Name}이(가) {damage} 데미지를 받았다!");
            Console.WriteLine($"{Name} 남은 체력 : {Hp}");
        }
        public abstract void Mons();
    }
    class Slime : Monster
    {
        public Slime(string name, int hp, int damage) : base(name, hp, damage) { }
        public override void Mons()
        {
            Console.WriteLine($"{Name}의 몸통박치기!");
        }
    }
    class Orc : Monster
    {
        public Orc(string name, int hp, int damage) : base(name, hp, damage) { }
        public override void Mons()
        {
            Console.WriteLine($"{Name}의 할퀴기 공격!");
        }
    }
    class Snake : Monster
    {
        public Snake(string name, int hp, int damage) : base(name, hp, damage) { }
        public override void Mons()
        {
            Console.WriteLine($"{Name}의 휘감기 공격!");
        }
    }
}

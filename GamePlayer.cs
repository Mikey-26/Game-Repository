
namespace C__11일차_GM_07_송준빈
{
    abstract class Player
    {
        public string Name { get; private set; }
        public int Hp { get; private set; }
        public int Damage { get; private set; }
        public int MaxHp { get; private set; }

        public Player(string name, int hp, int damage, int maxHp)
        {
            Name = name;
            Hp = hp;
            Damage = damage;
            MaxHp = maxHp;
        }
        public void ShowInfo()
        {
            Console.WriteLine($"Name : {Name} / Hp : {Hp}");
        }
        public void TakeDamage(int damage)
        {
            Hp -= damage;
            Console.WriteLine($"{Name}가 {damage} 데미지를 받았다!");
            Console.WriteLine($"{Name} 남은 체력 : {Hp}");
        }
        public void Heal(int amount)
        {
            Hp += amount;
            
            if(Hp > MaxHp)
            {
                Hp = MaxHp;
            }
            Console.WriteLine($"{Name}의 기사도 정신!");
        }
        public abstract void Use();
    }
    class PlayerAtk : Player
    {
        public PlayerAtk(string name, int hp, int damage, int maxHp) : base(name, hp, damage, maxHp) { }
        public override void Use()
        {
            Console.WriteLine($"{Name}의 엑스칼리버 공격!");
        }
    }
}

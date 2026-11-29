namespace HW10
{
    //ЗАДАЧА 4
    //public class GameTimer
    //{
    //    private int seconds;
    //    public event Action? TimeUp;
    //    public GameTimer(int seconds)
    //    {
    //        this.seconds = seconds;
    //    }

    //    public void Tick()
    //    {
    //        if (seconds > 0)
    //        {
    //            seconds--;
    //            if (seconds == 0)
    //            {
    //                TimeUp?.Invoke();
    //            }
    //        }
    //    }
    //}
    //internal class Program
    //{
    //    static void Main(string[] args)
    //    {
    //        GameTimer timer = new GameTimer(3);
    //        timer.TimeUp += () => Console.WriteLine("Время вышло!");

    //        timer.Tick();
    //        timer.Tick();
    //        timer.Tick();
    //    }
    //}

    //ЗАДАЧА 5
    //public class Weapon
    //{
    //    public Func<int, int>? DamageModifier;

    //    public int Attack(int baseDamage)
    //    {
    //        if (DamageModifier != null)
    //        {return DamageModifier(baseDamage);}

    //        return baseDamage;
    //    }
    //}

    //class Program
    //{
    //    static void Main()
    //    {
    //        Weapon weapon = new Weapon();

    //        weapon.DamageModifier = dmg => dmg * 2;
    //        Console.WriteLine(weapon.Attack(10));
    //        weapon.DamageModifier = dmg => dmg;
    //        Console.WriteLine(weapon.Attack(10));
    //    }
    //}

    //ЗАДАЧА 6
    //public class Monster
    //{
    //    public string Name;
    //    public int HP;

    //    public event Action<string>? Died;

    //    public Monster(string name, int hp)
    //    {
    //        Name = name;
    //        HP = hp;
    //    }

    //    public void TakeDamage(int damage)
    //    {
    //        if (HP > 0)
    //        {
    //            HP -= damage;

    //            if (HP <= 0)
    //            {HP = 0; Died?.Invoke(Name);}
    //        }
    //    }
    //}

    //class Program
    //{
    //    static void LogDeath(string name)
    //    {
    //        Console.WriteLine($"[Лог] Монстр {name} убит");
    //    }

    //    static void GiveExperience(string name)
    //    {
    //        Console.WriteLine($"[Опыт] +50 за {name}");
    //    }

    //    static void Main()
    //    {
    //        Monster monster = new Monster("Гоблин", 30);

    //        monster.Died += LogDeath;
    //        monster.Died += GiveExperience;

    //        monster.TakeDamage(15);
    //        monster.TakeDamage(20);
    //    }
    //}
}
namespace X_Lab_HW5;

class Program
{
    static void Main(string[] args)
    {

        IDamageable<Gost> gost1 = new AttackMonster();
        gost1.TakeDamage(new Gost());
    }
}

public interface IDamageable<in T>
{
    public void TakeDamage(T monster);
}

public class AttackMonster : IDamageable<Monster>
{
    public void TakeDamage(Monster monster)
    {
        Monster.Health -= 20;
        
        Console.WriteLine("Attack Monster have " + Monster.Health + " health");
    }
}

public class Monster
{
    private static int _health = 100;
    
    public static int Health {  get => _health; set => _health = value; }
}

public class Gost : Monster
{
    
}


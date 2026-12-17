using System.Security.Cryptography;

abstract class GameObject
{
    public string Name { get; } 
    public int Health { get; protected set;} = 100;
    private int y = 0;
    private int x = 0;
    
    public abstract void Update();

    public GameObject(string name)
    {
        Name = name;
    }
    public void TakeDamage(int amount)
    {
        if (amount < 0) 
        {
            Console.WriteLine("Damage cannot be negative");
            return;
        }
        Health -= amount;
        if (Health < 0) Health = 0; 
    }
    public void Heal(int amount)
    {
        if (amount > 100) 
        {
            Console.WriteLine("Heal cannot be negative");
            return;
        }
        Health += amount;
        if (Health > 100) Health = 100;
    }


    public (int, int) Position()
    {
        return (x, y);
    }
    public void MoveTo(int newX, int newY)
    {
        x = newX;
        y = newY;
    }

    
}

class Asteroid : GameObject
{
    public Asteroid(string name) : base(name) {}
    public override void Update()
    {
        Console.WriteLine("Updating " + Name);
    }
}

class Program
{
    static void Main(string[] args)
    {
        Asteroid asteroid = new ("Rock");
        asteroid.Update();

        asteroid.TakeDamage(50);
        Console.WriteLine(asteroid.Health);
        asteroid.Heal(-50);
        Console.WriteLine(asteroid.Health);
    }
}
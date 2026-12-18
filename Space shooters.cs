using System.Drawing;
using System.Reflection;
using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography;

//    2 - Interfaces that control the weapons on the Playership
interface IComponent
{
    void Update();
}
interface IWeapons : IComponent
{
    void Fire();
    
}
class Laser : IWeapons
{
    public void Update()
    {
        Fire();
    }
    public void Fire()
    {
        Console.WriteLine("Laser fires a beam");
    }
}
class Missile : IWeapons
{
    public void Update()
    {
        Fire();
    }
    public void Fire()
    {
        Console.WriteLine("Missile launched");
    }

}
abstract class GameObject
{
    public string Name { get; }
    public int Health { get; protected set;} = 100;
    private int y = 0;
    private int x = 0;
    private List<IComponent> components = new();

    public abstract void Update();

    public GameObject(string name)
    {
        Name = name;
    }

    public void AddComponenttype(IComponent component)
    {
        components.Add(component);
    }
    protected void UpdateComponent()
    {
        foreach (IComponent component in components)
        {
            component.Update();
        }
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
        if (amount < 0)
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

//Typer af GameObject - step-3
abstract class Player : GameObject
{
    public int score {get; private set; } = 0;
    public Player(string name) : base(name) {}

    public void AddScore(int points)
    {
        if (points < 0) return;
        score += points;
    }
}
abstract class Enemy : GameObject
{
    public int Damage {get; }

    public Enemy(string name, int damage) : base(name)
    {
        Damage = damage;
    }
}
abstract class Collectible : GameObject
{
    public Collectible(string name) : base(name)
    {
        
    }
}

//Typer af GameObject step-4
class PlayerShip : Player
{
    public PlayerShip(string name) : base(name)
    {
        AddComponenttype(new Laser());
        AddComponenttype(new Missile());
    }
    public override void Update()
    {
        Console.WriteLine("Updating " + Name);
        Console.WriteLine(Name + " waits for input");
        UpdateComponent();
    }
    
}
class EnemyUfo : Enemy
{
    public EnemyUfo(string name) : base(name, 20) { }
    public override void Update()
    {
        Console.WriteLine("Updating " + Name);
        Console.WriteLine(Name + " hunts the player");
    }
}
class PowerUp : Collectible
{
    public PowerUp(string name) : base(name) { }
    public override void Update()
    {
        Console.WriteLine("Updating " + Name);
        Console.WriteLine(Name + " glows");
    }
}
class Game
{
    private List<GameObject> objects = new();

    public void Add(GameObject obj)
    {
        objects.Add(obj);
    }
    public void UpdateAll()
    {
        foreach (GameObject obj in objects)
        {
            obj.Update();
        }
    }

}
class Program
{
    static void Main()
    {
        Game game = new Game();
        PlayerShip ship = new PlayerShip("Hero");
        EnemyUfo ufo = new EnemyUfo("Ufo");
        PowerUp power = new PowerUp("Shield");
        
        game.Add(ship);
        game.Add(ufo);
        game.Add(power);

        game.UpdateAll();

        // asteroid.TakeDamage(50);
        // Console.WriteLine(asteroid.Health);
        // asteroid.Heal(-50);
        // Console.WriteLine(asteroid.Health);
        // asteroid.MoveTo(5, 10);
    }
}
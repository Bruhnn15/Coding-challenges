abstract class GameObject
{
    public abstract void Update();
    public string name;
}

class Asteroid : GameObject
{
    public override void Update()
    {
        Console.WriteLine($"Updating Asteroid {name} ");
    }
}
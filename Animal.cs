using System;

namespace day_4;

public abstract class Animal
{
    public string Name { get; set; } = "";

    public void SetName(string name)
    {
        Name = name;
    }

    public string GetName()
    {
        return Name;
    }

    public abstract void Eat();

}

public class Dog:Animal
{
    public override void Eat()
    {
        System.Console.WriteLine("Eating");
    }

}
using System;

namespace day_4;

public abstract class Character
{
    public string Name { get; set; }
    public int Health { get; set; }
    public int Damage { get; set; }

    public Character(string name, int health, int damage)
    {
        Name = name;
        Health = health;
        Damage = damage;
    }
    public abstract void Attack(Character target);

    public virtual void Defend(int damage)
    {
        Health -= damage;
    }

    public bool IsAlive()
    {
        if (Health > 0)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

}

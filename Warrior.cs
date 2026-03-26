using System;

namespace day_4;

public class Warrior : Character
{
    public Warrior(string name, int health, int damage) : base(name, health, damage)
    {
    }
    public override void Attack(Character target)
    {
        target.Defend(Damage);
    }
}

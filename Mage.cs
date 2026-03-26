using System;

namespace day_4;

public class Mage : Character
{
    public Mage(string name, int health, int damage) : base(name, health, damage)
    {
    }
    public override void Attack(Character target)
    {
        target.Defend(Damage);
    }
    
}

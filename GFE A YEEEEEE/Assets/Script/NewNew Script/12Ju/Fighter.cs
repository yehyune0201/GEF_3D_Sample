using System.Threading;
using UnityEngine;

public class Fighter
{
    public string name;
    public int hp;
    public int attack;
    public int defense;

    public Fighter(string name, int hp, int attack, int defense)
    {
        this.name = name;
        this.hp = hp;
        this.attack = attack;
        this.defense = defense;
    }
    public int GetDamageTo(Fighter target)
    {
        return this.attack - target.defense;
    }

    public void TakeDamage(int damage)
    {
        this.hp -= damage;

        if (this.hp < 0)
        {
            this.hp = 0;
        }
    }

    public bool IsDead()
    {
        return this.hp <= 0; 
    }
}



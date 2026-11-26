using UnityEngine;

public class Battle : MonoBehaviour
{
    public int heroHp = 100;
    public int heroAttack = 30;
    public int heroDefense = 10;
    public int monsterHp = 80;
    public int monsterAttack = 25;
    public int monsterDefense = 5;

    void Attack(int turn, Fighter attacker, Fighter target)
    {
        target.TakeDamage(attacker.attack);
        Debug.Log(target.name + " 체력 " + target.hp);
    }

    [ContextMenu("전투")]
    void StartBattle()
    {
        Fighter hero = new Fighter("용사", 100, 30, 10);
        Fighter slime = new Fighter("슬라임", 80, 25, 5);
    }

}

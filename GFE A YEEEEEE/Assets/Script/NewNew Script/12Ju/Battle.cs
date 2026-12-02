using UnityEngine;

public class Battle : MonoBehaviour
{
    public int heroHp = 100;
    public int heroAttack = 30;
    public int heroDefense = 10;
    public int monsterHp = 80;
    public int monsterAttack = 25;
    public int monsterDefense = 5;

    int turn = 0;
    void Attack(int turn, Fighter attacker, Fighter target)
    {
        target.TakeDamage(attacker.attack);
      
    }
    
    [ContextMenu("전투")]
    void StartBattle()
    {

        Fighter hero = new Fighter("용사", heroHp, heroAttack, heroDefense);
        Fighter slime = new Fighter("슬라임", monsterHp, monsterAttack, monsterDefense);

        int turn = 0;

        while (hero.hp > 0 && slime.hp > 0)
        {
            turn++;
            Attack(turn, hero, slime);
            if (slime.hp <= 0)
            {
                Debug.Log("용사 승리 (" + turn + " 턴)");
                break;
            }
            Debug.Log(turn + " 턴 " + "용사의 공격 " + hero.attack + " , 슬라임 체력 " + slime.hp);

            Attack(turn, slime, hero);
            if (hero.hp <= 0)
            {
                Debug.Log("슬라임 승리 (" + turn + "턴)");
                break;
            }
            Debug.Log(turn + " 턴 " + "슬라임의 공격 " + slime.attack + ", 용사 체력 " + hero.hp);
        }

    }

}

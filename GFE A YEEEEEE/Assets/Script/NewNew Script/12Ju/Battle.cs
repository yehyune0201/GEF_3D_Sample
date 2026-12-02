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
        int damage = attacker.GetDamageTo(target);
        target.TakeDamage(damage);
    }

    [ContextMenu("전투")]
    void StartBattle()
    {
        Fighter hero = new Fighter("용사", heroHp, heroAttack, heroDefense);
        Fighter slime = new Fighter("슬라임", monsterHp, monsterAttack, monsterDefense);

        int turn = 0;

        while (!hero.IsDead() && !slime.IsDead())
        {
            turn++;

            Attack(turn, hero, slime); 
            Debug.Log(turn + " 턴: " + "용사의 공격 " + hero.GetDamageTo(slime) + " , 슬라임 체력 " + slime.hp);
            
            if (slime.IsDead())
            {
                Debug.Log("용사 승리 (" + turn + " 턴)");
                break;
            }
            

            Attack(turn, slime, hero); 
            Debug.Log(turn + " 턴: " + "슬라임의 공격 " + slime.GetDamageTo(hero) + ", 용사 체력 " + hero.hp); 
            if (hero.IsDead())
            {
                Debug.Log("슬라임 승리 (" + turn + "턴)");
                break;
            }
            // 디버그 로그가 밑에 있으면 체력 0 때 브레이크가 먼저 실행되어 먹히는 듯 하다.
        }
    }
}


using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using EnemySpace;
using TimeTableSpace;

/// <summary>
/// 적 제어 클래스.<br/>
/// 사실상 적 데이터를 관리하는 기능만 존재한다. Enemy 클래스와 기능이 겹친다는 문제가 존재한다.<br/>
/// </summary>
public class EnemyController : MonoBehaviour
{
    public int ID_;//0슬라임
    public AudioClip audioClip;//적에게 할당된 ost
    Enemy enemy;
    EnemyCreator enemyCreator;

    void Awake() {

        enemyCreator = new EnemyCreator();
        enemy = enemyCreator.Create(ID_);
    }



    public TimeTable GetTimeTable() //타임 테이블 불러오기
    {
        return enemy.LoadTimeTable();
    }
    public void TakeDamage(int Damage) //적에게 데미지 적용
    {
        enemy.CurrentHP += Damage;
    }
    public (int, int) GetFullnCurrentHP()//체력 비율 계산을 위한 최대체력, 현재체력 반환 함수.
    {
        return (enemy.FullHP, enemy.CurrentHP);
    }
    public bool IsDead()//적 사망 확인
    {
        return enemy.CurrentHP <= 0;
    }
    public List<Element> GetElement() //몬스터 속성 반환
    {
        return enemy.EnemyElementList;
    }
    public bool IsBoss() //보스 여부 반환
    {//
        return enemy.enemyType == EnemyType.Boss;
    }

}

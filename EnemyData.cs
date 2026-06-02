using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TimeTableSpace;
using UnityEngine;

namespace EnemySpace
{
    /// <summary>
    /// 적 데이터를 저장하는 클래스
    /// 여러 종류의 적을 구현하기 위해 추상 클래스를 사용했다.
    /// </summary>
    public abstract class Enemy {
        public int ID;
        public string name;
        public EnemyType enemyType;//몬스터 종류(보스, 일반)
        public int FullHP;
        public int CurrentHP;
        public List<Element> EnemyElementList;//몬스터 속성 리스트
        public abstract void Animation(EnemyActionType enemyActionType, GameObject enemy);//애니메이션 구현 안됨
        public abstract TimeTable LoadTimeTable();// 노트 타임테이블 객체를 생성해서 반환한다.

        //[TimeTable 설명]
        //노래 정보와 시간 순으로 정렬된 노트(EnemyAction객체) 리스트로 구성된 구조체.
        //이 노트 리스트의 노트들은 노래의 시작부터 끝까지 등장해야할 노트들이다. 

        //[EnemyAction 설명]
        //노트의 데이터 부분이다. 노트의 적절한 타이밍, 종류(공격, 약점), 속성 종류, 데미지 정보를 갖는다.

        //[미완성]
        //한번의 노래 재생이 끝나면 오류가 발생한다. 전투가 노래가 끝난 이후까지 지속되는 상황은 가정하지 않고 개발했다.

        //[개선할점]
        //노트 리스트를 코드로 구현하니까 코드가 너무 길어진다. 
        //개선안 : 외부 데이터파일로 저장



        //[노래에서 노트를 추출한 방식]
        //AI추출 결과가 만족스럽지 않아서, 악보를 숫자로 변환해서 직접 추출했다.
    }


    public enum EnemyType {
        Normal, Boss
    }

    //몬스터 ID로 몬스터를 생성하는 클래스
    public class EnemyCreator {
        public Enemy Create(int ID) {
            switch (ID)
            {
                case 0:
                    return new Slime();
                case 1:
                    return new A();
                case 2:
                    return new Boss();
            }
            return new NoneEnemy();
        }
        //Enemy 추상클래스로 구현한 Slime 몬스터 클래스
        class Slime : Enemy {
            public Slime() {
                ID = 0;
                name = "Slime";
                enemyType = EnemyType.Normal;
                FullHP = 1000;
                CurrentHP = 1000;
                EnemyElementList = new List<Element>();
                EnemyElementList.Add(Element.Water);
            }
            public override void Animation(EnemyActionType enemyActionType, GameObject enemy) { }
            public override TimeTable LoadTimeTable()
            { 
                
                TimeTable timeTable = new TimeTable();
                timeTable.musicName = "Ghost Fight";
                timeTable.bpm = 112.5f;
                timeTable.fever = 60 * 60 / timeTable.bpm / 2;
                timeTable.notes = new List<EnemyAction>{//노트 리스트. 노래의 시작부터 끝
                    new EnemyAction{ Time = 20, enemyActionType = EnemyActionType.Attack, element = Element.Water, Damage = 10 },
new EnemyAction{ Time = 36, enemyActionType = EnemyActionType.Attack, element = Element.Water, Damage = 10 },
new EnemyAction{ Time = 52, enemyActionType = EnemyActionType.Attack, element = Element.Water, Damage = 10 },
new EnemyAction{ Time = 68, enemyActionType = EnemyActionType.Attack, element = Element.Water, Damage = 10 },
new EnemyAction{ Time = 84, enemyActionType = EnemyActionType.Attack, element = Element.Water, Damage = 10 },
new EnemyAction{ Time = 100, enemyActionType = EnemyActionType.Attack, element = Element.Water, Damage = 10 },
new EnemyAction{ Time = 108, enemyActionType = EnemyActionType.Attack, element = Element.Water, Damage = 10 },
//노트 300개를 생략했다.
                };
                return timeTable;
            }

        }

        class A : Enemy
        {
            public A()
            {
                ID = 1;
                name = "A";
                enemyType = EnemyType.Normal;
                FullHP = 1000;
                CurrentHP = 1000;
                EnemyElementList = new List<Element>();
                EnemyElementList.Add(Element.Grass);
            }
            public override void Animation(EnemyActionType enemyActionType, GameObject enemy) { }
            public override TimeTable LoadTimeTable()
            {
                

                TimeTable timeTable = new TimeTable();
                timeTable.musicName = "Finale";
                timeTable.bpm = 190;
                timeTable.fever = 60 * 60 / timeTable.bpm;
                timeTable.notes = new List<EnemyAction>{
                    new EnemyAction{ Time = 20, enemyActionType = EnemyActionType.Attack, element = Element.Grass, Damage = 10 },
new EnemyAction{ Time = 39, enemyActionType = EnemyActionType.Attack, element = Element.Grass, Damage = 10 },
new EnemyAction{ Time = 48, enemyActionType = EnemyActionType.Attack, element = Element.Grass, Damage = 10 },
new EnemyAction{ Time = 58, enemyActionType = EnemyActionType.Attack, element = Element.Grass, Damage = 10 },
new EnemyAction{ Time = 77, enemyActionType = EnemyActionType.Attack, element = Element.Grass, Damage = 10 },
new EnemyAction{ Time = 96, enemyActionType = EnemyActionType.Attack, element = Element.Grass, Damage = 10 },
new EnemyAction{ Time = 115, enemyActionType = EnemyActionType.Attack, element = Element.Grass, Damage = 10 },
//노트 700개를 생략했다.
                };
                return timeTable;
            }

        }

        class Boss : Enemy
        {
            public Boss()
            {
                ID = 2;
                name = "Boss";
                enemyType = EnemyType.Boss;
                FullHP = 1000;
                CurrentHP = 1000;
                EnemyElementList = new List<Element>();
                EnemyElementList.Add(Element.Fire);
            }
            public override void Animation(EnemyActionType enemyActionType, GameObject enemy) { }
            public override TimeTable LoadTimeTable()
            {
                TimeTable timeTable = new TimeTable();
                timeTable.musicName = "Death by Glamour";
                timeTable.bpm = 148;
                timeTable.fever = 60 * 60 / timeTable.bpm;
                timeTable.notes = new List<EnemyAction>{
                    new EnemyAction{ Time = 20, enemyActionType = EnemyActionType.Attack, element = Element.Fire, Damage = 10 },
new EnemyAction{ Time = 44, enemyActionType = EnemyActionType.Attack, element = Element.Fire, Damage = 10 },
new EnemyAction{ Time = 69, enemyActionType = EnemyActionType.Attack, element = Element.Fire, Damage = 10 },
new EnemyAction{ Time = 87, enemyActionType = EnemyActionType.Attack, element = Element.Fire, Damage = 10 },
new EnemyAction{ Time = 105, enemyActionType = EnemyActionType.Attack, element = Element.Fire, Damage = 10 },
new EnemyAction{ Time = 129, enemyActionType = EnemyActionType.Attack, element = Element.Fire, Damage = 10 },
new EnemyAction{ Time = 142, enemyActionType = EnemyActionType.Attack, element = Element.Fire, Damage = 10 },
//노트 700개를 생략했다.
                };
                return timeTable;
            }
        }

        class NoneEnemy : Enemy
        {
            public NoneEnemy()
            {
                ID = -1;
                name = "NoneEnemy";
                enemyType = EnemyType.Normal;
                LoadTimeTable();
                FullHP = 0;
                CurrentHP = 0;
                EnemyElementList.Add(Element.None);
            }
            public override void Animation(EnemyActionType enemyActionType, GameObject enemy) { }
            public override TimeTable LoadTimeTable() {
                return new TimeTable();
            }
        }
    }


}

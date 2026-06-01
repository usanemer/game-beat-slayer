using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TimeTableSpace
{
    public struct TimeTable
    {
        public string musicName;//음악 이름
        public float bpm;//음악 bpm
        public float fever;//피버때 등장할 노드간 간격. 피버타임엔 노드가 일정간격으로 계속 등장한다.
        public List<EnemyAction> notes;//노트들
    }
    
    public struct EnemyAction {
        public EnemyActionType enemyActionType;//적 행동 종류
        public int Time;//행동 프레임
        public Element element;//타입
        public int Damage;
    }
    //적 행동 패턴 열거형
    public enum EnemyActionType { 
        Attack,     //플레이어가 방어해야하는 공격패턴
        WeakPoint,  //플레이어가 공격해야하는 약점패턴
        None        //더미, 공백을 나타내는 기본값
    }
    //속성 열거형
    public enum Element { 
        Fire, Water, Grass, None
    }
}

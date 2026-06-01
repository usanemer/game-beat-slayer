using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PlayerSpace;
using UnityEngine;

namespace AbilitySpace
{
    /// <summary>
    ///item, ability들은 상황에 따라 효과가 다르다. 
    ///<para>상황 종류<br/>
    ///1. 획득시 : On Equip<br/>
    ///2. 전투 시작시 : Battle Start<br/>
    ///3. 전투 중 : Frame End<br/>
    ///4. 전투 종료시 : Battle End<br/>
    ///
    ///item, ability 클래스엔 4가지 상황 모두에 대한 함수가 존재한다.<br/>
    ///그리고 필요한 함수만 내용을 작성한다.</para>
    /// </summary>
    public abstract class Ability
    {
        public int ID;
        public string name;
        public string discription;

        abstract public void OnEquip(ref Status status);
        abstract public void BattleStart(ref Status status);
        abstract public void FrameEnd(ref Status status);
        abstract public void BattleEnd(ref Status status);
    }
    /// <summary>
    /// 특성 ID를 이용해서 특성 객체를 생성하는 클래스
    /// </summary>
    public class AbilityCreator
    {
        /// <summary>
        /// 특성 ID를 이용해서 특성 객체를 생성하는 함수
        /// </summary>
        public Ability AbilityCreate(int ID)
        {
            Debug.Log("[Ability.cs/AbilityCreator.AbilityCreate] create ability");
            switch (ID)
            {
                case 0: return new Stronger();
            }
            return new NoneAbility();

        }
        /// <summary>
        /// Stronger 특성 클래스. 얻자마자 효과가 발현되는 특성이다. 그래서 OnEquip 메소드만 구현한 상태다.
        /// </summary>
        class Stronger : Ability
        {
            public Stronger()
            {
                ID = 0;
                name = "강해짐";
                discription = "공격력 10 증가";
                Debug.Log("[Ability.cs/Stronger.Stronger] stronger ability");
            }

            public override void OnEquip(ref Status status)
            {
                status.originalAttackDamage += 10;
            }
            public override void BattleStart(ref Status status) { }
            public override void FrameEnd(ref Status status) { }
            public override void BattleEnd(ref Status status) { }
        }
        class NoneAbility : Ability
        {
            public NoneAbility()
            {
                ID = -1;
                name = "None";
                discription = "None";
            }

            public override void OnEquip(ref Status status) { }
            public override void BattleStart(ref Status status) { }
            public override void FrameEnd(ref Status status) { }
            public override void BattleEnd(ref Status status) { }
        }
    }
}

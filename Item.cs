using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PlayerSpace;

namespace ItemSpace
{

    /// <summary>
    /// 아이템 클래스. 모든 아이템을 구현하기 위해 추상메소드를 사용했다.<br/>
    /// 아이템 종류(악세사리, 방어구, 무기)는 ID 구간을 이용해 구현한다.<br/>
    /// 
    ///item, ability들은 상황에 따라 효과가 다르다. 
    ///<para>상황 종류<br/>
    ///1. 획득시 : On Equip<br/>
    ///2. 전투 시작시 : Battle Start<br/>
    ///3. 전투 중 : Frame End<br/>
    ///4. 전투 종료시 : Battle End<br/>
    ///item, ability 클래스엔 4가지 상황 모두에 대한 함수가 존재한다.<br/>
    ///그리고 필요한 함수만 내용을 작성한다.</para>
    /// </summary>
    abstract public class Item
    {
        //
        public int ID;//장비 ID
        //아이템 종류별 ID 범위
        //0~9 weaponID
        //10~19 ArmorID
        //20~29 AccessoryID
        public string name;//장비명
        public string discription;//장비 설명
        public ItemClass itemClass;//장비 종류
        public int price;//가격
        abstract public void OnEquip(ref Status status);//장착시 효과
        abstract public void BattleStart(ref Status status);//전투 시작시 효과
        abstract public void FrameEnd(ref Status status);//전투중 효과
        abstract public void BattleEnd(ref Status status);//전투 종료시 효과
    }

    public enum ItemClass
    {
        Weapon, Armor, Accessory
    }
    public class ItemCreator
    {
        /// <summary>
        /// ID로 아이템 생성
        /// </summary>
        public Item ItemCreate(int ID)
        {
            switch (ID)
            {
                case 0: return new BrockenSword();
                case 10: return new BrockenArmor();
                case 20: return new BrockenNecklace();
            }
            return new NoneItem();
        }

        public class BrockenSword : Item
        {

            public BrockenSword()
            {
                ID = 0;//0~9 weaponID
                name = "부러진검";
                discription = "부러진검";
                itemClass = ItemClass.Weapon;
                price = 1;
            }

            public override void BattleStart(ref Status status) { }
            public override void OnEquip(ref Status status)
            {
                status.additionalAttackDamage += 10;
            }
            public override void FrameEnd(ref Status status) { }
            public override void BattleEnd(ref Status status) { }
        }
        public class BrockenArmor : Item
        {
            public BrockenArmor()
            {
                ID = 10;//10~19 ArmorID
                name = "부서진방패";
                discription = "부서진방패";
                itemClass = ItemClass.Armor;
                price = 1;
            }

            public override void BattleStart(ref Status status) { }
            public override void OnEquip(ref Status status)
            {
                status.originalArmor += 10;
            }
            public override void FrameEnd(ref Status status) { }
            public override void BattleEnd(ref Status status) { }
        }
        public class BrockenNecklace : Item
        {
            public BrockenNecklace()
            {
                ID = 20;
                name = "끊어진목걸이";
                discription = "끊어진목걸이";
                itemClass = ItemClass.Accessory;
                price = 1;
            }

            public override void BattleStart(ref Status status) { }
            public override void OnEquip(ref Status status)
            {
                status.originalCrital += 10;
            }
            public override void FrameEnd(ref Status status) { }
            public override void BattleEnd(ref Status status) { }
        }
        public class NoneItem : Item
        {
            public NoneItem()
            {
                ID = -1;//0~9 weaponID
                name = "None";
                discription = "None";
                itemClass = ItemClass.Weapon;
                price = 0;
            }

            public override void BattleStart(ref Status status) { }
            public override void OnEquip(ref Status status) { }
            public override void FrameEnd(ref Status status) { }
            public override void BattleEnd(ref Status status) { }
        }

    }
}
/*기본 폼
class Itemname : Item
{
    public Itemname()
    {
        ID = 0;//0~10 weaponID
        name = "Itemname";
        discription = "Itemname";
        itemClass = ItemClass;
        price = 1;
    }

    public override void BattleStart(ref Status status) { }
    public override void OnEquip(ref Status status) { }
    public override void FrameEnd(ref Status status) { }
    public override void BattleEnd(ref Status status) { }
}*/
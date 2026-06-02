using System;
using System.Collections.Generic;
using AbilitySpace;
using ItemSpace;
using Newtonsoft.Json;//Json
using System.IO;
using UnityEngine;
using TimeTableSpace;


/// <summary>
/// 플레이어 데이터 관련 네임스페이스
/// </summary>
namespace PlayerSpace
{
    /// <summary>
    /// 플레이어 데이터 관리용 클래스. 
    /// <para>[개선점]
    /// 문제: 데이터에 접근하는 모든 접근을 함수로 만들다 보니 코드가 복잡해졌다. 
    /// 재사용성이 줄고, 유지보수가 힘들어졌다.
    /// 개선점: PlayerData를 구조체로 선언하거나, 소수의 메소드를 재사용성이 높게 만들어야한다.</para>
    /// </summary>
    public class PlayerData
    {
        public string Name;
        public Status status;   //플레이어 스탯 구조체

        public List<int> abilitiesID;   //플레이어 소유 아이템 ID리스트
        public List<Ability> abilities; //ID를 이용해 생성한 아이템 객체

        public List<int> itemsID;       //플레이어 소유 아이템 ID리스트
        public List<Item> items;        //ID를 이용해 생성한 아이템 객체

        //ID로 존재하던 item, ability들을 인스턴스화하는 클래스
        ItemCreator itemCreator;
        AbilityCreator abilityCreator;

        string path;
        string playerDataName = "player";


        public void FeverGaugeUP()//피버 게이지 증가
        {
            status.feverGauge += status.amountFeverGain;
        }
        public void FeverGaugeDown(bool isFever)//피버 게이지 감소
        {
            if(isFever)
                status.feverGauge -= status.amountFeverLoss_Fever;
            else
                status.feverGauge -= status.amountFeverLoss_unFever;
        }
        public void FeverGaugeUpperRemove() //피버 게이지 초과분 삭제
        {
            status.feverGauge = status.maximumFeverGauge;
        }

        /// <summary>
        /// 플레이어와 적의 동작에 따라서 데미지를 계산하고 플레이어 행동 구조체에 저장한다. 
        /// </summary>
        public void CalDamage(ref PlayerAction playerAction, EnemyAction enemyAction)//데미지 계산
        {
            switch (playerAction.actionType)//플레이어의 행동에 따라 다르게 계산
            {
                case PlayerActionType.Attack://공격또는 방어일 경우 데미지 계산후 playerAction에 기록
                case PlayerActionType.Block:
                    float cal = 0;//데미지 계산값
                    //상성 계산
                    if (enemyAction.element == Element.Fire)
                    {
                        cal += playerAction.fire * status.fireMult;
                        cal += playerAction.water * status.waterMult * status.waterStrongAdvantage;
                        cal += playerAction.grass * status.grassMult * status.grassWeakAgainst;
                        cal += playerAction.none + status.nonMult;
                    }
                    else if (enemyAction.element == Element.Water)
                    {
                        cal += playerAction.fire * status.fireMult * status.fireWeakAgainst;
                        cal += playerAction.water * status.waterMult;
                        cal += playerAction.grass * status.grassMult * status.grassStrongAdvantage;
                        cal += playerAction.none + status.nonMult;
                    }
                    else if (enemyAction.element == Element.Grass)
                    {
                        cal += playerAction.fire * status.fireMult * status.fireStrongAdvantage;
                        cal += playerAction.water * status.waterMult * status.waterWeakAgainst;
                        cal += playerAction.grass * status.grassMult;
                        cal += playerAction.none + status.nonMult;
                    }
                    else if (enemyAction.element == Element.None)
                    {
                        cal += playerAction.fire * status.fireMult;
                        cal += playerAction.water * status.waterMult;
                        cal += playerAction.grass * status.grassMult;
                        cal += playerAction.none + status.nonMult;
                    }

                    if (playerAction.actionType == PlayerActionType.Attack)//플레이어의 공격
                    {
                        //공격력 계산. (공격력 배수)x(상성 배수)x(기본공격력+추가공격력)
                        cal = cal * (status.originalAttackDamage + status.additionalAttackDamage) * status.multipleAttackDamage;
                        //치명타 계산
                        if (isCritical())
                        {
                            cal *= (status.originalCriticalDamage + status.additionalCriticalDamage) * status.multipleCriticalDamage;
                        }
                        //최종 데미지 저장
                        playerAction.finalDamageEnemy = -(int)cal;//적 체력 변화량
                        //흡혈 계산
                        playerAction.finalDamagePlayer = (int)(cal * (status.originalLifeSteal + status.additionalLifeSteal));//플레이어 체력 변화량
                        Debug.Log("player finalDamage : " + playerAction.finalDamagePlayer);
                        Debug.Log("enemy finalDamage : " + playerAction.finalDamageEnemy);
                    }
                    else if(playerAction.actionType == PlayerActionType.Block) //플레이어 방어. 피해 계산 방법은 공격피해에서 방어력을 뺀다.
                    {
                        //플레이어 방어 계산
                        cal = cal * (status.originalArmor + status.originalArmor) * status.multipleArmor;
                        //적 공격피해에서 플레이어 방어량을 뺀다.
                        cal = cal - enemyAction.Damage;
                        
                        if (cal < 0)//적 공격 피해가 남아있다면 기록한다.
                        {
                            playerAction.finalDamagePlayer = (int)cal;
                        }
                        else
                            playerAction.finalDamagePlayer = 0;//적 공격 피해가 남아있지 않다면 받은 피해량을 0으로 설정한다.
                        playerAction.finalDamageEnemy = 0;


                    }

                    break;
                case PlayerActionType.Idle://플레이어가 아무 행동도 하지 않은 상황
                    playerAction.finalDamagePlayer = - enemyAction.Damage;
                    playerAction.finalDamageEnemy = 0;
                    break;
                case PlayerActionType.None://플레이어가 아무 행동도 하지 않고 적도 아무 행동도 하지 않은 상황
                    playerAction.finalDamageEnemy = 0;
                    playerAction.finalDamagePlayer = 0;
                    break;
                    
            }
        }
        /// <summary>
        /// 계산한 데미지를 실제 플레이어 스탯에 반영한다.
        /// </summary>
        public void TakeDamage(int damage) {
            status.currentHP += damage;
            Debug.Log("[PlayerData/TakeDamage] Left HP : " + status.currentHP.ToString());
        }
        
        /// <returns>플레이서 스탯을 반환한다.</returns>
        public Status GetStatus() { return status; }


        /// <summary>
        /// 플레이어 데이터를 저장소에 저장
        /// </summary>
        public void SaveData()
        {
            Debug.Log("[Player.cs]player data save start");
            string jsonData;
            path = Application.persistentDataPath + "/";
            PlayerSaveData saveData = new PlayerSaveData();
            saveData.Name = Name;
            saveData.status = status;
            saveData.abilitiesID = abilitiesID;
            saveData.itemsID = itemsID;
            jsonData = JsonConvert.SerializeObject(saveData, Formatting.Indented);
            Debug.Log(jsonData);
            File.WriteAllText(path + playerDataName, jsonData);
            Debug.Log("[Player.cs]player data save End");
        }
        /// <summary>
        /// 플레이어 데이터 로드
        /// </summary>
        public void LoadData()
        {
            path = Application.persistentDataPath + "/";
            string jsonData;
            jsonData = File.ReadAllText(path + playerDataName);
            PlayerSaveData loadData = JsonConvert.DeserializeObject<PlayerSaveData>(jsonData);
            Name = loadData.Name;
            status = loadData.status;
            abilitiesID = loadData.abilitiesID;//
            itemsID = loadData.itemsID;
            CreateAbility();
            CreateItem();

            Debug.Log("[Player.cs/LoadData]player data load");
        }
        /// <summary>
        /// 특성 ID를 이용해 특성 객체를 생성한다.
        /// </summary>
        public void CreateAbility()
        {
            abilities = new List<Ability>();
            if (abilitiesID.Count > 0)
                foreach (int abilityID in abilitiesID)
                {
                    abilities.Add(abilityCreator.AbilityCreate(abilityID));
                }

            Debug.Log("[Player.cs/CreateAbility]create ability");
        }
        /// <summary>
        /// 아이템 ID를 이용해 특성 객체를 생성한다.
        /// </summary>
        public void CreateItem()
        {
            items = new List<Item>();
            if (itemsID.Count > 0)
                foreach (int itemID in itemsID)
                {
                    items.Add(itemCreator.ItemCreate(itemID));
                }
            Debug.Log("[Player.cs/CreateItem]create item");
        }



        //item, ability들은 상황에 따라 효과가 다르다. 
        //상황 종류
        //1. 획득시 : On Equip
        //2. 전투 시작시 : Battle Start
        //3. 전투 중 : Frame End
        //4. 전투 종료시 : Battle End
        //
        //item, ability 클래스엔 4가지 상황 모두에 대한 함수가 존재한다.

        /// <summary>
        /// 아이템, 특성의 장착시 효과 발생
        /// </summary>
        public void OnEquip()
        {
            if (abilities.Count != 0)
                foreach (Ability ability in abilities)
                {
                    ability.OnEquip(ref status);
                }
            if (items.Count != 0)
                foreach (Item item in items)
                {
                    item.OnEquip(ref status);
                }
        }
        /// <summary>
        /// 아이템, 특성의 전투 시작시 효과 발생
        /// </summary>
        public void BattleStart()
        {
            if (abilities.Count != 0)
                foreach (Ability ability in abilities)
                {
                    ability.BattleStart(ref status);
                }
            if (items.Count != 0)
                foreach (Item item in items)
                {
                    item.BattleStart(ref status);
                }
        }
        /// <summary>
        /// 아이템, 특성의 전투 중 효과 발생
        /// </summary>
        public void FrameEnd()
        {
            if (abilities.Count != 0)
                foreach (Ability ability in abilities)
                {
                    ability.FrameEnd(ref status);
                }
            if (items.Count != 0)
                foreach (Item item in items)
                {
                    item.FrameEnd(ref status);
                }
        }
        /// <summary>
        /// 아이템, 특성의 전투 종료시 효과 발생
        /// </summary>
        public void BattleEnd()
        {
            if (abilities.Count != 0)
                foreach (Ability ability in abilities)
                {
                    ability.BattleEnd(ref status);
                }
            if (items.Count != 0)
                foreach (Item item in items)
                {
                    item.BattleEnd(ref status);
                }
        }
        //-------------------------------------------------------------------------------
        /// <summary>
        /// 치명타 발생 여부 반환
        /// </summary>
        bool isCritical() {
            return (status.originalCrital + status.additionalCritical) * 100 < UnityEngine.Random.Range(0, 100);
        }
    }

    /// <summary>
    /// 플레이어 행동의 타이밍 종류
    /// </summary>
    public enum Timing
    {
        Perfect,
        Good,
        Bad, //입력실수 (빠른 입력/잘못된 입력)
        Miss,//노트가 아예 없는상황에서 입력
        None //플레이어 동작 안함.
    }
    /// <summary>
    /// 플레이어 스탯 구조체
    /// </summary>
    public struct Status
    {
        //체력
        public int maxHP;//최대체력
        public int currentHP;//현재 체력
        public int originalHP;//기본 체력
        public int additionalHP;//추가체력
        public float multipleHP;//체력 배수(1이 100퍼. 기본이 1)
        //공격력
        public int originalAttackDamage;//기본 공격력
        public int additionalAttackDamage;//추가공격력
        public float multipleAttackDamage;//공격력 배수
        //방어력
        public int originalArmor;//기본방어력
        public int additionalArmor;//추가방어력
        public float multipleArmor;//방어력 배수
        //치명타확률
        public float originalCrital;//기본 치명타 확률(1이 100퍼 기본은 0)
        public float additionalCritical;//추가 치명타 확률(1이 100퍼)
        //치명타 데미지
        public float originalCriticalDamage;//기본 치명타 데미지(1이 100퍼 기본 2)
        public float additionalCriticalDamage;//추가 치명타 데미지
        public float multipleCriticalDamage;//치명타 데미지 배수
        //흡혈
        public int originalLifeSteal;//기본 흡혈(1이 100퍼 기본 0)
        public int additionalLifeSteal;//추가 흡혈
        //속성
        public float fireChance;//불속성 등장확률(1이 100프로 기본 1)
        public float waterChance;//물속성 등장 확률
        public float grassChance;//풀속성 등장 확률
        public float nonChance;//무속성 등장확률
        public float multipleFireChance;//불속성 등장확률 배수(1이 100프로 기본 1)
        public float multipleWaterChance;//물속성 등장확률 배수
        public float multipleGrassChance;//풀속성 등장확률 배수
        public float multipleNonChance;//무속성 등장확률 배수
        public float fireStrongAdvantage;//불속성 상성 우위일때 배수. (1이 100퍼 기본 2)
        public float waterStrongAdvantage;//물속성 상성 우위일때 배수. (1이 100퍼 기본 2)
        public float grassStrongAdvantage;//풀속성 상성 우위일때 배수. (1이 100퍼 기본 2)
        public float fireWeakAgainst;//상성 악세일때 배수. 불(1이 100퍼 기본 0.5
        public float waterWeakAgainst;//상성 악세일때 배수. 물(1이 100퍼 기본 0.5
        public float grassWeakAgainst;//상성 악세일때 배수. 풀(1이 100퍼 기본 0.5
        public float fireMult;//불속성 배수
        public float waterMult;//물속성 배수
        public float grassMult;//풀속성 배수
        public float nonMult;//무속성 배수
        //타이밍 
        public int perfectRange;//perfect인정 범위(단위 프레임
        public int goodRange;//good인정 범위(단위 프레임
        public int badRange;//bad인정 범위(단위 프레임
        //피버
        public int maximumFeverGauge;//최대 피버 게이지
        public int feverGauge;//피버게이지
        public int amountFeverGain;//피버 증가량
        public int amountFeverLoss_unFever;//피버상태 아닐때 피버 감소량
        public int amountFeverLoss_Fever;//피버상태일때 피버 감소량
        //골드
        public int Gold;
        public int multipleGold;//골드 획득량 배수
        //포션
        public int potionNum;//포션 수
        public int potionHeal;//포션 힐량

    }
    /// <summary>
    /// 플레이어의 한 행동에 대한 정보들을 객체로 관리한다.
    /// </summary>
    public struct PlayerAction
    {
        public bool isPlayerAction;
        public int fire;
        public int water;
        public int grass;
        public int none;
        public PlayerActionType actionType;//행동 타입
        public Timing timing;//타이밍
        public int Time;//플레이어 행동 발생 시간
        public int finalDamagePlayer;//최종 플레이어가 입는 데미지
        public int finalDamageEnemy;//최종 적이 입는 데미지
        public bool isCritical;
        public bool isRow;//회전시킨 부분이 행인가?
        public bool isUP;//어떤 방향으로 회전했는가?
        public int RCNum;//몇번째 행/열
    }
    /// <summary>
    /// 플레이어 행동 열거형<br/>
    /// Attack, Block, Idle, None
    /// </summary>


    public enum PlayerActionType
    {
        Attack, Block, Idle, None
    }
    //저장소에 저장할 플레이어 데이터
    public struct PlayerSaveData
    {
        public string Name;
        public Status status;
        public List<int> itemsID;
        public List<int> abilitiesID;
    }


}

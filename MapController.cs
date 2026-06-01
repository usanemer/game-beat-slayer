using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using Newtonsoft.Json;
using MapSpace;
using PlayerSpace;


public class MapController : MonoBehaviour
{
    Map map;
    PlayerData playerData;

    void Awake()
    {
        map = new Map();
        playerData = new PlayerData();
    }

    void Start()
    {
        InitPlayerData();     // 플레이어 상태 초기화
        InitOrLoadMap();      // 맵 데이터 로드 or 생성
        StageInfo currentStage = map.LoadCurrentStageData();
        LoadBattleScene(currentStage); // 무조건 BattleScene으로 이동
    }
    /// <summary>
    /// 플레이어 기본 스탯 초기화. 테스트용.
    /// </summary>
    void InitPlayerData()
    {
        playerData.Name = "jongin";
        playerData.status = new Status()
        {
            //체력
            //체력
            maxHP = 100000,
            currentHP = 100000,//현재 체력
            originalHP = 100000,//기본 체력
            additionalHP = 0,//추가체력
            multipleHP = 1,//체력 배수(1이 100퍼. 기본이 1)
                           //공격력
            originalAttackDamage = 10,//기본 공격력
            additionalAttackDamage = 0,//추가공격력
            multipleAttackDamage = 1,//공격력 배수
                                     //방어력
            originalArmor = 10,//기본방어력
            additionalArmor = 0,//추가방어력
            multipleArmor = 1,//방어력 배수
                              //치명타확률
            originalCrital = 0,//기본 치명타 확률(1이 100퍼 기본은 0)
            additionalCritical = 0,//추가 치명타 확률(1이 100퍼)
                                   //치명타 데미지
            originalCriticalDamage = 2,//기본 치명타 데미지(1이 100퍼 기본 2)
            additionalCriticalDamage = 0,//추가 치명타 데미지
            multipleCriticalDamage = 1,//치명타 데미지 배수
                                       //흡혈
            originalLifeSteal = 0,//기본 흡혈(1이 100퍼 기본 0)
            additionalLifeSteal = 0,//추가 흡혈
                                    //속성
            fireChance = 1,//불속성 등장확률(1이 100프로 기본 1)
            waterChance = 1,//물속성 등장 확률
            grassChance = 1,//풀속성 등장 확률
            nonChance = 1,//무속성 등장확률
            multipleFireChance = 1,//불속성 등장확률 배수(1이 100프로 기본 1)
            multipleWaterChance = 1,//물속성 등장확률 배수
            multipleGrassChance = 1,//풀속성 등장확률 배수
            multipleNonChance = 1,//무속성 등장확률 배수
            fireStrongAdvantage = 2,//불속성 상성 우위일때 배수. (1이 100퍼 기본 2)
            waterStrongAdvantage = 2,//물속성 상성 우위일때 배수. (1이 100퍼 기본 2)
            grassStrongAdvantage = 2,//풀속성 상성 우위일때 배수. (1이 100퍼 기본 2)
            fireWeakAgainst = 0.5f,//상성 악세일때 배수. 불(1이 100퍼 기본 0.5
            waterWeakAgainst = 0.5f,//상성 악세일때 배수. 물(1이 100퍼 기본 0.5
            grassWeakAgainst = 0.5f,//상성 악세일때 배수. 풀(1이 100퍼 기본 0.5
            fireMult = 1,//불속성 배수
            waterMult = 1,//물속성 배수
            grassMult = 1,//풀속성 배수
            nonMult = 1,//무속성 배수
                        //타이밍 
            perfectRange = 10,//perfect인정 범위(단위 프레임
            goodRange = 20,//good인정 범위(단위 프레임
            badRange = 30,//bad인정 범위(단위 프레임
                          //피버
            maximumFeverGauge = 10000,//최대 피버 게이지
            feverGauge = 0,//피버게이지
            amountFeverGain = 500,//피버 증가량
            amountFeverLoss_unFever = 6,//피버상태 아닐때 피버 감소량
            amountFeverLoss_Fever = 12,//피버상태일때 피버 감소량
                                       //골드
            Gold = 100,
            multipleGold = 1,//골드 획득량 배수

            potionNum = 3,//포션 수
            potionHeal = 50//포션 힐량
        };

        playerData.abilitiesID = new List<int>();
        playerData.itemsID = new List<int>();
        playerData.SaveData();
    }
    /// <summary>
    /// 저장된 데이터를 로드한다. 저장된 데이터가 없다면 초기화한다.
    /// </summary>
    void InitOrLoadMap()
    {
        string path = Application.persistentDataPath + "/Map";

        if (!File.Exists(path))
        {
            // 초기 스테이지 구성
            List<StageInfo> stages = new List<StageInfo>
            {
                new StageInfo { StageNum = 0, EnemyID = 0, type = StageType.Normal },
                new StageInfo { StageNum = 1, EnemyID = 1, type = StageType.Normal },
                new StageInfo { StageNum = 2, EnemyID = 2, type = StageType.Boss }
            };

            MapData newMap = new MapData
            {
                stageList = stages,
                shopStageNum = 0,
                nextStage = 0
            };

            string json = JsonConvert.SerializeObject(newMap, Formatting.Indented);
            File.WriteAllText(path, json);

            Debug.Log("[MapController] 새 맵 생성 완료");

            map.LoadMapData();
            map.SaveNextStageData();  // nextStage의 정보를 CurrentStage로 저장
        }
        else {

            map.LoadMapData();
            map.SaveMapData();
            map.SaveNextStageData();  // nextStage의 정보를 CurrentStage로 저장
        }

    }
    /// <summary>
    /// 화면전환
    /// </summary>
    void LoadBattleScene(StageInfo stage)
    {
        Debug.Log($"[testScript] 스테이지 {stage.StageNum} ({stage.type}) 로딩 중 → BattleScene으로 이동");
        SceneManager.LoadScene("BattleScene");
    }


}

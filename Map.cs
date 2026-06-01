using System;
using System.Collections.Generic;
using UnityEngine;
using Newtonsoft.Json;//Json
using System.IO;
using UnityEngine.UI;


namespace MapSpace
{
    /// <summary>
    /// 맵 정보를 저장한 클래스. <br/>
    /// <para>[기능]<br/>
    /// - 맵 정보를 저장소에 저장/로드<br/>
    /// - 스테이지 정보 저장/로드</para>
    /// <para>[단어 설명]<br/>
    /// 스테이지 : 한번의 전투를 스테이지라고 부른다.<br/>
    /// 맵 : 플레이어가 순차적으로 거쳐야할 스테이지들의 리스트</para>
    /// </summary>
    class Map
    {
        //원래 스테이지
        List<StageInfo> stageList;//스테이지정보가 순서대로 저장된 리스트
        int stageNum;//현재 스테이지 번호
        //적ID 끝번호. 랜덤으로 적을 생성 쉽게하기 위해 이 방법을 사용했다.
        int enemyIDEnd;
        //보스ID 끝번호. 랜덤으로 보스을 생성 쉽게하기 위해 이 방법을 사용했다.
        int bossIDEnd;
        int bossID;
        
        int shopStageNum;//상점 스테이지 번호
        int nextStage;//다음 스테이지 번호

        //파일명
        string NextStageFileName = "CurrentStage";
        string MapFileName = "Map";

        public void SaveMapData()//맵 데이터 저장
        {
            NextStage();
            string path = Application.persistentDataPath + "/";
            string jsonData;
            MapData mapData = new MapData();
            mapData.nextStage = nextStage;
            mapData.shopStageNum = shopStageNum;
            mapData.stageList = stageList;
            jsonData = JsonConvert.SerializeObject(mapData, Formatting.Indented);
            File.WriteAllText(path + MapFileName, jsonData);
            Debug.Log("[Map.cs/SaveMapData]Save");
        }
        public void LoadMapData()//맵 데이터 로드
        {
            string path = Application.persistentDataPath + "/";
            string jsonData;
            jsonData = File.ReadAllText(path + MapFileName);
            MapData mapData = JsonConvert.DeserializeObject<MapData>(jsonData);
            stageList = mapData.stageList;
            shopStageNum = mapData.shopStageNum;
            nextStage = mapData.nextStage;
            Debug.Log("[Map.cs/LoadMapData]Load");
        }
        public void SaveNextStageData()//다음 스테이지 정보 저장. 맵 화면에서 정해진 다음 스테이지의 정보다.
        {
            string jsonData;
            string path = Application.persistentDataPath + "/";
            Debug.Log("[Map.cs/SaveNextStageData]Save Next Stage   " + nextStage);
            jsonData = JsonConvert.SerializeObject(stageList[nextStage], Formatting.Indented);
            File.WriteAllText(path + NextStageFileName, jsonData);
        }
        public StageInfo LoadCurrentStageData() //현재 스테이지 정보 로드.
        {
            string jsonData;

            string path = Application.persistentDataPath + "/";
            jsonData = File.ReadAllText(path + NextStageFileName);
            StageInfo currentStageData = JsonConvert.DeserializeObject<StageInfo>(jsonData);

            Debug.Log("[Map.cs/LoadCurrentStageData]Load current Stage");
            return currentStageData;
        }
        public void NextStage()//스테이지 번호를 증가시킨다.
        {
            nextStage++;
            Debug.Log("[Map.cs] 다음 스테이지로 진행: " + nextStage);
        }
    }

    
    /// <summary>
    /// 맵 정보중에 저장소에 보관할 내용
    /// </summary>
    struct MapData
    {
        public List<StageInfo> stageList;
        public int shopStageNum;
        public int nextStage;
    }

    /// <summary>
    /// 스테이지 정보
    /// </summary>
    struct StageInfo
    {
        public StageType type;
        public int EnemyID;
        public int StageNum;
    }
    /// <summary>
    /// 스테이지 종류. 일반 전투, 보스전, 상점이 있다.
    /// </summary>
    enum StageType
    {
        Normal,Boss,Shop
    }
}

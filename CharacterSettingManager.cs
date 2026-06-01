using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.IO;
using PlayerSpace;
using UnityEngine.SceneManagement;

/// <summary>
/// 캐릭터 설정 화면 매니저 스크립트. 초기 스탯을 정한다.
/// <para>[기능]<br/>
/// - 스탯 업/다운 버튼 콜백 : 플레이어가 보유한 포인트를 5가지 스탯(공격력, 방어력, 크리티컬, HP, 흡혈)에 분배합니다.<br/>
/// - UI 제어 : 버튼 조작에 따른 실시간 스탯 증감 및 텍스트 갱신<br/>
/// - 완료버튼 콜백 : 변경된 스탯을 JSON으로 저장한 후 맵 씬으로 이동합니다.</para>
/// </summary>


public class CharacterSettingDirector : MonoBehaviour
{
    public PlayerData player;  // 플레이어 객체
    public Button startButton; // 시작 버튼
    
    public List<GameObject> statusTextList;        // Attack, Block, Critical, HP, LifeSteal
    public int maximumPoint = 8; // 올릴 수 있는 최대 스탯
    public int currentPoint = 0; // 현재 홀린 스탯 수
    public List<int> statusList = new List<int>(); // 스탯을 정수 배열로 구현했다.

    public enum StatusType// 스탯 종류는 열거형
    {
        Attack,      // 0
        Block,       // 1
        Critical,    // 2
        HP,          // 3
        LifeSteal    // 4
    }

    void Start()
    {
        statusList = new List<int>(new int[System.Enum.GetValues(typeof(StatusType)).Length]);
        player = new PlayerData();
        startButton.onClick.AddListener(OnStartClicked);

        for (int i = 0; i < statusTextList.Count; i++)
            statusTextList[i].GetComponent<Text>().text = "0";

        currentPoint = 0;
    }

    public void StatusUp(int type)//스텟 증가
    {
        // type 파라미터로 UI 버튼에서 StatusType을 int로 넘기면 됨
        if (currentPoint >= maximumPoint) return;

        statusList[type]++;
        statusTextList[type].GetComponent<Text>().text = statusList[type].ToString();
        currentPoint++;
    }

    public void StatusDown(int type)//스탯 감소
    {
        if (statusList[type] > 0 && currentPoint > 0)
        {
            statusList[type]--;
            statusTextList[type].GetComponent<Text>().text = statusList[type].ToString();
            currentPoint--;
        }
    }

    void OnStartClicked()//시작하기 버튼 콜백함수. MapScene으로 이동한다.
    {
        Debug.Log("[MainMenu] 시작하기 클릭됨 → Map 씬으로 이동");
        SceneManager.LoadScene("MapScene");
    }

    public void Complete()//완료버튼 콜백함수. 변경된 스탯을 적용한다.
    {
        // 분배된 스탯을 PlayerData.Status 구조체에 할당
        // 순서: Attack, Block, Critical, HP, LifeSteal
        player.status.originalAttackDamage = statusList[0];    // Attack
        player.status.originalArmor = statusList[1];    // Block
        player.status.originalCrital = statusList[2];    // Critical (float, int→float 자동 캐스팅)
        player.status.originalHP = statusList[3];    // HP
        player.status.originalLifeSteal = statusList[4];    // LifeSteal

        // 추가로 최대체력(currentHP, maxHP)도 같이 세팅. 처음엔 현재체력과 최대체력이 동일하다.
        player.status.maxHP = statusList[3];
        player.status.currentHP = statusList[3];

        // 데이터 저장 (Newtonsoft.Json 활용)
        string path = Application.persistentDataPath + "/PlayerData.json";
        string json = Newtonsoft.Json.JsonConvert.SerializeObject(player, Newtonsoft.Json.Formatting.Indented);
        File.WriteAllText(path, json);

        // MapScene으로 이동
        UnityEngine.SceneManagement.SceneManager.LoadScene("MapScene");
    }
}

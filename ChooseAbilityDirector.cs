using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.IO;
using AbilitySpace; // Ability/AbilityCreator
using PlayerSpace;  // PlayerData, Status 등

/// <summary>
/// 특성 선택 화면 매니저 스크립트. 전투가 끝난 후 플레이어가 3개의 특성중 하나를 선택하는 화면이다.
/// <para>[기능]<br/>
/// - 화면 시작시 특성 이미지가 그려진(미구현) 버튼 3개를 화면에 띄운다. <br/>
///      조건 : 3개에는 중복되거나, 이미 보유한 특성은 포함되지 않는다.<br/>
/// - 선택된 특성은 플레이어의 특성 ID 리스트에 추가된다. 그리고 맵 화면으로 전환된다.</para>
/// *미구현상태*
/// </summary>

public class ChooseAbilityDirector : MonoBehaviour
{
    public PlayerData player;       // 플레이어 데이터
    public List<GameObject> AbilityChooseButtonList;        // 3개 특성 선택 버튼
    
    private List<int> AbilityIDList = new List<int>();      // 3개 특성 후보 ID
    private List<Ability> AbilityList = new List<Ability>();// 3개 특성 인스턴스
    
    public int AbilityIDStart = 0;  // 특성ID 범위 (AbilityCreator에 따라 수정)
    public int AbilityIDEnd = 0;    // 현재 0번(강해짐)만 구현

    void Start()
    {
        // 1. 플레이어 데이터 로드
        string path = Application.persistentDataPath + "/PlayerData.json";
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            player = JsonUtility.FromJson<PlayerData>(json);
        }
        else
        {
            player = new PlayerData();
        }

        AbilityIDList.Clear();
        AbilityList.Clear();

        // 2. 특성 후보 ID 3개 선정(중복/이미 보유 방지)
        // 만약 특성 1개만 있으면 그냥 3개 전부 0번으로 넣어도 됨.(테스트 상황)
        while (AbilityIDList.Count < 3)
        {
            int randID = Random.Range(AbilityIDStart, AbilityIDEnd + 1);//
            if (!player.abilitiesID.Contains(randID) && !AbilityIDList.Contains(randID))
            {
                AbilityIDList.Add(randID);
                var ability = new AbilityCreator().AbilityCreate(randID);
                AbilityList.Add(ability);
            }
        }

        // 3. 버튼 UI에 특성 정보 할당
        for (int i = 0; i < AbilityChooseButtonList.Count; i++)
        {
            var btn = AbilityChooseButtonList[i];
            var ability = AbilityList[i];

            btn.transform.Find("NameText").GetComponent<Text>().text = ability.name;
            btn.transform.Find("DescText").GetComponent<Text>().text = ability.discription;
            // btn.transform.Find("IconImage").GetComponent<Image>().sprite = ...;

            int idx = i; // 캡처
            btn.GetComponent<Button>().onClick.RemoveAllListeners();
            btn.GetComponent<Button>().onClick.AddListener(() => AbilitySelectButtonCallBack(idx));
        }
    }

    /// <summary>
    /// 특성 선택 콜백함수<br/>
    /// 특성 인덱스에 해당하는 특성을 플레이어에 추가한다.<br/>
    /// 추가한 특성에"획득시"(OnEquip) 발현되는 효과가 있다면 발현시킨다.
    /// </summary>
    public void AbilitySelectButtonCallBack(int index)
    {
        Debug.Log("---------------------------------------------------");
        int abilityID = AbilityIDList[index];
        Ability selectedAbility = AbilityList[index];

        // 1. 특성을 player에 추가(데이터와 인스턴스)
        if (player.abilitiesID == null) player.abilitiesID = new List<int>();
        if (player.abilities == null) player.abilities = new List<Ability>();
        player.abilitiesID.Add(abilityID);
        player.abilities.Add(selectedAbility);

        // 2. 효과 적용
        selectedAbility.OnEquip(ref player.status);

        // 3. 저장
        string path = Application.persistentDataPath + "/PlayerData.json";
        string json = JsonUtility.ToJson(player);
        File.WriteAllText(path, json);

        // 4. 맵씬으로 이동
        UnityEngine.SceneManagement.SceneManager.LoadScene("MapScene");
    }
}
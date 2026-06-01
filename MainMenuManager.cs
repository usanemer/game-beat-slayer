using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.IO;
using UnityEngine.EventSystems;

/// <summary>
/// 메인메뉴 화면이다. UI는 게임 시작 버튼만 존재한다. <br/>
/// <para>[기능]<br/>
/// - 게임시작 버튼을 누르면 이전 진행상황과 맵을 삭제한다. <br/>
///     이유 : 1. 이어하기 기능을 위해 게임 진행상황을 저장한다. 하지만 이어하기 기능을 완전히 구현하진 못했다.<br/>
///            2. 이 기능은 원래 새로시작 버튼이어서 기존 정보를 삭제한다.<br/>
///            3. 맵은 새 게임을 시작할때마다 랜덤으로 생성하기 때문에 이전 게임에서 사용하던 맵을 삭제한다.</para>
/// <para>[단어 설명]<br/>
/// *이어하기 : 게임을 플레이 하던 도중에 게임을 종료해도 다시 처음부터 시작하는것이 아니라 이전 진행상황에서 이어서 실행할 수 있는 기능<br/>
/// *새로시작 : 이전 진행상황을 무시하고 게임을 처음부터 다시 플레이하는 기능</para>
/// </summary>

public class MainMenuManager : MonoBehaviour
{
    public Button startButton;
    public Button quitButton;

    void Start()
    {
        startButton.onClick.AddListener(OnStartClicked);
        quitButton.onClick.AddListener(OnQuitClicked);
    }

    void OnStartClicked()//게임시작 버튼 콜백함수. 기존 맵, 진행상황 데이터를 삭제하고, 캐릭터 설정 화면으로 전환.
    {
        Debug.Log("[MainMenu] 시작하기 클릭됨 → Map 씬으로 이동");
        PlayerPrefs.DeleteKey("HasVisitedMapScene"); // PlayerPrefs에 저장된 진행상황 정보 삭제


        string mapPath = Application.persistentDataPath + "/Map";// 전체 맵정보가 저장된 경로
        if (File.Exists(mapPath))//경로에 맵 정보가 존재한다면 삭제한다.
        {
            File.Delete(mapPath);
            Debug.Log("[시작버튼] 기존 맵 파일 삭제됨: " + mapPath);
        }
        SceneManager.LoadScene("CharacterSettingScene");//캐릭터 설정 화면으로 전환한다.
    }

    void OnQuitClicked()//게임 종료버튼 콜백함수
    {
        Debug.Log("[MainMenu] 종료하기 클릭됨 → 게임 종료");
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
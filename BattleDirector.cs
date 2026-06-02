using System.Collections.Generic;
using UnityEngine;
using TimeTableSpace;
using PlayerSpace;
using UnityEngine.UI;
using MapSpace;
using UnityEngine.SceneManagement;
using TMPro;


/// <summary>
/// 전투 총괄 클래스.
/// <para>[요약 설명]<br/>
/// - 매 프레임 플레이어의 행동과 노트를 검사한다. 이 정보들로 데미지를 계산하고 적, 플레이어의 상태를 변경한다.<br/>
/// - 그리고 상황에 맞게 UI를 배치, 수정한다.<br/>
/// - 전투 종료 조건을 만족한다면 결과창을 띄운다.</para>
/// </summary>
public class BattleDirector : MonoBehaviour
{
    public List<GameObject> EnemyPrefabs;//프리펩 리스트

    public GameObject player;
    GameObject enemy;
    PlayerController playerController;
    EnemyController enemyController;

    bool isStart=false;//게임 시작 여부
    bool isFever=false;//피버 여부
    bool isPause=false;//정지 여부
    bool isGameOver=false;//게임 종료 여부
    bool isWin;//게임 승패
    PlayerAction playerAction;//플레이어 동작
    EnemyAction enemyAction;//적 동작
    TimeTable timeTable;//타임 테이블
    Map map;//맵 객체
    StageInfo currentStage;//현재 스테이지 데이터
    int currentTime = -180;//현재 시간. -180 => 시작전 3초의 대기. 


    Element[,] PAD;//3x3 패드. 패드는 속성값이 저장되어있다.

    //UI-----------------------------------------------
    //시작 대기 텍스트
    public GameObject WaitText;

    //패드
    //버튼
    public List<GameObject> Buttons;
    //패드 블럭
    public List<GameObject> Blocks;
    //블럭 이미지
    public List<Sprite> blockSprites;//fire, water, grass, non
    //누른 버튼 ID
    int LastButtonID = -1;

    //게이지
    //플레이어 체력 이미지
    public Image PlayerHP;
    //적 체력 이미지
    public Image EnemyHP;
    //피버 게이지
    public Image FeverGauge;

    //타임 테이블
    //노트 게임 오브젝트 큐(노트 UI, 노트 생성시간) 튜플
    Queue<(GameObject,int)> notes;
    //노트 프리펩
    public GameObject notePrefab;
    //약점 노트 스프라이트
    public List<Sprite> WeakPointNoteSprites;//fire, water, grass, non
    //공격 노트 스프라이트
    public List<Sprite> AttackNoteSprites;//fire, water, grass, non
    //HitLine
    public GameObject HitLine;
    //이전 노트 원소 종류 인덱스
    int lastNoteElementIndex;//피버타임에 사용
    //노트 생성 시점
    int noteSpawnTime = 90;
    //노트 오브젝트 수명
    int noteLifespan = 120; //noteSpawnTime + 30
    //생성안된 노트 인덱스
    int noneInstanceNoteIndex= 0;
    //캔버스 Transform
    Transform CanvasTransform;
    //적 Transform
    Transform EnemyTransform;
    //노트 속도
    float noteSpeed;

    //프리팹
    //플레이어 데미지 텍스트 프리펩
    public GameObject PlayerDamageTextPrefab;
    //적 데미지 텍스트 프리펩
    public GameObject EnemyDamageTextPrefab;
    //공격 이펙트 프리팹
    public GameObject AttackEffectPrefab;

    //타이밍 텍스트
    public GameObject TimingText;
    //피버 텍스트
    public GameObject IsFeverText;

    //승리 UI
    public GameObject WinUI;
    //패배 UI
    public GameObject DefeatUI;

    //포션 UI
    //포션 버튼
    public  GameObject PotionButton;
    //포션 이미지
    public Sprite PotionSprite;
    //포션 비었을때 이미지
    public Sprite NonPotionSprite;
    //포션 갯수 텍스트
    public GameObject PotionNumText;

    public Image BackGround;
    public Sprite BackGroundNormalSprite;
    public Sprite BackGroundBossSprite;


    // Start is called before the first frame update
    void Start()
    {
        Application.targetFrameRate = 60;//1초에 60프레임 고정
        print("[BattleDirector/Start]Battle Director Start");
        
        map = new Map();//맵 초기화
        currentStage = map.LoadCurrentStageData();//현재 스테이지 정보
        print("[BattleDirector/Start]Load current stage data");

        CanvasTransform = GameObject.Find("Canvas").transform;//캔버스 초기화
        EnemyTransform = GameObject.Find("Canvas/Enemy").transform;//적 위치 초기화
        enemy = Instantiate(EnemyPrefabs[currentStage.EnemyID], EnemyTransform, false);//적 객체 생성

        GetComponent<AudioSource>().clip = enemy.GetComponent<EnemyController>().audioClip;//적 객체에 해당하는 배경음 설정
        print("[BattleDirector/Start]instantiate enemy object");

        enemyController = enemy.GetComponent<EnemyController>();
        playerController = player.GetComponent<PlayerController>();
        print("[BattleDirector/Start]get controllers");

        timeTable = enemyController.GetTimeTable();//timetable초기화
        print("[BattleDirector/Start]get time table");

        playerController.BattleStart();//아이템, 특성의 전투 시작시 효과 발현
        print("[BattleDirector/Start]BattleStart()");

        InitPad();
        print("[BattleDirector/Start]Init Pad");

        InitUI();
    }
    // Update is called once perframe
    void Update()
    {
        //매 프레임 발생하는 조건문 확인은 분기 예측에 의해 오버헤드가 거의 발생하지 않는다.
        if (!isStart)
        {
            if (Input.GetMouseButtonDown(0))//터치시 게임 시작
            {
                isStart = true;
                WaitText.SetActive(false);
                print("[BattleDirector/Update]GameStart");
            }
        }
        else
        {
            if (currentTime == 0)
            {//노래 시작
                GetComponent<AudioSource>().Play();
                print("[BattleDirector/Update]song start");
            }
            if (isPause)
            {//정지상태
             //정지 텍스트 표시
            }
            else
            {//정지상태가 아니고 플레이중
                if (!isGameOver)//game over?
                {//no game over
                    OneFrameAction();
                }
            }
        }
    }
    /// <summary>
    /// 3x3 패드의 데이터 구조를 초기화하고, 대응하는 UI 블럭 및 조작 버튼 오브젝트를 할당합니다.
    /// <para>
    /// [설계 의도]<br/>
    /// 1. 패드의 속성 정보(Data)와 게임 오브젝트(View)를 분리 관리함으로써 메모리를 절약하고 유연성을 확보했습니다.<br/>
    /// 2. 빠른 기능 구현을 위해 런타임 이름 검색(GameObject.Find) 방식을 채택했습니다.<br/>
    /// [한계점 및 개선안]<br/>
    /// - 씬 전체를 탐색하는 GameObject.Find는 CPU 오버헤드가 커서 성능을 최적화가 필요합니다.
    /// </para>
    /// </summary>
    void InitPad()
    {
        //3x3패드의 속성 초기화
        PAD = new Element[3,3];
        for(int i = 0;i < 3;i++)
            for (int j = 0;j < 3;j++)
                PAD[i,j] = playerController.GetNextElemet();
        

        //패드 블럭 오브젝트를 탐색해서 리스트에 저장한다.
        for (int i = 0; i < 9; i++)
        {
            string BlockName = "Block" + i.ToString();
            GameObject Block = GameObject.Find(BlockName);
            Blocks.Add(Block);

            //블럭은 상단의 좌측부터
            //012
            //345
            //678
        }

        //버튼 오브젝트 할당
        for (int i = 0; i < 12; i++)
        {
            string buttonName = "PadButton" + i.ToString();
            GameObject Button = GameObject.Find(buttonName);
            Buttons.Add(Button);
            //버튼은 상단의 좌측부터 시계방향
        }

        //버튼에 함수 할당
        for (int i = 0;i < 12; i++)
        {
            int index = i;
            Buttons[index].GetComponent<Button>().onClick.AddListener(() => GetPadTouch(index));
        }
    }
    /// <summary>
    /// UI초기화 함수.
    /// <para>[초기화 내용]<br/>
    /// - 배경을 적 종류에 따라 수정한다.<br/>
    /// - 노트를 초기화한다.<br/>
    /// - UIUpdate로 플레이어, 적 스탯에 맞게 UI를 조정한다.</para>
    /// </summary>
    void InitUI() {
        //백그라운드 이미지
        if (enemyController.IsBoss())
            BackGround.sprite = BackGroundBossSprite;
        else
            BackGround.sprite = BackGroundNormalSprite;

        //노트 속도 설정. 
        float distance = HitLine.transform.localPosition.x - notePrefab.transform.localPosition.x;
        //
        noteSpeed = distance / noteSpawnTime;
        //노트 속도. 1프레임당 움직이는 거리
        notePrefab.GetComponent<NoteController>().noteSpeed = noteSpeed;
        //노트 수명. 수명이 다되면(화면에서 벗어나면) 객체가 삭제됨.
        notePrefab.GetComponent<NoteController>().lifeSpan = noteLifespan;
        /*Debug.Log("noteSpeed : " + noteSpeed +
            "\ndistance : " + distance +
            "\nHitLine X : " + HitLine.transform.position.x +
            "\nnotePrefab : " + notePrefab.transform.position.x
            );*/

        //notes 초기화
        notes = new Queue<(GameObject, int)>();

        UIUpdate();//UI업데이트
    }
    /// <summary>
    /// 한 프레임에대한 처리. 핵심 로직
    /// </summary>
    void OneFrameAction()
    {
        Fever();             // 1. 피버 상태 체크 및 전환
        GetPlayerAction();   // 2. 플레이어 입력 인식 및 패드 갱신
        enemyAction = GetEnemyAction(); // 3. 적 행동(노트) 데이터 추출
        Trade();             // 4. 상성에 따른 상호 데미지 계산
        TakeDamage();        // 5. 연산된 데미지를 실체 스탯에 적용
        UIUpdate();          // 6. 변경된 데이터 기반 UI 가시화


        isGameOver = IsGameOver();//게임 종료 여부 확인
        if (isGameOver)
        {
            isWin = IsWin();
        }
        else
        {
            FrameEnd();//프레임 타임 증가 및 게이지 변동 처리
        }
    }
    //--------------------------------------------------------------------------------------------------------------------
    //--------------------------------------------------------------------------------------------------------------------
    //--------------------------------------------------------------------------------------------------------------------
    //oneFrameAction하위 함수들
    /// <summary>
    /// 피버 시작, 종료 전환
    /// </summary>
    void Fever()
    {
        if (!isFever)//
        {
            if (playerController.IsFeverStart())
            {//피버로 전환
                ////////Debug.Log("FEVEEER!!");
                isFever = true;
            }
        }
        else {
            //피버 해제

            ////////Debug.Log("fever end");
            if (playerController.IsFeverEnd())
                isFever = false;
        }
    }
    /// <summary>
    /// 플레이어의 행동을 인식한다.
    /// </summary>
    void GetPlayerAction()
    {
        playerAction = GetPlayerPadSwitchData();//플레이어 동작(행동종류, 패드의 행열, 패드의 방향, 속성) 반환
        PadSwitch();//패드 내용 변경
        playerAction.Time = currentTime;//플레이어 행동 시간 저장
        if (!isFever&&!ActionMatch())//플레이어 행동과 적 행동 대응 여부. 약점을 공격하거나 공격을 방어하거나
        {
            playerAction.actionType = PlayerActionType.Idle;//적의 행동에 대응하지 않음
        }
        SetTimingnAction();//플레이어 행동 타이밍 계산
    }

    EnemyAction GetEnemyAction() //가장 가까운 노트 정보 추출. 노트가 적의 행동이다.
    {
        if (playerAction.actionType != PlayerActionType.None)//적 동작함
        {
            GameObject note = notes.Peek().Item1;//생성된 노트중 가장 히트라인에 가까운 노트. 생성된 노트가 없는 예외상황은 GetPlayerAction에서 이미 처리함.
            if (isFever)//피버상태일 경우 모든 노트를 약점으로 인식한다.
            {
                note.GetComponent<NoteController>().enemyAction.enemyActionType = EnemyActionType.WeakPoint;
                note.GetComponent<NoteController>().enemyAction.Damage = 0;
            }
            EnemyAction enemyAction = note.GetComponent<NoteController>().enemyAction;//note object의 정보
            return enemyAction;//적 행동에 저장
        }
        return new EnemyAction();
    }
    /// <summary>
    /// 데미지 계산.
    /// </summary>
    void Trade()
    {
        playerController.CalDamage(ref playerAction, enemyAction);
        if (playerAction.actionType != PlayerActionType.None) {
            /*Debug.Log(
                "frame:" + currentTime +
                "\naction type : " + playerAction.actionType + 
                "\nTiming : " + playerAction.timing + 
                "\nenmy final damage : " + playerAction.finalDamageEnemy + 
                "\nplayer final damage : " + playerAction.finalDamagePlayer + "\n" + playerAction.actionType);*/
        }
    }
    void TakeDamage()//데미지 적용 
    {
        print("take damage");
        enemyController.TakeDamage(playerAction.finalDamageEnemy);
        playerController.TakeDamage(playerAction.finalDamagePlayer);
    }
    bool IsGameOver()//게임 종료 여부 
    {
        //print("isGame over");
        if (playerController.IsDead())
        {
            //////////Debug.Log("Defeat");
            DefeatUI.SetActive(true);
            foreach ((GameObject note,int time) in notes) {
                Destroy(note);
            }
            return true;
        }
        if (enemyController.IsDead())
        {
            //Debug.Log("Win");
            WinUI.SetActive(true);
            foreach ((GameObject note, int time) in notes)
            {
                Destroy(note);
            }
            return true;
        }
        return false;
    }
    bool IsWin() //승리여부 반환
    {
        if (enemyController.IsDead()) return true;
        return false;
    }
    /// <summary>
    /// 프레임마다 상황에 맞게 UI를 업데이트하는 함수
    /// </summary>
    void UIUpdate()
    {
        //체력, 피버게이지 업데이트
        GaugeUIUpdate();

        // 노트 제거
        RemoveNote();

        //노트 생성
        CreateNote();
        
        //텍스트 출력
        TextUpdate();

        //패드 이미지 업데이트
        PadUIUpdate();

        //포션 이미지 업데이트
        PotionUIUpdate();
    }
    /// <summary>
    /// 한 프레임이 끝날때 실행할 내용. 피버 게이지를 조정하고 시간을 증가시킨다.
    /// </summary>
    void FrameEnd() 
    {
        //////////Debug.Log("FrameEnd");
        currentTime++;
        if(!isFever&&playerAction.isPlayerAction&&playerAction.timing == Timing.Perfect)
            playerController.FeverGaugeUP();
        else playerController.FeverGaugeDown(isFever);
    }
    //--------------------------------------------------------------------------------------------------------------------
    //--------------------------------------------------------------------------------------------------------------------
    //--------------------------------------------------------------------------------------------------------------------
    //GetPlayerAction 하위 함수들

    /// <summary>
    /// 플레이어의 페드 조작 내용 인식. <br/>
    /// 눌린 버튼 ID를 이용해 데이터를 얻는다.
    /// </summary>
    PlayerAction GetPlayerPadSwitchData()//속성, 공/방 종류 반환, 회전한 패드 부분 반환
    {
        PlayerAction playerAction = new PlayerAction();
        switch(LastButtonID)//행동 종류(공/방/무), 회전한 패드 부분(열/행, 방향)
        {
            case -1: //눌린 버튼이 없음
                playerAction.actionType = PlayerActionType.None;
                playerAction.isPlayerAction = false;
                break;
            case 0: //방어, 아래->위, 0열
            case 1: //방어, 아래->위, 1열
            case 2: //방어, 아래->위, 2열
                playerAction.actionType = PlayerActionType.Block;
                playerAction.isRow = false;//열
                playerAction.isUP = false;//아래->위
                playerAction.RCNum = LastButtonID;//n번째 열
                playerAction.isPlayerAction = true;
                break;
            case 3: //공격, 좌->우, 0행
            case 4: //공격, 좌->우, 1행
            case 5: //공격, 좌->우, 2행
                playerAction.actionType = PlayerActionType.Attack;
                playerAction.isRow = true;//행
                playerAction.isUP = true;//좌->우
                playerAction.RCNum = LastButtonID-3;//n번째 행
                playerAction.isPlayerAction = true;
                break;
            case 6: //방어, 위->아래, 2열
            case 7: //방어, 위->아래, 1열
            case 8: //방어, 위->아래, 0열
                playerAction.actionType = PlayerActionType.Block;
                playerAction.isRow = false;//열
                playerAction.isUP = true;//위->아래
                playerAction.RCNum = 8-LastButtonID;//8-n번째 열
                playerAction.isPlayerAction = true;
                break;
            case 9: //공격, 우->좌, 2행
            case 10: //공격, 우->좌, 1행
            case 11: //공격, 우->좌, 0행
                playerAction.actionType = PlayerActionType.Attack;
                playerAction.isRow = true;//행
                playerAction.isUP = false;//우->좌
                playerAction.RCNum = 11 - LastButtonID;//11-n번째 행
                playerAction.isPlayerAction = true;
                break;
        }
        //RCNum => 행/열 번호
        //행의 속성값들을 모두 더한다.(공격 속성 계산)
        //
        if (playerAction.isRow)
        {
            for (int i = 0; i < 3; i++)
            {
                switch (PAD[playerAction.RCNum, i])
                {
                    case Element.Fire:
                        playerAction.fire++;
                        break;
                    case Element.Water:
                        playerAction.water++;
                        break;
                    case Element.Grass:
                        playerAction.grass++;
                        break;
                    case Element.None:
                        playerAction.none++;
                        break;
                }
            }
        }
        LastButtonID = -1;//버튼 입력 처리 완료

        return playerAction;
    }
    /// <summary>
    /// 플레이어의 동작에 따라 패드 내용 변경
    /// </summary>
    void PadSwitch()//패드 회전후 패드 내용 변경
    {
        if (playerAction.actionType == PlayerActionType.None) return;
        //012
        //1
        //2
        if (playerAction.isRow)
        {//가로방향 회전(공격)
            if (playerAction.isUP)
            {//우측으로 회전
                PAD[playerAction.RCNum, 2] = PAD[playerAction.RCNum, 1];
                PAD[playerAction.RCNum, 1] = PAD[playerAction.RCNum, 0];
                PAD[playerAction.RCNum, 0] = playerController.GetNextElemet();
            }
            else//좌측으로 회전
            {
                PAD[playerAction.RCNum, 0] = PAD[playerAction.RCNum, 1];
                PAD[playerAction.RCNum, 1] = PAD[playerAction.RCNum, 2];
                PAD[playerAction.RCNum, 2] = playerController.GetNextElemet();
            }
            Instantiate(AttackEffectPrefab, EnemyTransform, false);
        }
        else
        {//세로로 회전(방어)
            if (playerAction.isUP)
            {//아래로 회전
                PAD[2, playerAction.RCNum] = PAD[1, playerAction.RCNum];
                PAD[1, playerAction.RCNum] = PAD[0, playerAction.RCNum];
                PAD[0, playerAction.RCNum] = playerController.GetNextElemet();
            }
            else//위쪽으로 회전
            {
                PAD[0, playerAction.RCNum] = PAD[1, playerAction.RCNum];
                PAD[1, playerAction.RCNum] = PAD[2, playerAction.RCNum];
                PAD[2, playerAction.RCNum] = playerController.GetNextElemet();
            }
        }
        string s = "PAD Switch : \n";
        for (int i = 0; i < 3; i++) {
            for (int j = 0; j < 3; j++) {
                s += PAD[i, j] + "\t";
            }
            s += "\n";
        }
        ////////Debug.Log(s);
    }
    /// <summary>
    /// 플레이어 행동과 적 행동이 매치되는지 확인.<br/>
    /// <para>[매치상황]<br/>
    /// 플레이어    적<br/>
    /// --------------<br/>
    /// 공격      약점<br/>
    /// 방어      공격</para>
    /// </summary>
    bool ActionMatch()//플레이어의 행동이 대응 안하면 false
    {
        if (playerAction.isPlayerAction)//플레이어가 행동 함.
        {
            if (notes.Count <= 0) return true;//노트가 존재하지 않을경우 false
            if (playerAction.actionType == PlayerActionType.Attack)
            {
                return notes.Peek().Item1.GetComponent<NoteController>().enemyAction.enemyActionType == EnemyActionType.WeakPoint;
                //적의 약점을 플레이어가 공격. 대응함 true 대응 안하면 false
            }
            else
            {
                return notes.Peek().Item1.GetComponent<NoteController>().enemyAction.enemyActionType == EnemyActionType.Attack;
                //적의 공격을 플레이어가 방어. 대응함 true 대응 안하면 false
            }
        }
        else
        { //플레이어가 행동을 안함
            return true;
        }
    }
    /// <summary>
    /// 타이밍 계산 
    /// </summary>
    void SetTimingnAction()//진리표의 내용. 가장 가까운 노드와 거리(시간) 계산
    {
        if (notes.Count <= 0) {//노트가 없을때
            if (playerAction.actionType == PlayerActionType.Attack ||
                playerAction.actionType == PlayerActionType.Block)//적 행동, 플레이어도 행동
            {
                playerAction.timing = Timing.Miss;//타이밍은 Miss
                playerAction.actionType = PlayerActionType.None;
            }
            else if (playerAction.actionType == PlayerActionType.None)//플레이어가 행동하지 않음
            {
                playerAction.timing = Timing.None;//타이밍 없음
            }
            else if (playerAction.actionType == PlayerActionType.Idle)
            {//플레이어가 적 행동에 대응하는 행동을 하지 않았음.
                playerAction.timing = Timing.Miss;//타이밍은 Miss
            }
            else
            {
                ////////Debug.LogError("[BattleDirector/SetTimingnAction] player action error");
            }
            return;
        }

        int NoteTime = notes.Peek().Item1.GetComponent<NoteController>().enemyAction.Time;
        int noteLeftTiming = NoteTime - currentTime;//다음 노트까지 남은 시간


        if (noteLeftTiming == 0)//노트(적 행동)가 선에 도착
        {
            if (playerAction.actionType == PlayerActionType.Attack ||
                playerAction.actionType == PlayerActionType.Block)//적 행동, 플레이어도 행동
            {
                playerAction.timing = Timing.Perfect;//타이밍은 Perfect
            }
            else if (playerAction.actionType == PlayerActionType.None)//적은 행동을 했지만 플레이어는 행동하지 않음
            {
                playerAction.timing = Timing.None;//타이밍 없음
                playerAction.actionType = PlayerActionType.Idle;//적은 행동한다.
            }
            else if (playerAction.actionType == PlayerActionType.Idle)
            {//플레이어가 적 행동에 대응하는 행동을 하지 않았음.
                playerAction.timing = Timing.Bad;//타이밍은 BAD
            }
            else
            {
                ////////Debug.LogError("[BattleDirector/SetTimingnAction] player action error");
            }
        }
        else if (noteLeftTiming <= playerController.playerData.status.perfectRange)//타이밍 perfect
        {
            if (playerAction.actionType == PlayerActionType.Attack ||
                playerAction.actionType == PlayerActionType.Block)//적 행동, 플레이어도 행동
            {
                playerAction.timing = Timing.Perfect;//타이밍은 Perfect
            }
            else if (playerAction.actionType == PlayerActionType.None)//적은 행동을 했지만 플레이어는 행동하지 않음
            {
                playerAction.timing = Timing.None;//타이밍 없음
            }
            else if (playerAction.actionType == PlayerActionType.Idle)
            {//플레이어가 적 행동에 대응하는 행동을 하지 않았.
                playerAction.timing = Timing.Bad;//타이밍은 BAD
            }
            else
            {
                ////////Debug.LogError("[BattleDirector/SetTimingnAction] player action error");
            }
        }
        else if (noteLeftTiming <= playerController.playerData.status.goodRange)//타이밍 good
        {
            if (playerAction.actionType == PlayerActionType.Attack ||
                playerAction.actionType == PlayerActionType.Block)//적 행동, 플레이어도 행동
            {
                playerAction.timing = Timing.Good;//타이밍은 good
            }
            else if (playerAction.actionType == PlayerActionType.None)//플레이어가 행동하지 않음
            {
                playerAction.timing = Timing.None;//타이밍 없음
            }
            else if (playerAction.actionType == PlayerActionType.Idle)
            {//플레이어가 적 행동에 대응하는 행동을 하지 않았음.
                playerAction.timing = Timing.Bad;//타이밍은 BAD
            }
            else
            {
                ////////Debug.LogError("[BattleDirector/SetTimingnAction] player action error");
            }
        }
        else if (noteLeftTiming <= playerController.playerData.status.badRange)//타이밍 bad
        {
            if (playerAction.actionType == PlayerActionType.Attack ||
                playerAction.actionType == PlayerActionType.Block)//적 행동, 플레이어도 행동
            {
                playerAction.timing = Timing.Bad;//타이밍은 bad
                playerAction.actionType = PlayerActionType.Idle;//적은 행동한다.
            }
            else if (playerAction.actionType == PlayerActionType.None)//플레이어가 행동하지 않음
            {
                playerAction.timing = Timing.None;//타이밍 없음
            }
            else if (playerAction.actionType == PlayerActionType.Idle)
            {//플레이어가 적 행동에 대응하는 행동을 하지 않았음.
                playerAction.timing = Timing.Bad;//타이밍은 BAD
            }
            else
            {
                ////////Debug.LogError("[BattleDirector/SetTimingnAction] player action error");
            }
        }
        else {//타이밍 miss
            if (playerAction.actionType == PlayerActionType.Attack ||
                playerAction.actionType == PlayerActionType.Block)//적 행동, 플레이어도 행동
            {
                playerAction.timing = Timing.Miss;//타이밍은 Miss
                playerAction.actionType = PlayerActionType.None;
            }
            else if (playerAction.actionType == PlayerActionType.None)//플레이어가 행동하지 않음
            {
                playerAction.timing = Timing.None;//타이밍 없음
            }
            else if (playerAction.actionType == PlayerActionType.Idle)
            {//플레이어가 적 행동에 대응하는 행동을 하지 않았음.
                playerAction.timing = Timing.Miss;//타이밍은 Miss
            }
            else
            {
                ////////Debug.LogError("[BattleDirector/SetTimingnAction] player action error");
            }
        }
    }
    /// <summary>
    /// 패드 버튼 트리거함수
    /// </summary>
    /// <param name="ID"></param>
    public void GetPadTouch(int ID) {
        LastButtonID = ID;
        ////////Debug.Log(ID);
    }

    //--------------------------------------------------------------------------------------------------------------------
    //--------------------------------------------------------------------------------------------------------------------
    //--------------------------------------------------------------------------------------------------------------------
    //UI

    /// <summary>
    /// 피버, 체력 게이지 업데이트
    /// </summary>
    void GaugeUIUpdate()
    {
        //플레이어 체력, 적 체력바 업데이트
        int fullHP, currentHP;
        (fullHP, currentHP) = playerController.GetFullnCurrentHP();
        PlayerHP.fillAmount = (float)currentHP / fullHP;

        (fullHP, currentHP) = enemyController.GetFullnCurrentHP();
        EnemyHP.fillAmount = (float)currentHP / fullHP;

        //피버 게이지 업데이트
        int fullFeverGauge, currentFeverGauge;
        (fullFeverGauge, currentFeverGauge) = playerController.GetFeverGauge();
        FeverGauge.fillAmount = (float)currentFeverGauge / fullFeverGauge;
    }
    /// <summary>
    /// 텍스트 업데이트
    /// </summary>
    void TextUpdate() {
        //적, 플레이어에게 데미지 표시
        if (playerAction.actionType != PlayerActionType.None)
        {
            if (playerAction.finalDamagePlayer != 0)
            {
                GameObject playerDamageText = Instantiate(PlayerDamageTextPrefab, CanvasTransform, false);
                playerDamageText.GetComponent<TextMeshProUGUI>().text = playerAction.finalDamagePlayer.ToString();
                if (playerAction.finalDamagePlayer < 0)//플레이어가 피해를 입음
                {
                    playerDamageText.GetComponent<TextMeshProUGUI>().color = Color.red;
                }
                else//플레이어가 회복함
                {
                    playerDamageText.GetComponent<TextMeshProUGUI>().color = Color.green;
                }
            }
            if (playerAction.finalDamageEnemy != 0)
            {
                GameObject enemyDamageText = Instantiate(EnemyDamageTextPrefab, CanvasTransform, false);
                enemyDamageText.GetComponent<TextMeshProUGUI>().text = playerAction.finalDamageEnemy.ToString();
                if (playerAction.finalDamageEnemy < 0)//적이 피해를 입음
                {
                    enemyDamageText.GetComponent<TextMeshProUGUI>().color = Color.red;
                    enemy.GetComponent<Animator>().SetTrigger("Hit");
                }
                else//적이 회복함
                {
                    enemyDamageText.GetComponent<TextMeshProUGUI>().color = Color.green;
                }

            }
        }

        //타이밍 텍스트 출력
        if (playerAction.isPlayerAction)
        {
            switch (playerAction.timing)
            {
                case Timing.Perfect:
                    TimingText.GetComponent<TextMeshProUGUI>().text = "PERFECT";
                    TimingText.GetComponent<TextMeshProUGUI>().color = new Color(255, 120, 0);//주황
                    if (playerAction.actionType == PlayerActionType.Attack) playerController.PlayerAnimation(1);
                    break;
                case Timing.Good:
                    TimingText.GetComponent<TextMeshProUGUI>().text = "GOOD";
                    TimingText.GetComponent<TextMeshProUGUI>().color = Color.green;//녹색
                    if(playerAction.actionType == PlayerActionType.Attack)playerController.PlayerAnimation(1);
                    break;
                case Timing.Bad:
                    TimingText.GetComponent<TextMeshProUGUI>().text = "BAD";
                    TimingText.GetComponent<TextMeshProUGUI>().color = Color.blue;//파랑
                    break;
                case Timing.Miss:
                    TimingText.GetComponent<TextMeshProUGUI>().text = "MISS";
                    TimingText.GetComponent<TextMeshProUGUI>().color = Color.black;//검정
                    break;
            }
        }
        //피버 텍스트 출력
        if (isFever)
            IsFeverText.GetComponent<TextMeshProUGUI>().text = "FEVER";
        else
            IsFeverText.GetComponent<TextMeshProUGUI>().text = "";
    }
    /// <summary>
    /// 플레이어 행동에 맞춰 노트 제거
    /// </summary>
    void RemoveNote() {
        if (notes.Count > 0)//인스턴스 노트가 1개 이상일때
        {
            //플레이어 동작이 perfect good bad일때
            if (playerAction.timing != Timing.None && playerAction.timing != Timing.Miss) {
                Destroy(notes.Dequeue().Item1);
            }
            else if (notes.Peek().Item1.GetComponent<NoteController>().enemyAction.Time - currentTime <= 0) {
                notes.Dequeue().Item1.GetComponent<NoteController>().Dequeue();
            }
        }
    }
    /// <summary>
    /// 타임 테이블 데이터를 순회하며 스폰 타이밍에 도달한 적 행동(노트) 오브젝트를 동적으로 생성하고 초기화합니다.
    /// <para>
    /// [핵심 로직]<br/>
    /// 1. 현재 프레임 타임(<c>currentTime</c>)과 노트 스폰 예비 시간(<c>noteSpawnTime</c>)을 고려하여 미리 노트를 씬에 배치합니다.<br/>
    /// 2. 일반 상태와 피버 상태를 구분하여 노트의 속성(공격/약점)을 결정하고, 해당 속성에 해당하는 이미지를 UI에 바인딩합니다.<br/>
    /// 3. 생성된 노트는 판정 및 생명주기 관리를 위해 FIFO 구조의 큐(<c>notes</c>)에 순차적으로 누적됩니다.
    /// </para>
    /// </summary>
    void CreateNote() {
        if (timeTable.notes[noneInstanceNoteIndex].Time <= currentTime + noteSpawnTime)//생성 안된 노트가 생성 타이밍이 되었을때
        {
            GameObject note = Instantiate(notePrefab, CanvasTransform, false);//노트 오브잭트 생성
            note.GetComponent<NoteController>().enemyAction = timeTable.notes[noneInstanceNoteIndex];//노트 오브젝트에 노트 정보 저장. 

            if (!isFever && timeTable.notes[noneInstanceNoteIndex].enemyActionType == EnemyActionType.Attack)
            {
                //생성할 노트가 공격 노트일때
                note.GetComponent<Image>().sprite = AttackNoteSprites[(int)timeTable.notes[noneInstanceNoteIndex].element];//노트 오브잭트에 노트 이미지 할당
            }
            else
            {
                //생성할 노트가 약점 노트일때
                if (isFever) note.GetComponent<NoteController>().enemyAction.enemyActionType = EnemyActionType.WeakPoint;
                note.GetComponent<Image>().sprite = WeakPointNoteSprites[(int)timeTable.notes[noneInstanceNoteIndex].element];//노트 오브잭트에 노트 이미지 할당
            }
            notes.Enqueue((note, currentTime));
            /*Debug.Log($"Note Instatiate\n" +
                $"type:{timeTable.notes[noneInstanceNoteIndex].enemyActionType}\n" +
                $"Element:{timeTable.notes[noneInstanceNoteIndex].element}");*/
            noneInstanceNoteIndex++;//생성된 노드는 패스. 생성 안된 노트 인덱스 증가
        }
    }
    /// <summary>
    /// 패드 이미지를 패드 상태에 맞게 업데이트
    /// </summary>
    void PadUIUpdate()
    {
        for (int i = 0; i < 9; i++)
        {
            Blocks[i].GetComponent<Image>().sprite = blockSprites[(int)PAD[i / 3, i % 3]];
        }
    }
    /// <summary>
    /// 포션 이미지와 포션수 텍스트를 포션수에 맞게 변경
    /// </summary>
    void PotionUIUpdate() {
        //포션 이미지 업데이트
        if (playerController.GetPotionData().Item1 > 0)
        {
            PotionButton.GetComponent<Image>().sprite = PotionSprite;
        }
        else
        {
            PotionButton.GetComponent<Image>().sprite = NonPotionSprite;
        }
        //포션 개수 텍스트 업데이트
        PotionNumText.GetComponent<TextMeshProUGUI>().text = "x" + playerController.GetPotionData().Item1.ToString();
    }
    /// <summary>
    /// 포션 사용 버튼 콜백함수
    /// </summary>
    public void PotionCallBack() {
        //체력 증가
        //포션 수 감소
        int potionNum = playerController.UsePotion();
        if (potionNum == 0) {
            return;
        }

        //체력 텍스트 출력
        GameObject enemyDamageText = Instantiate(EnemyDamageTextPrefab, CanvasTransform, false);
        enemyDamageText.GetComponent<TextMeshProUGUI>().text = playerController.GetPotionData().Item2.ToString();
        enemyDamageText.GetComponent<TextMeshProUGUI>().color = Color.green;
    }
    /// <summary>
    /// 승리버튼 콜백함수
    /// </summary>
    public void WinButtonCallBack() {
        if (enemy.GetComponent<EnemyController>().IsBoss()) SceneManager.LoadScene("MainScene");
        else SceneManager.LoadScene("MapScene");
    }
    /// <summary>
    /// 패배버튼 콜백함수
    /// </summary>
    public void DefeatButtonCallBack()
    {
        SceneManager.LoadScene("MainScene");
    }
}
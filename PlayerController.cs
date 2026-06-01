using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PlayerSpace;
using UnityEngine.UI;
using TimeTableSpace;

/// <summary>
/// BattleDirector 객체가 플레이어 데이터에 상호작용을 하기 위해 필요한 인터페이스가 구현되어있다.<br/>
/// [개선이 필요한 부분]<br/>
/// PlayerData 클래스에 구현된 메소드들을 호출하기만 하는 단순전달 메소드들이 대부분이다. 구조체를 사용하거나, 모듈화수준을 높여야 한다.
/// </summary>
public class PlayerController : MonoBehaviour
{
    public Sprite idleSprite;       // 기본 이미지
    public Sprite attackSprite;     // 공격 이미지

    private Image image;
    public PlayerData playerData;

    //BattleDirector객체가 PlayerData객체 생성 전에 접근하는것을 방지하기 위해 
    private void Awake()
    {
        image = GetComponent<Image>();
        playerData = new PlayerData();
        playerData.LoadData();
    }
    /// <returns>플레이어 최대체력, 플레이어 현재체력</returns>
    public (int,int) GetFullnCurrentHP()
    {
        return (playerData.status.maxHP, playerData.status.currentHP);
    }
    /// <returns>최대 피버게이지, 현제 피버 게이지</returns>
    public (int, int) GetFeverGauge()
    {
        return (playerData.status.maximumFeverGauge, playerData.status.feverGauge);
    }
    /// <summary>
    /// 피버게이지 증가
    /// </summary>
    public void FeverGaugeUP()
    {
        playerData.FeverGaugeUP();
    }
    /// <summary>
    /// 매 프레임마다 피버 게이지 감소. 
    /// 피버 여부를 파라미터로 받는 이유는 피버 상태에 따라 피버 게이지 감소량이 변하기 때문이다.
    /// </summary>
    public void FeverGaugeDown(bool isFever)
    {
        playerData.FeverGaugeDown(isFever);
    }
    /// <summary>
    /// 플레이어와 적의 동작에 따라서 데미지를 계산하고 플레이어 행동 구조체에 저장한다. 
     /// </summary>
    public void CalDamage(ref PlayerAction playerAction, EnemyAction enemyAction) {
        playerData.CalDamage(ref playerAction, enemyAction);
    }
    /// <summary>
    /// 플레이어 데이터를 저장소에 저장
    /// </summary>
    public void SavePlayerData() {
        playerData.SaveData();
    }
    /// <summary>
    /// 계산한 데미지를 실제 플레이어 스탯에 반영한다.
    /// </summary>
    public void TakeDamage(int damage) {
        playerData.TakeDamage(damage);
    }

    /// <summary>
    /// 패드에 새로 생성할 속성을 속성 등장 확률을 이용해서 랜덤 생성한다.
    /// </summary>
    public Element GetNextElemet() {//랜덤 속성 반환
        Status status = playerData.GetStatus();
        float fireChamce = status.fireChance * status.multipleFireChance;
        float waterChamce = status.waterChance * status.multipleWaterChance;
        float grassChamce = status.grassChance * status.multipleGrassChance;
        float nonChamce = status.nonChance * status.multipleNonChance;
        float sum = fireChamce + waterChamce + grassChamce + nonChamce;
        float mult = 100 / sum;
        //float min = 0;
        int num = Random.Range(1, 100);
        float temp = 0;
        if (fireChamce * mult >= num) return Element.Fire;
        else temp += fireChamce * mult;
        if (waterChamce * mult + temp >= num) return Element.Water;
        else temp += waterChamce * mult;
        if (grassChamce * mult + temp >= num) return Element.Grass;
        return Element.None;
    }

    /// <summary>
    /// 플레이어 사망여부 확인
    /// </summary>
    public bool IsDead() {
        return playerData.GetStatus().currentHP <= 0;
    }
    /// <returns>피버가 시작됐는지 여부</returns>
    public bool IsFeverStart()//피버 시작 여부(피버 게이지가 max 이상인가?)
    {
        if (playerData.GetStatus().feverGauge >= playerData.GetStatus().maximumFeverGauge)
        { //피버 시작 여부(피버 게이지가 max 이상인가?)
            //피버 초과분 제거
            playerData.FeverGaugeUpperRemove();
            return true;
        }
        return false;
    }
    /// <returns>피버 종료 여부</returns>
    public bool IsFeverEnd() {
        return playerData.GetStatus().feverGauge <= 0;
    }
    /// <summary>
    /// 포션 사용 함수. 체력을 회복시킨다.
    /// </summary>
    /// <returns>남은 포션수</returns>
    public int UsePotion() {
        if (playerData.status.potionNum <= 0)
        {
            return 0;
        }
        else {
            int potionNum = playerData.status.potionNum;
            playerData.status.potionNum--;
            playerData.status.currentHP += playerData.status.potionHeal;
            if (playerData.status.currentHP > playerData.status.maxHP) playerData.status.currentHP = playerData.status.maxHP;
            return potionNum;
        }
    }
    /// <returns>포션 수, 포션 힐량</returns>
    public (int,int) GetPotionData() //포션수, 포션 힐량
    {
        return (playerData.status.potionNum, playerData.status.potionHeal);
    }

    //item, ability들은 상황에 따라 효과가 다르다. 
    //상황 종류
    //1. 획득시 : On Equip
    //2. 전투 시작시 : Battle Start
    //3. 전투 중 : Frame End
    //4. 전투 종료시 : Battle End
    //
    //item, ability 클래스엔 4가지 상황 모두에 대한 함수가 존재한다.
    //그리고 특성의 효과에 적합한 함수에만 내용이 구현되어있다.

    /// <summary>
    /// 아이템, 특성의 전투 시작시 효과 발생
    /// </summary>
    public void BattleStart()
    {
        playerData.BattleStart();
    }

    /// <summary>
    /// 아이템, 특성의 장착시 효과 발생
    /// </summary>
    public void OnEquip()
    {
        playerData.OnEquip();
    }

    /// <summary>
    /// 아이템, 특성의 전투 중 효과 발생
    /// </summary>
    public void FrameEnd()
    {
        playerData.FrameEnd();
    }

    /// <summary>
    /// 아이템, 특성의 전투 종료시 효과 발생
    /// </summary>
    public void BattleEnd()
    {
        playerData.BattleEnd();
    }

    /// <summary>
    ///  플레이어 행동 종류에 따른 플레이어 캐릭터 애니메이션 출력
    /// </summary>
    public void PlayerAnimation(int animationNum)
    {
        switch (animationNum)
        {
            case 0:
                image.sprite = idleSprite;
                break;

            case 1:
                image.sprite = attackSprite;
                StartCoroutine(ResetToIdleAfter(0.2f)); // 일정 시간 후 복귀
                break;

            default:
                Debug.LogWarning("[PlayerController] 알 수 없는 애니메이션 번호");
                break;
        }
    }

    /// <summary>
    /// 플레이어 공격 애니메이션을 일정 시간 유지시키는 함수
    /// </summary>
    private IEnumerator ResetToIdleAfter(float delay)
    {
        yield return new WaitForSeconds(delay);
        image.sprite = idleSprite;
        Debug.Log("[PlayerController] Idle 이미지로 복귀");
    }
}
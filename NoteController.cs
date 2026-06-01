using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TimeTableSpace;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// 노트제어 클래스<br/>
/// </summary>

public class NoteController : MonoBehaviour
{
    public EnemyAction enemyAction;
    public float noteSpeed;
    public int lifeSpan;
    public Sprite gray;

    /// <summary>
    /// 노트가 화면에서 벗어나면(수명이 다하면) 객체 삭제.
    /// </summary>
    // Update is called once per frame
    void Update()
    {
        this.transform.position += new Vector3(noteSpeed, 0, 0);
        if (lifeSpan <= 0) Destroy(gameObject);
        lifeSpan--;

    }
    /// <summary>
    /// 플레이어가 놓친 노트를 회색 이미지로 변환한다.
    /// </summary>
    public void Dequeue()
    {
        this.GetComponent<Image>().sprite = gray;
    }
}

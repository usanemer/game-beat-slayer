using System.Collections;
using System.Collections.Generic;
using UnityEngine;


/// <summary>
/// 데미지 텍스트 제어 클래스<br/>
/// 수명이 다할때 까지 위로 상승하다가 수명이 다하면 오브젝트를 삭제한다.(데미지 출력 텍스트가 상승하다가 없어지는 효과)
/// </summary>
public class DamageTextController : MonoBehaviour
{
    int lifespan = 30;//수명

    // Update is called once per frame
    void Update()
    {
        this.transform.Translate(new Vector3(0, 3, 0));//텍스트가 위로 올라간다.
        lifespan--;
        if (lifespan < 0) Destroy(gameObject);//수명이 다하면 삭제
    }
}

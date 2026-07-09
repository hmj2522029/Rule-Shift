using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class MovingFloorboards : MonoBehaviour
{
    //足場の速度(クラス外からの取得用)
    public Vector3 Velocity { get; private set; }

    [SerializeField] Vector3 m_moveDirection = Vector3.right;   //足場の移動方向(一番最初に動く方向)
    [SerializeReference] float m_moveRange = 5.0f;              //足場の移動範囲(±)
    [SerializeReference] float m_moveSpeed = 1.0f;               //足場の移動速度

    Vector3 m_startPos; //足場の初期位置
    float m_time;       //時間の経過

    private void Start()
    {
        m_startPos = transform.position;
    }


    private void Update()
    {
        //時間の経過
        m_time += Time.deltaTime * m_moveSpeed;

        //移動範囲内での位置を計算
        float offset = Mathf.Sin(m_time) * m_moveRange;

        //新しい位置を計算
        Vector3 newPos = m_startPos + m_moveDirection.normalized * offset;

        //足場の速度を計算
        Velocity = (newPos - transform.position) / Time.deltaTime;

        //足場の位置を更新
        transform.position = newPos;
    }
}

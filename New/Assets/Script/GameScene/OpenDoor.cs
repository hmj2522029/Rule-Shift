using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OpenDoor : MonoBehaviour
{

	[SerializeField] Transform LeftDoor;	//左のドア
	[SerializeField] Transform RightDoor;   //右のドア
	[SerializeField] AudioClip m_openSE;    //ドアが開くときの音
    [SerializeField] float m_speedOpen = 1;

	bool m_isOpen = false;  //開いているかどうか

	//初期位置
	Vector3 m_leftClosedPos;
	Vector3 m_rightClosedPos;

	//開いた時の位置
	Vector3 m_leftOpenPos;
	Vector3 m_rightOpenPos;

	private void Start()
	{

		// 初期位置を保存
		m_leftClosedPos = LeftDoor.position;
		m_rightClosedPos = RightDoor.position;

		// 開いた位置を決める（例えば左右にずらす）
		m_leftOpenPos = m_leftClosedPos + Vector3.forward * 2f;
		m_rightOpenPos = m_rightClosedPos + Vector3.back * 2f;

	}

	private void Update()
	{

		//目標位置を決める
		Vector3 leftTarget = m_isOpen ? m_leftOpenPos : m_leftClosedPos;
		Vector3 rightTarget = m_isOpen ? m_rightOpenPos : m_rightClosedPos;

		//移動
		LeftDoor.position = Vector3.Lerp(LeftDoor.position , leftTarget, Time.deltaTime * m_speedOpen);
		RightDoor.position = Vector3.Lerp(RightDoor.position, rightTarget, Time.deltaTime * m_speedOpen);

	}

	private void OnTriggerEnter(Collider other)
	{
		m_isOpen = true;
		AudioManager.Instance.PlaySE3D(m_openSE, transform.position);


	}
	private void OnTriggerExit(Collider other)
	{
		m_isOpen = false;
        AudioManager.Instance.PlaySE3D(m_openSE, transform.position);

    }

}

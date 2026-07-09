using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Checkpoint : MonoBehaviour
{

	[SerializeField] Transform RespawnPoint;

	private void OnTriggerEnter(Collider other)
	{
		//プレイヤーのタグがついているかどうか
		if(other.CompareTag("Player"))
		{
			//プレイヤーのオブジェクトについているスクリプトの取得(Playerスクリプト)
			var player = other.GetComponent<Player>();

			player.SetRespawn(RespawnPoint);

		}

	}


}

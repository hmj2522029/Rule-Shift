using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class AddRules : MonoBehaviour
{
	
	[SerializeField] List<RuleData> m_ruleDataList; //ルールの種類
	List<RuleData> m_additionalCandidates;			//ルールの追加候補
	Player m_player;

	void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			//プレイヤーのスクリプトを持っているかどうかを調べている
			if (!other.TryGetComponent<Player>(out var player)) return;

			m_player = player;

			UpdateCandidates();

			var rule = RandomAdd();

			if (rule != null)
			{
				m_player.ApplyRule(rule);

				//追加したらオブジェクトを消す
				StartCoroutine(DisableNextFrame());

			}

		}
	}

	//ランダムにルールを追加する
	public RuleData RandomAdd()
	{
		//リストの空対策
		if (m_additionalCandidates.Count == 0) return null;

		//余ったリストの中からランダムでindexを取得
		int index = Random.Range(0, m_additionalCandidates.Count);

		return m_additionalCandidates[index];

	}

	//追加候補の更新
	private void UpdateCandidates()
	{
		//最初は一旦全てを候補に入れる(コピー)
		m_additionalCandidates = new List<RuleData>(m_ruleDataList);

		//プレイヤー既に持ってるルールは追加の候補から消す
		m_additionalCandidates.RemoveAll(addRule =>		//ruleData => はその場で無名関数(ラムダ式)を作っている
			m_player.GetRuleList().Any(playerRule => playerRule.GetType() == addRule.GetType()));

	}

	//処理順によってチェックポイントの更新ができないかもしれないから
	IEnumerator DisableNextFrame()
	{
		yield return null;
		gameObject.SetActive(false);
	}


}

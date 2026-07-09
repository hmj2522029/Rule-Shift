using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GoalDetection : MonoBehaviour
{
    //イベント通知
    public static event Action OnGoalReached;

    [SerializeField] AudioClip m_goalSE;    //ゴールのSE

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {

            AudioManager.Instance.PlaySE(m_goalSE); //ゴールのSEを再生

            OnGoalReached?.Invoke();

        }
    }
}

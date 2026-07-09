using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameScene : MonoBehaviour
{
    public static event Action OnGameStart;     //ゲーム開始の通知
    public static event Action OnGameStop;      //ゲーム終了の通知

    [SerializeField] Fade m_fade;
    [SerializeField] UIManager m_uiManager;
    [SerializeField] CanvasGroup m_image;       //画面をフェードするための画像


    IEnumerator Start()
    {
        Cursor.visible = false;
        yield return m_fade.FadeOutCoroutine(m_image, 1f);

        // フェード終わったら通知
        OnGameStart?.Invoke();
    }

    private IEnumerator Clear()
    {
        m_uiManager.ShowGoalIn();

        yield return new WaitForSeconds(1.5f);

        m_fade.FadeIn(m_image, 1f);
        m_uiManager.ShowGoalOut();

        yield return new WaitForSeconds(2f);

        SceneManager.LoadScene("TitleScene");


    }
    private void OnGoalReachedHandler()
    {
        OnGameStop.Invoke();
        StartCoroutine(Clear());
    }


    void OnEnable()
    {
        GoalDetection.OnGoalReached += OnGoalReachedHandler;
    }

    void OnDisable()
    {
        GoalDetection.OnGoalReached -= OnGoalReachedHandler;
    }

}

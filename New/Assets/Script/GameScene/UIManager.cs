using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{

    [SerializeField] CanvasGroup m_ruleText;
    [SerializeField] CanvasGroup m_goalText;
    [SerializeField] TextMeshProUGUI m_ruleMessage;
    [SerializeField] Fade m_fade;

    //コルーチン(同じUIが連続で呼ばれるかも知れないからその対策)
    Coroutine m_currentRoutine;

    void Start()
    {

        m_ruleText.alpha = 0f;
        m_goalText.alpha = 0f;

    }

    public void ShowRule(string message)
    {
        
        if (m_currentRoutine != null)
        {
            //前動いていたコルーチンを止める
            StopCoroutine(m_currentRoutine);
        }

        //ルールの追加のテキストを更新
        m_currentRoutine = StartCoroutine(FadeRoutine(m_ruleText));
        m_ruleMessage.text = message;
    }

    public void ShowGoalIn()
    {
        m_fade.FadeIn(m_goalText, 1f);
    }
    public void ShowGoalOut()
    {
        m_fade.FadeOut(m_goalText, 1f);
    }

    IEnumerator FadeRoutine(CanvasGroup target)
    {
        yield return m_fade.FadeInCoroutine(target, 1f);

        yield return new WaitForSeconds(2f);

        yield return m_fade.FadeOutCoroutine(target, 1f);
    }

    void OnEnable()
    {
        Player.OnRuleAdded += ShowRule;
    }

    void OnDisable()
    {
        Player.OnRuleAdded -= ShowRule;
    }
}

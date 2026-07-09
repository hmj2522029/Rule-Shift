using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FenRegeneration : MonoBehaviour
{

    [SerializeField] AudioSource m_regenerationSound;
    [SerializeField] float m_fadeTime = 1.0f;

    Coroutine m_fadeCoroutine;

    private void Start()
    {
        m_regenerationSound.volume = 0f;     // 最初は音を消しておく(後で調整する)
        m_regenerationSound.loop = true;
        m_regenerationSound.Play();          // 常に再生しておく
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            FadeTo(0.15f); // 音を大きく
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            FadeTo(0f); // 音を小さく
        }
    }

    void FadeTo(float targetVolume)
    {
        //前のフェードがあれば止める
        if (m_fadeCoroutine != null)
        {
            StopCoroutine(m_fadeCoroutine);
        }

        //新しいフェードを開始
        m_fadeCoroutine = StartCoroutine(FadeRoutine(targetVolume));
    }

    IEnumerator FadeRoutine(float target)
    {
        float start = m_regenerationSound.volume;
        float time = 0f;

        while (time < m_fadeTime)
        {
            m_regenerationSound.volume = Mathf.Lerp(start, target, time / m_fadeTime);
            time += Time.deltaTime;
            yield return null;
        }

        m_regenerationSound.volume = target;
    }
}

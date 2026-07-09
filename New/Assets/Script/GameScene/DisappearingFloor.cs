using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DisappearingFloor : MonoBehaviour
{
    //消える床の種類
    public enum DisappearType
    {

        RideBased, //プレイヤーが乗ったら時間で消える
        TimeBased, //時間で消えたり出たりする

    }

    [SerializeField] DisappearType m_disappearType;
    [SerializeField] RideBasedSettings m_rideBased;
    [SerializeField] TimeBasedSettings m_timeBased;

    private GameObject m_visual;
    private Collider m_collider;
    private float m_timer = 0.0f; //タイマー

    public DisappearType Type => m_disappearType;

    //RideBasedの設定(プレイヤーが乗ったら時間で消える)
    [System.Serializable] class RideBasedSettings
    {
        [SerializeField] float m_disappearTime = 1.0f; //消えるまでの時間


        //インスペクターには表示しないようにする
        [HideInInspector]
        public bool m_isPlayerOn = false; //プレイヤーが乗っているかどうか

        //外部からアクセスできるようにする(変更不可)
        public float DisappearTime => m_disappearTime;
    }

    //TimeBasedの設定(時間で消えたり出たりする)
    [System.Serializable] class TimeBasedSettings
    {

        [SerializeField] float m_disappearTime = 1.0f; //消えるまで時間
        [SerializeField] float m_appearTime = 1.0f;    //出るまで時間


        //インスペクターには表示しないようにする
        [HideInInspector]
        public bool m_isDisappeared = false; //消えているかどうか


        //外部からアクセスできるようにする(変更不可)
        public float DisappearTime => m_disappearTime;
        public float AppearTime => m_appearTime;
    }

    private void Start()
    {
        m_visual = transform.GetChild(0).gameObject; //見た目は子オブジェクトにする想定
        m_collider = transform.GetChild(0).GetComponent<Collider>();  //コライダーを取得

    }

    private void Update()
    {

        switch (m_disappearType)
        {
            case DisappearType.RideBased:
                UpdateRideBased();
                break;

            case DisappearType.TimeBased:
                UpdateTimeBased();
                break;

        }


    }

    public void OnChildEnter(Collider other)
    {

        if (other.CompareTag("Player"))
        {
            m_rideBased.m_isPlayerOn = true;    //プレイヤーが乗った
        }
    }

    public void OnChildExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            m_rideBased.m_isPlayerOn = false;   //プレイヤーが乗りた
        }
    }

    private void UpdateRideBased()
    {

        if (!m_rideBased.m_isPlayerOn)
        {
            m_timer = 0;
            Show();      
            return;
        }

        m_timer += Time.deltaTime;

        if(m_timer >= m_rideBased.DisappearTime)
        {
            Hide();
            m_timer = 0;
        }
    }

    private void UpdateTimeBased()
    {
        m_timer += Time.deltaTime;

        if (!m_timeBased.m_isDisappeared)
        {
            //消えてない状態で時間が経過したら消える
            if (m_timer >= m_timeBased.DisappearTime)
            {
                m_timeBased.m_isDisappeared = true;
                m_timer = 0;

                //消えるときは見た目と当たり判定を消す(オブジェクト自体は消さない)
                Hide();
            }
        }
        else
        {
            //消えている状態で時間が経過したら出る
            if (m_timer >= m_timeBased.AppearTime)
            {
                m_timeBased.m_isDisappeared = false;
                m_timer = 0;

                //出るときは見た目と当たり判定を出す
                Show();
            }
        }


    }

    void Show()
    {
        //表示されていない状態なら表示する
        if (!m_visual.activeSelf)
        {
            m_visual.SetActive(true);
            m_collider.enabled = true;
        }
    }
    void Hide()
    {
        //表示されている状態なら消す
        if (m_visual.activeSelf)
        {
            m_visual.SetActive(false);
            m_collider.enabled = false;
        }
    }

}

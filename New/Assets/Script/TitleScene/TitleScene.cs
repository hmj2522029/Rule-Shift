using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class TitleScene : MonoBehaviour
{

    [SerializeField] Fade m_fade;
    [SerializeField] CanvasGroup m_rootUI;      //UIをまとめるキャンバスグループ
    [SerializeField] CanvasGroup m_image;       //画面のフェード用の画像
    [SerializeField] AudioClip m_decisionSE;    //決定音


    void Awake()
    {
        // 初期状態はUIが見えない、画像が見える
        m_rootUI.alpha = 0f;
        m_image.alpha = 1f;
    }

    void Start()
    {
        // フェードイン
        m_fade.FadeOut(m_image, 2f);     //見えるようになる
        m_fade.FadeIn(m_rootUI, 2f);     //UI出る
        Cursor.visible = false;
    }
    

    public void OnStart(InputAction.CallbackContext context)
    {

        //ボタンが押されていない、もしくはフェード中なら処理しない
        if (!context.started || m_fade.GetIsFading()) return;

        // シーン切り替え
        StartCoroutine(ChangeScene());

    }


    IEnumerator ChangeScene()   
    {
        AudioManager.Instance.PlaySE(m_decisionSE);   

        m_fade.FadeIn(m_image, 2f);    // 見えなる
        m_fade.FadeOut(m_rootUI, 2f);   // UI消える

        yield return new WaitForSeconds(2f);

        SceneManager.LoadScene("GameScene");
    }
}

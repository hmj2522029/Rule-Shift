using Cinemachine;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    //ルールが追加されたときのイベント
    public static event Action<string> OnRuleAdded;


    [SerializeField] float m_speed = 1.0f;
	[SerializeField] float m_jumpForce = 1.0f;
	[SerializeField] float m_autoSpeed = 2.0f;
	[SerializeField] CinemachineVirtualCamera m_camera;		//カメラ
	[SerializeField] AudioClip m_acquisitionSE;				//ルール取得のSE
    [SerializeField] float m_groundCheckDistance = 0.3f;	//地面をチェックする距離
    [SerializeField] float m_groundBufferTime = 0.1f;		//地面を離れても地面にいるとみなすバッファ時間

    private AudioSource m_walk;
    private List<RuleData> m_rules = new List<RuleData>();  //今の取得しているルール

    RaycastHit hit;

    //ルール
    private float m_speedMultiplier = 1;	//スピードの倍率
	private float m_lowGravity = 1;			//低重力
	private bool m_isReverse = false;		//操作の反転
	private bool m_isAutoMove = false;      //自動前進

    private Vector3 m_platformVelocity;			//乗っている足場の速度
    private Vector3 m_velocity;	
	private Vector3 m_respawnPoint;				//リスポーン地点
    private float m_groundTimer;				//地面を離れてからの時間
    private bool m_isGrounded;                  //地面にいるかどうか
    private bool m_onPlatform = false;
	private bool m_isInputEnabled = false;		//入力を受け付けるかどうか
    private CinemachinePOV m_pov;				//カメラのCinemachinePOVコンポーネント
	private CharacterController m_characterController;

    private void Start()
	{
				
		m_pov = m_camera.GetCinemachineComponent<CinemachinePOV>();
		m_characterController = GetComponent<CharacterController>();
		m_walk = GetComponent<AudioSource>();
        m_pov.enabled = false; //ゲーム開始前はカメラの操作を無効にする

    }

	void Update()
	{
		//足音のループ処理
		HandleFootstepLoop();

        if (Input.GetKeyDown(KeyCode.R))
        {
            foreach (var rule in m_rules)
            {
                Debug.Log(rule.GetType().Name);
            }
        }
    }


    public void OnMove(InputAction.CallbackContext context)
	{

		if (!m_isInputEnabled) return; //入力が有効になるまでは受け付けない


        Vector2 input = m_isReverse ? -context.ReadValue<Vector2>() : context.ReadValue<Vector2>();
		m_velocity.x = input.x * m_speed * m_speedMultiplier;
		m_velocity.z = input.y * m_speed * m_speedMultiplier;
	}
	public void OnJump(InputAction.CallbackContext context)
	{
		if (!m_isInputEnabled) return;

		//押した瞬間だけ限定する
		if (!context.started) return;

		if(m_isGrounded)
		{
			m_velocity.y = m_jumpForce;
		}

	}

	//重力
	private void FixedUpdate()
	{

		if (!m_isInputEnabled) return;

        //地面のチェック
        CheckGround();

        if (Physics.Raycast(transform.position, Vector3.down, out hit, 2.0f))
        {
            if (hit.collider.TryGetComponent<MovingFloorboards>(out var moving))
            {
                m_platformVelocity = moving.Velocity;
                m_onPlatform = true;
            }
            else
            {
                m_onPlatform = false;
            }
        }
        else
        {
            m_onPlatform = false;
        }

        //カメラの正面ベクトルを作成
        Vector3 cameraForwaed =
			Vector3.Scale(Camera.main.transform.forward,
			new Vector3(1, 0, 1)).normalized;

		//カメラの向きを考慮した移動量
		Vector3 move = cameraForwaed * m_velocity.z
			+ Camera.main.transform.right * m_velocity.x;



		//進行方向にゆっくり向く
		if (move != Vector3.zero)
		{
			transform.rotation = Quaternion.Slerp(transform.rotation,
				Quaternion.LookRotation(move.normalized), 0.3f);

		}

		m_velocity.y += (Physics.gravity.y * m_lowGravity) * Time.deltaTime;
		if(m_isGrounded && m_velocity.y < 0)
		{
			m_velocity.y = -2f;	
		}

		//ジャンプ
		move.y = m_velocity.y; 

		//自動前進
		if(m_isAutoMove)
		{
			move += cameraForwaed * m_autoSpeed;
		}

        //足場の移動
        Vector3 platformMove = m_onPlatform ? m_platformVelocity : Vector3.zero;
        platformMove.y = 0;


        //移動
        m_characterController.Move((move + platformMove) * Time.deltaTime);
	}


	public void SetRespawn(Transform point)
	{

		m_respawnPoint = point.transform.position;
	}

	public void Respawn()
	{
		//CharacterControllerを無効化
		m_characterController.enabled = false;

		transform.position = m_respawnPoint;

		//落下速度系とかのスピードを0にする
		m_velocity = Vector3.zero;

		//CharacterControllerを有効化
		m_characterController.enabled = true;
	}

	//ルールのセット
	public void SetSpeedMultiplier(float value) { m_speedMultiplier = value; }
	public void SetLowSravity(float value){ m_lowGravity = value; }
	public void SetAutoMove(bool value){ m_isAutoMove = value; }
	public void SetReverse(bool value){ m_isReverse = value; }


	public void ApplyRule(RuleData data)
	{
		if(!Investigate(data))
		{
			//ルールの追加
			data.Apply(this);

			//ルールリストに登録
			SetRule(data);

			AudioManager.Instance.PlaySE(m_acquisitionSE, 0.7f);

            OnRuleAdded?.Invoke(data.GetText());
        }
	}

	public void SetRule(RuleData data)
	{
		//リストに登録
		m_rules.Add(data);

	}

	public List<RuleData> GetRuleList()
	{
		return m_rules;
	}

	//自分の今ルールリストの中に追加するルールがあるかどうか
	public bool Investigate(RuleData data)
	{

		//今入っているリストを調べる
		foreach (var r in m_rules)
		{
			//もしリストに今から追加するルールがあるなら
			if (r.GetType() == data.GetType())
			{
				return true;
			}

		}

		return false;

	}

    private void HandleFootstepLoop()
    {
        //水平速度を計算
        float speed = new Vector3(m_velocity.x, 0, m_velocity.z).magnitude;

        //地面にいてある程度のスピードがあるときだけ足音を鳴らす
        if (m_isGrounded && speed > 0.1f)
        {
            //足音が鳴っていなかったら鳴らす
            if (!m_walk.isPlaying)
			{
                m_walk.Play();
			}

            //スピードに応じてピッチを変える
            m_walk.pitch = Mathf.Clamp(speed, 0.8f, 1.3f);
        }
        else
        {
            //地面にいないかスピードが遅いときは足音を止める
            if (m_walk.isPlaying)
			{
                m_walk.Stop();
			}
        }
    }

   private void CheckGround()
    {
        //プレイヤーから少し上から下に向かってレイを飛ばして地面をチェック
        bool rayHit = Physics.Raycast(
            transform.position + Vector3.up * 0.1f,
            Vector3.down,
            m_groundCheckDistance
        );

        //地面にいるかどうかの判定
        if (m_characterController.isGrounded || rayHit)
        {
            //地面にいるときはタイマーをリセット
            m_groundTimer = m_groundBufferTime;
        }
        else
        {
            //地面にいないときはタイマーを減らす
            m_groundTimer -= Time.deltaTime;
        }

        //地面にいるとみなすかどうか
        m_isGrounded = m_groundTimer > 0f;
    }


    void OnEnable()
    {
        GameScene.OnGameStart += EnableInput;
		GameScene.OnGameStop += DisableInput;
    }

    void OnDisable()
    {
        GameScene.OnGameStart -= EnableInput;
		GameScene.OnGameStop -= DisableInput;
    }

    void EnableInput()
    {
        m_isInputEnabled = true;
        m_pov.enabled = true;
    }

    void DisableInput()
    {
        m_isInputEnabled = false;

        //ゲーム終了したら足音止める
        m_walk.Stop();

    }
}

#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using static DisappearingFloor;

// DisappearingFloorクラスのカスタムエディタ(DisappearingFloorのインスペクターを置き換える)
[CustomEditor(typeof(DisappearingFloor))]

public class VanishingPlatformEditor : Editor
{
    //(SerializedPropertyはインスペクターをいじるなら使う(Unity経由で触るから安全))
    // プロパティの宣言
    SerializedProperty typeProp;
    SerializedProperty rideProp;
    SerializedProperty timeProp;

    private void OnEnable()
    {
        //serializedObjectは対象のスクリプトのインスペクターで表示されているオブジェクトを指す
        // プロパティの取得(スクリプトの変数を名前で取得してる)
        typeProp = serializedObject.FindProperty("m_disappearType");
        rideProp = serializedObject.FindProperty("m_rideBased");
        timeProp = serializedObject.FindProperty("m_timeBased");

    }

    public override void OnInspectorGUI()
    {
        // 対象のスクリプトのインスペクターで表示されているオブジェクトを更新
        serializedObject.Update();

        //EditorGUILayoutはエディタのGUIを作るためのクラス
        //PropertyFieldは型に応じたUIを自動で生成してくれる
        //タイプの選択肢を表示
        EditorGUILayout.PropertyField(typeProp);

        // スペースを空ける
        EditorGUILayout.Space();

        // タイプによって表示切り替え
        DisappearType type = (DisappearType)typeProp.enumValueIndex;

        switch (type)
        {
            case DisappearType.TimeBased:
                
                EditorGUILayout.LabelField("▼ Time Based Settings", EditorStyles.boldLabel);

                // TimeBasedの設定を表示
                EditorGUILayout.PropertyField(timeProp, true);
                break;

            case DisappearType.RideBased:

                EditorGUILayout.LabelField("▼ Ride Based Settings", EditorStyles.boldLabel);

                // RideBasedの設定を表示
                EditorGUILayout.PropertyField(rideProp, true);
                break;
        }

        // 変更を保存
        serializedObject.ApplyModifiedProperties();
    }
}
#endif
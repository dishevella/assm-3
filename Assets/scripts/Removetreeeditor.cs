using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(RemoveUnderwaterTrees))]
public class RemoveUnderwaterTreesEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        RemoveUnderwaterTrees script = (RemoveUnderwaterTrees)target;

        EditorGUILayout.Space();
        EditorGUILayout.HelpBox("点击下方按钮以删除所有水下的树木（仅在编辑器模式生效）。", MessageType.Info);

        if (GUILayout.Button("🪓 Remove Underwater Trees"))
        {
            if (Application.isPlaying)
            {
                Debug.LogWarning("⚠️ 此功能仅在编辑器模式生效。");
            }
            else
            {
                script.RemoveTreesUnderWater();
                Debug.Log("✅ 已执行 RemoveTreesUnderWater()");
            }
        }
    }
}


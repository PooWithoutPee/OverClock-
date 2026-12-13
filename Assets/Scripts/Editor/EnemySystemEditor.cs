using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(EnemySystem))]
public class EnemySystemEditor : Editor
{
    private const int ButtonsPerRow = 6;

    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        var enemySystem = (EnemySystem)target;
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Debug: Jump To Wave", EditorStyles.boldLabel);

        if (!Application.isPlaying)
        {
            EditorGUILayout.HelpBox("Enter Play mode to jump between waves. 'Debug Start Wave' above picks the wave a run starts on (0 = off).", MessageType.Info);
            return;
        }

        int lastWave = enemySystem.MaxRounds;
        EditorGUILayout.LabelField($"Current wave: {enemySystem.CurrentRound}/{lastWave}");

        if (GUILayout.Button($"Jump to wave {enemySystem.DebugJumpWaveValue}"))
            enemySystem.DebugJumpToWave(enemySystem.DebugJumpWaveValue);

        for (int rowStart = 1; rowStart <= lastWave; rowStart += ButtonsPerRow)
        {
            EditorGUILayout.BeginHorizontal();
            for (int wave = rowStart; wave < rowStart + ButtonsPerRow && wave <= lastWave; wave++)
            {
                string label = wave == lastWave ? $"{wave} (Boss)" : wave.ToString();
                if (GUILayout.Button(label)) enemySystem.DebugJumpToWave(wave);
            }
            EditorGUILayout.EndHorizontal();
        }

        // Inspectors only redraw on input, so force it to keep the wave counter live.
        Repaint();
    }
}

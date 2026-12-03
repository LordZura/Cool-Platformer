using UnityEngine;
using UnityEditor;

namespace CoolPlatformer
{
    [CustomEditor(typeof(PlayerStatsResetter))]
    public class PlayerStatsResetterEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            PlayerStatsResetter controller = (PlayerStatsResetter)target;

            if (GUILayout.Button("Reset Player Stats"))
            {
                controller.ResetPlayerStats();
            }
        }
    }
}
using UnityEditor;
using UnityEngine;

/// <summary>
/// Inspector button to regenerate the map while game is playing
/// </summary>
[CustomEditor(typeof(YTerrain))]
public class YTerrainEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        YTerrain yTerrain = (YTerrain)target;
        if (GUILayout.Button("Regenerate map"))
        {

            if (!Application.isPlaying)
            {
                Debug.LogError("You can not generate map while game is not running");
            }
            else
            {
                yTerrain.initiateMap();
            }
        }
    }
}
#if UNITY_EDITOR

using UnityEditor;
using UnityEngine;

using TileFramework.Unity.Mapping;

namespace TileFramework.Unity.Editor
{
    [CustomEditor(typeof(ElevationMapAsset))]
    public sealed class ElevationMapAssetEditor :
        UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            ElevationMapAsset asset =
                (ElevationMapAsset)target;


            DrawDefaultInspector();


            EditorGUILayout.Space();

            EditorGUILayout.LabelField(
                "Height Map",
                EditorStyles.boldLabel);


            for (int y = asset.Height - 1;
                 y >= 0;
                 y--)
            {
                EditorGUILayout.BeginHorizontal();

                for (int x = 0;
                     x < asset.Width;
                     x++)
                {
                    int current =
                        asset.GetHeight(
                            x,
                            y);

                    int value =
                        EditorGUILayout.IntField(
                            current,
                            GUILayout.Width(40));

                    if (value != current)
                    {
                        Undo.RecordObject(
                            asset,
                            "Change Tile Height");

                        asset.SetHeight(
                            x,
                            y,
                            value);

                        EditorUtility.SetDirty(
                            asset);
                    }
                }

                EditorGUILayout.EndHorizontal();
            }


            EditorGUILayout.Space();

            if (GUILayout.Button(
                    "Reset Heights"))
            {
                Undo.RecordObject(
                    asset,
                    "Reset Tile Heights");

                for (int y = 0;
                     y < asset.Height;
                     y++)
                {
                    for (int x = 0;
                         x < asset.Width;
                         x++)
                    {
                        asset.SetHeight(
                            x,
                            y,
                            0);
                    }
                }

                EditorUtility.SetDirty(
                    asset);
            }
        }
    }
}

#endif
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// UIの仮組み（Title シーンへの反映）。Title シーンに置いた UI_Title の上書きを外して、プレハブ（UiMock_Title で見ている見た目）と同じにする
/// </summary>
public static partial class UiMockBuilder
{
    private const string TitleScenePathInGame = "Assets/Scenes/Title.unity";

    /// <summary>
    /// 外さずに残す上書き（シーンでのつなぎ込みと、画面全体の置き方）。この名前で始まるものは残す
    /// </summary>
    private static readonly string[] KeptTitleOverridePrefixes =
    {
        "_onStartRequested",
        "m_Name",
        "m_AdditionalShaderChannelsFlag"
    };

    /// <summary>
    /// 一番上（UI_Title そのもの）の置き方の上書きは残す
    /// </summary>
    private static readonly string[] KeptRootTransformProperties =
    {
        "m_Pivot", "m_AnchorMax", "m_AnchorMin", "m_SizeDelta", "m_AnchoredPosition",
        "m_LocalPosition", "m_LocalRotation", "m_LocalScale", "m_LocalEulerAnglesHint"
    };

    /// <summary>
    /// Title シーンの UI_Title から、見た目の上書き（文字の書体や色・キャラや枠の位置など）と、もう無い部品への上書きを外して、プレハブと同じ見た目にする。
    /// ゲームスタートで呼ぶ処理（On Start Requested）と、UI_Title そのものの置き方は残す
    /// </summary>
    [MenuItem(UiMockMenu.ApplyMockToTitleScene, false, UiMockMenu.ApplyMockToTitleScenePriority)]
    public static void ApplyMockToTitleScene()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
        {
            return;
        }

        Scene scene = SceneManager.GetSceneByPath(TitleScenePathInGame);
        bool wasOpen = scene.isLoaded;

        if (!wasOpen)
        {
            scene = EditorSceneManager.OpenScene(TitleScenePathInGame, OpenSceneMode.Additive);
        }

        GameObject titlePrefab = AssetDatabase.LoadAssetAtPath<GameObject>(TitlePrefabPath);
        int removedCount = 0;
        int instanceCount = 0;

        foreach (GameObject root in scene.GetRootGameObjects())
        {
            if (!PrefabUtility.IsAnyPrefabInstanceRoot(root) || PrefabUtility.GetCorrespondingObjectFromSource(root) != titlePrefab)
            {
                continue;
            }

            removedCount += RemoveTitleOverrides(root, titlePrefab);
            instanceCount++;
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        if (!wasOpen)
        {
            EditorSceneManager.CloseScene(scene, true);
        }

        Debug.Log($"Title シーンの UI_Title（{instanceCount} 個）から、上書きを {removedCount} 件外して、プレハブと同じ見た目にしました");
    }

    /// <summary>
    /// UI_Title の上書きのうち、残すもの以外を外す
    /// </summary>
    /// <param name="instanceRoot">シーンに置いた UI_Title</param>
    /// <param name="titlePrefab">UI_Title のプレハブ</param>
    /// <returns>外した上書きの数</returns>
    private static int RemoveTitleOverrides(GameObject instanceRoot, GameObject titlePrefab)
    {
        PropertyModification[] modifications = PrefabUtility.GetPropertyModifications(instanceRoot);
        Object prefabRootTransform = titlePrefab.transform;
        List<PropertyModification> kept = modifications.Where(m => IsKeptTitleOverride(m, prefabRootTransform)).ToList();

        PrefabUtility.SetPropertyModifications(instanceRoot, kept.ToArray());
        return modifications.Length - kept.Count;
    }

    /// <summary>
    /// 残す上書きか
    /// </summary>
    /// <param name="modification">上書き</param>
    /// <param name="prefabRootTransform">プレハブの一番上の Transform</param>
    /// <returns>残すなら true</returns>
    private static bool IsKeptTitleOverride(PropertyModification modification, Object prefabRootTransform)
    {
        // もう無い部品への上書きは外す
        if (modification.target == null)
        {
            return false;
        }

        if (KeptTitleOverridePrefixes.Any(prefix => modification.propertyPath.StartsWith(prefix)))
        {
            return true;
        }

        return modification.target == prefabRootTransform
            && KeptRootTransformProperties.Any(property => modification.propertyPath.StartsWith(property));
    }
}

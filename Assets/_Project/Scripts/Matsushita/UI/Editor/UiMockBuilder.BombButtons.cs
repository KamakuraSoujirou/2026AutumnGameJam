using System;
using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// UIの仮組み（爆弾の部品の位置合わせ）。タイトルと試合画面の爆弾のボタン・ランプ・コードを、本体の絵に合わせ直す
/// </summary>
public static partial class UiMockBuilder
{
    private const string DiamondPrefix = "Diamond_";

    /// <summary>
    /// すでにあるタイトルと試合画面のプレハブの、爆弾のひし形ボタンの位置と、絵の中のひし形の中心（ピボット）、ランプとコードの位置を合わせ直す。
    /// 作り直さずにその場で直すので、ほかの部分や参照は変わらない
    /// </summary>
    [MenuItem(UiMockMenu.AlignBombButtons, false, UiMockMenu.AlignBombButtonsPriority)]
    public static void AlignBombButtons()
    {
        int count = 0;
        count += EditPrefab(TitlePrefabPath, AlignTitleBombButtons);
        count += EditPrefab(GamePrefabPath, AlignGameBombButtons);
        Debug.Log($"爆弾の部品を {count} 個、本体の絵に合わせました");
    }

    /// <summary>
    /// プレハブを開いて直し、保存する
    /// </summary>
    /// <param name="path">プレハブの場所</param>
    /// <param name="edit">直す処理（直した数を返す）</param>
    /// <returns>直した数（プレハブがなければ 0）</returns>
    private static int EditPrefab(string path, Func<GameObject, int> edit)
    {
        if (!File.Exists(path))
        {
            return 0;
        }

        GameObject contents = PrefabUtility.LoadPrefabContents(path);

        try
        {
            int count = edit(contents);

            if (count > 0)
            {
                PrefabUtility.SaveAsPrefabAsset(contents, path);
            }

            return count;
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(contents);
        }
    }

    /// <summary>
    /// タイトルの爆弾のボタン（SwitchTop など）を合わせる
    /// </summary>
    /// <param name="root">プレハブの一番上</param>
    /// <returns>直したボタンの数</returns>
    private static int AlignTitleBombButtons(GameObject root)
    {
        Transform parts = FindDescendant(root.transform, "TitleBombParts");

        if (parts == null)
        {
            return 0;
        }

        string[] names = { "SwitchTop", "SwitchLeft", "SwitchRight", "SwitchBottom" };
        Vector2[] vertices = { BombVertexTop, BombVertexLeft, BombVertexRight, BombVertexBottom };
        return AlignButtons(parts, names, vertices, null) + PlaceLamp(parts, "Lamp");
    }

    /// <summary>
    /// 試合画面の爆弾のボタン（WireUp/Button など）を合わせる
    /// </summary>
    /// <param name="root">プレハブの一番上</param>
    /// <returns>直したボタンの数</returns>
    private static int AlignGameBombButtons(GameObject root)
    {
        // 方向の「上」のボタンは画面の下の頂点、「下」のボタンは画面の上の頂点にある（入れ替えてある）
        string[] names = { "WireDown", "WireLeft", "WireRight", "WireUp" };
        Vector2[] vertices = { BombVertexTop, BombVertexLeft, BombVertexRight, BombVertexBottom };
        Transform first = FindDescendant(root.transform, names[0]);

        if (first == null)
        {
            return 0;
        }

        int count = AlignButtons(first.parent, names, vertices, "Button");
        count += PlaceLamp(first.parent, "LampOn") + PlaceLamp(first.parent, "LampOff");

        foreach (UiWire wire in root.GetComponentsInChildren<UiWire>(true))
        {
            PlaceCodeVisuals(wire);
            count++;
        }

        return count;
    }

    /// <summary>
    /// ランプを X字の中心に置く
    /// </summary>
    /// <param name="parent">ランプがある親</param>
    /// <param name="lampName">ランプの名前</param>
    /// <returns>置いたら 1、見つからなければ 0</returns>
    private static int PlaceLamp(Transform parent, string lampName)
    {
        RectTransform lamp = parent.Find(lampName) as RectTransform;

        if (lamp == null)
        {
            return 0;
        }

        Vector2 center = ArtPoint(BombLampCenter);
        float size = BombLampArtSize * BombArtScale;
        lamp.anchoredPosition = new Vector2(center.x, -center.y);
        lamp.sizeDelta = new Vector2(size, size);
        return 1;
    }

    /// <summary>
    /// ボタンを X字の頂点に置き、中のひし形の絵のピボットを、絵の中のひし形の中心に合わせる
    /// </summary>
    /// <param name="parent">ボタン（または配線）が並んでいる親</param>
    /// <param name="names">ボタン（または配線）の名前。画面の上・左・右・下の順</param>
    /// <param name="vertices">本体の絵の上の頂点。names と同じ順</param>
    /// <param name="buttonChildName">ボタンが names の子にあるときの名前。names そのものがボタンなら null</param>
    /// <returns>直したボタンの数</returns>
    private static int AlignButtons(Transform parent, string[] names, Vector2[] vertices, string buttonChildName)
    {
        int count = 0;

        for (int i = 0; i < names.Length; i++)
        {
            Transform target = parent.Find(names[i]);

            if (target != null && buttonChildName != null)
            {
                target = target.Find(buttonChildName);
            }

            if (target == null)
            {
                continue;
            }

            RectTransform button = (RectTransform)target;
            Vector2 center = ArtPoint(vertices[i]);
            button.anchoredPosition = new Vector2(center.x, -center.y);
            AlignDiamondPivots(button);
            count++;
        }

        return count;
    }

    /// <summary>
    /// ボタンの中のひし形の絵（Diamond_色）のピボットと、仮の四角（Quad）の位置を、絵の中のひし形の中心に合わせる
    /// </summary>
    /// <param name="button">ボタン</param>
    private static void AlignDiamondPivots(RectTransform button)
    {
        foreach (RectTransform child in button)
        {
            bool isArtTabLeft;

            if (child.name.StartsWith(DiamondPrefix))
            {
                int colorIndex = Array.IndexOf(WireNames, child.name.Substring(DiamondPrefix.Length));

                if (colorIndex < 0)
                {
                    continue;
                }

                isArtTabLeft = ButtonTabIsLeft[colorIndex];
            }
            else if (child.name == "Tint_Art")
            {
                isArtTabLeft = false;
            }
            else
            {
                continue;
            }

            Vector2 diamondCenter = GetDiamondCenter(isArtTabLeft);
            child.pivot = new Vector2(diamondCenter.x, 1f - diamondCenter.y);
            child.anchoredPosition = Vector2.zero;

            RectTransform quad = child.Find("Quad") as RectTransform;

            if (quad != null)
            {
                quad.anchoredPosition = new Vector2(ButtonBoxSize * diamondCenter.x, -ButtonBoxSize * diamondCenter.y);
            }
        }
    }
}

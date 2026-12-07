using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEngine;

/// <summary>
/// UIの仮組み（ボタンと文字の絵）。タイトルロゴ（白い縁取り）・選択肢ボタン・ゲームスタートボタン・「WIN」「LOSE」の絵を入れる
/// </summary>
public static partial class UiMockBuilder
{
    private const string UiArtFolder = ArtFolder + "/UI";
    private const string RulesTabArtId = "UI-28";

    // ゲームスタートボタンの絵（686×239）に合わせた大きさと位置（1920×1080 の左上から。横は画面の真ん中）
    private const float StartButtonWidth = 430f;
    private const float StartButtonHeight = 150f;
    private const float StartButtonY = 920f;

    // ボタンの文字は、絵の黄色い部分（左寄り。右の網点にかからない所）に置く
    private const float StartLabelX = 34f;
    private const float StartLabelY = 22f;
    private const float StartLabelWidth = 300f;
    private const float StartLabelHeight = 100f;
    private const float StartLabelMaxFontSize = 52f;

    /// <summary>未選択の選択肢ボタンは、選択中の絵を半分透けさせて使う</summary>
    private static readonly Color ChipOffArtColor = new Color(1f, 1f, 1f, 0.5f);

    /// <summary>素材IDと、入れる絵のファイル名（Art/UI の中。拡張子なし）</summary>
    private static readonly Dictionary<string, string> ButtonArtAssignments = new Dictionary<string, string>
    {
        { "ART-14", "UI_Title_White" },
        { "UI-01", "UI_SwitchBASIC" },
        { "UI-03", "UI_STARTSwitch" },
        { "ART-22", "UI_WIN" },
        { "ART-23", "UI_LOSE" }
    };

    /// <summary>
    /// タイトルロゴ（白い縁取り）・選択肢ボタン・ゲームスタートボタン・「WIN」「LOSE」の絵を UiSkin に入れ、タイトルとリザルトのプレハブに反映する。
    /// ルールのタブは選択肢ボタンの絵を使わないよう別の素材ID（UI-28）にし、未選択の選択肢ボタンは選択中の絵を薄くして使う。
    /// 作り直さずにその場で直すので、Title シーン側の設定は外れない
    /// </summary>
    [MenuItem(UiMockMenu.ApplyButtonArt, false, UiMockMenu.ApplyButtonArtPriority)]
    public static void ApplyButtonArt()
    {
        UiSkin skin = LoadOrCreateSkin();
        int assignedCount = AssignButtonArt(skin);

        int editedCount = EditPrefab(TitlePrefabPath, FitTitleToButtonArt);
        editedCount += EditPrefab(ResultPrefabPath, ApplySkinOnly);
        Debug.Log($"ロゴ・ボタン・勝ち負けの文字の絵を {assignedCount} 枚入れて、プレハブ {editedCount} 個に反映しました");
    }

    /// <summary>
    /// 決まった絵を UiSkin に入れ、探すファイル名もその絵の名前にする
    /// </summary>
    /// <param name="skin">素材の表</param>
    /// <returns>入れた枚数</returns>
    private static int AssignButtonArt(UiSkin skin)
    {
        int count = 0;

        foreach (KeyValuePair<string, string> pair in ButtonArtAssignments)
        {
            string path = $"{UiArtFolder}/{pair.Value}.png";
            EnsureSpriteImport(path);
            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            UiSkinEntry entry = skin.FindEntry(pair.Key);

            if (sprite == null || entry == null)
            {
                Debug.LogWarning($"絵を入れられませんでした：{pair.Key} ← {path}");
                continue;
            }

            entry.Sprite = sprite;
            skin.UpdateFileName(pair.Key, pair.Value.ToLowerInvariant());
            count++;
        }

        EditorUtility.SetDirty(skin);
        AssetDatabase.SaveAssets();
        return count;
    }

    /// <summary>
    /// タイトルを絵に合わせる：ルールのタブの素材IDを分け、未選択の選択肢ボタンに代わりの絵を指定し、ゲームスタートボタンを絵の形にする。
    /// ゲームスタートの後ろの青い枠は消す（選んでいる間は UiTitleView がボタンを大きく・明るくする）
    /// </summary>
    /// <param name="root">プレハブの一番上</param>
    /// <returns>直したら 1</returns>
    private static int FitTitleToButtonArt(GameObject root)
    {
        Transform tab = FindDescendant(root.transform, "Tab");

        if (tab != null && tab.GetComponent<UiArtSlot>() != null)
        {
            SetArtId(tab.GetComponent<UiArtSlot>(), RulesTabArtId);
        }

        foreach (UiChip chip in root.GetComponentsInChildren<UiChip>(true))
        {
            Transform off = chip.transform.Find("Off");

            if (off != null && off.GetComponent<UiArtSlot>() != null)
            {
                SetArtFallback((RectTransform)off, "UI-01", ChipOffArtColor);
            }
        }

        Transform screen = root.transform.Find("Screen");
        LayoutStartButton((RectTransform)screen.Find("StartButton"));
        DestroyChildIfExists(screen, "StartFocusFrame");
        SetTopLeftY((RectTransform)screen.Find("Subtitle"), TitleSubtitleY);

        root.GetComponent<UiSkinApplier>().ApplyAll();
        return 1;
    }

    /// <summary>
    /// ゲームスタートボタンを、ボタンの絵の形に合わせる。選んでいる間に真ん中から大きくなるよう、ピボットは真ん中にする
    /// </summary>
    /// <param name="button">ゲームスタートボタン</param>
    private static void LayoutStartButton(RectTransform button)
    {
        button.pivot = new Vector2(0.5f, 0.5f);
        button.anchoredPosition = new Vector2(ScreenWidth * 0.5f, -(StartButtonY + StartButtonHeight * 0.5f));
        button.sizeDelta = new Vector2(StartButtonWidth, StartButtonHeight);

        RectTransform label = (RectTransform)button.Find("Label");
        SetTopLeftRect(label, StartLabelX, StartLabelY, StartLabelWidth, StartLabelHeight);
        TextMeshProUGUI text = label.GetComponent<TextMeshProUGUI>();
        text.enableAutoSizing = true;
        text.fontSizeMin = 24f;
        text.fontSizeMax = StartLabelMaxFontSize;
    }

    /// <summary>
    /// UiSkin の中身をプレハブに反映するだけ
    /// </summary>
    /// <param name="root">プレハブの一番上</param>
    /// <returns>反映したら 1、UiSkinApplier がなければ 0</returns>
    private static int ApplySkinOnly(GameObject root)
    {
        UiSkinApplier applier = root.GetComponent<UiSkinApplier>();

        if (applier == null)
        {
            return 0;
        }

        applier.ApplyAll();
        return 1;
    }

    /// <summary>
    /// 絵の差し込み口の素材IDを変える
    /// </summary>
    /// <param name="slot">絵の差し込み口</param>
    /// <param name="artId">新しい素材ID</param>
    private static void SetArtId(UiArtSlot slot, string artId)
    {
        SerializedObject serialized = new SerializedObject(slot);
        serialized.FindProperty("_artId").stringValue = artId;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }
}

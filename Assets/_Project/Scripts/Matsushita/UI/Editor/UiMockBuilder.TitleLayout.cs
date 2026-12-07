using System.IO;
using TMPro;
using UnityEditor;
using UnityEngine;

/// <summary>
/// UIの仮組み（タイトルのメニューの配置）。対戦設定メニューと操作メニューの中身を、枠の絵（UI-04・UI-04b）の内側に収める
/// </summary>
public static partial class UiMockBuilder
{
    // 対戦設定メニュー（座標は 1920×1080 の左上から。枠の絵は (40,304) に 462×560 で、内側の左は x=71〜88、右上は斜めに欠けている）
    private const float SettingsPanelX = 44f;
    private const float SettingsPanelY = 345f;
    private const float SettingsPanelWidth = 400f;
    private const float SettingsPanelHeight = 452f;
    private const float SettingsRowX = 44f;
    private const float SettingsRowPitch = 112f;
    private const float SettingsRowWidth = 356f;
    private const float SettingsRowHeight = 100f;
    private const float SettingsFirstRowWidth = 238f;
    private const float SettingsRowPadding = 10f;
    private const float SettingsLabelY = 6f;
    private const float SettingsLabelHeight = 34f;
    private const float SettingsChipY = 46f;
    private const float SettingsChipWidth = 100f;
    private const float SettingsChipHeight = 44f;
    private const float SettingsChipGap = 12f;
    private const int SettingsRowCount = 4;

    // 操作メニュー（枠の絵は (1224,293) に 613×227 で、左上が斜めに欠け、右の辺は下ほど内側に入る）
    private const float ControlsHeadingY = 232f;
    private const float ControlsLabelX = 50f;
    private const float ControlsLabelWidth = 160f;
    private const float ControlsFirstChipX = 220f;
    private const float ControlsSecondChipX = 332f;
    private const float ControlsChipWidth = 96f;
    private const float ControlsWideChipWidth = 140f;
    private const float ControlsChipHeight = 44f;
    private const float ControlsMoveRowY = 31f;
    private const float ControlsDefuseRowY = 111f;

    private const float TitleSubtitleY = 858f;

    /// <summary>
    /// すでにあるタイトルのプレハブの、対戦設定メニューと操作メニューの中身を枠の内側に収め、「あと10秒」の読み上げの行を消す。
    /// 作り直さずにその場で直すので、Title シーン側の設定は外れない
    /// </summary>
    [MenuItem(UiMockMenu.FitTitleMenus, false, UiMockMenu.FitTitleMenusPriority)]
    public static void FitTitleMenusInFrames()
    {
        if (!File.Exists(TitlePrefabPath))
        {
            Debug.LogWarning("UI_Title.prefab がありません。先に「画面を作り直す → タイトル」を実行してください");
            return;
        }

        GameObject contents = PrefabUtility.LoadPrefabContents(TitlePrefabPath);

        try
        {
            RectTransform screen = (RectTransform)contents.transform.Find("Screen");
            RectTransform settingsPanel = (RectTransform)screen.Find("SettingsPanel");
            RectTransform controlsPanel = (RectTransform)screen.Find("ControlsPanel");

            // 読み上げの行（5行目）より後ろを消す
            for (int i = settingsPanel.childCount - 1; i >= 0; i--)
            {
                Transform child = settingsPanel.GetChild(i);

                if (child.name.StartsWith("Row") && int.TryParse(child.name.Substring(3), out int index) && index >= SettingsRowCount)
                {
                    Object.DestroyImmediate(child.gameObject);
                }
            }

            UiOptionRow[] rows = new UiOptionRow[SettingsRowCount];

            for (int i = 0; i < SettingsRowCount; i++)
            {
                RectTransform row = (RectTransform)settingsPanel.Find($"Row{i}");
                rows[i] = row.GetComponent<UiOptionRow>();
                LayoutOptionRow(row, i);
            }

            SetObjectArray(contents.GetComponent<UiTitleView>(), "_rows", rows);
            SetTopLeftRect(settingsPanel, SettingsPanelX, SettingsPanelY, SettingsPanelWidth, SettingsPanelHeight);
            LayoutControlsMenu(screen, controlsPanel);
            SetTopLeftY((RectTransform)screen.Find("Subtitle"), TitleSubtitleY);

            PrefabUtility.SaveAsPrefabAsset(contents, TitlePrefabPath);
            Debug.Log("タイトルのメニューを枠の内側に収め、読み上げの行を消しました");
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(contents);
        }
    }

    /// <summary>
    /// 対戦設定の1行の中身（見出しと選択肢）を並べ直す。1行目は枠の右上が欠けているので幅を狭くする
    /// </summary>
    /// <param name="row">行</param>
    /// <param name="index">上から何行目か（0 から）</param>
    private static void LayoutOptionRow(RectTransform row, int index)
    {
        float width = index == 0 ? SettingsFirstRowWidth : SettingsRowWidth;
        SetTopLeftRect(row, SettingsRowX, index * SettingsRowPitch, width, SettingsRowHeight);

        RectTransform label = (RectTransform)row.Find("Label");
        SetTopLeftRect(label, SettingsRowPadding, SettingsLabelY, width - SettingsRowPadding * 2f, SettingsLabelHeight);

        for (int i = 0; ; i++)
        {
            RectTransform chip = row.Find($"Chip{i}") as RectTransform;

            if (chip == null)
            {
                break;
            }

            float x = SettingsRowPadding + i * (SettingsChipWidth + SettingsChipGap);
            SetTopLeftRect(chip, x, SettingsChipY, SettingsChipWidth, SettingsChipHeight);
            FitChipLabel(chip);
        }
    }

    /// <summary>
    /// 操作メニューの見出し・文字・キーの表示を、枠の内側に並べ直す
    /// </summary>
    /// <param name="screen">1920×1080 の土台</param>
    /// <param name="panel">操作メニューの中身</param>
    private static void LayoutControlsMenu(RectTransform screen, RectTransform panel)
    {
        SetTopLeftY((RectTransform)screen.Find("ControlsHeading"), ControlsHeadingY);

        SetTopLeftRect((RectTransform)panel.Find("MoveLabel"), ControlsLabelX, ControlsMoveRowY, ControlsLabelWidth, ControlsChipHeight);
        SetTopLeftRect((RectTransform)panel.Find("MoveP1"), ControlsFirstChipX, ControlsMoveRowY, ControlsChipWidth, ControlsChipHeight);
        SetTopLeftRect((RectTransform)panel.Find("MoveP2"), ControlsSecondChipX, ControlsMoveRowY, ControlsChipWidth, ControlsChipHeight);

        SetTopLeftRect((RectTransform)panel.Find("DefuseLabel"), ControlsLabelX, ControlsDefuseRowY, ControlsLabelWidth, ControlsChipHeight);
        SetTopLeftRect((RectTransform)panel.Find("DefuseP1"), ControlsFirstChipX, ControlsDefuseRowY, ControlsChipWidth, ControlsChipHeight);
        SetTopLeftRect((RectTransform)panel.Find("DefuseP2"), ControlsSecondChipX, ControlsDefuseRowY, ControlsWideChipWidth, ControlsChipHeight);

        foreach (string chipName in new[] { "MoveP1", "MoveP2", "DefuseP1", "DefuseP2" })
        {
            FitChipLabel((RectTransform)panel.Find(chipName));
        }

        foreach (string labelName in new[] { "MoveLabel", "DefuseLabel" })
        {
            TextMeshProUGUI text = panel.Find(labelName).GetComponent<TextMeshProUGUI>();
            text.enableAutoSizing = true;
            text.fontSizeMin = 14f;
            text.fontSizeMax = 22f;
        }
    }

    /// <summary>
    /// 選択肢のボタンの文字を、ボタンの大きさに合わせる
    /// </summary>
    /// <param name="chip">選択肢のボタン</param>
    private static void FitChipLabel(RectTransform chip)
    {
        RectTransform label = chip.Find("Label") as RectTransform;

        if (label != null)
        {
            SetTopLeftRect(label, 0f, 0f, chip.sizeDelta.x, chip.sizeDelta.y);
        }
    }

    /// <summary>
    /// 左上を基準にした四角の位置と大きさを決める（座標は親の左上から、下向きが正）
    /// </summary>
    /// <param name="rect">動かす四角</param>
    /// <param name="x">左からの位置</param>
    /// <param name="y">上からの位置</param>
    /// <param name="width">幅</param>
    /// <param name="height">高さ</param>
    private static void SetTopLeftRect(RectTransform rect, float x, float y, float width, float height)
    {
        rect.anchoredPosition = new Vector2(x, -y);
        rect.sizeDelta = new Vector2(width, height);
    }

    /// <summary>
    /// 左上を基準にした四角の、上からの位置だけを変える
    /// </summary>
    /// <param name="rect">動かす四角</param>
    /// <param name="y">上からの位置</param>
    private static void SetTopLeftY(RectTransform rect, float y)
    {
        rect.anchoredPosition = new Vector2(rect.anchoredPosition.x, -y);
    }
}

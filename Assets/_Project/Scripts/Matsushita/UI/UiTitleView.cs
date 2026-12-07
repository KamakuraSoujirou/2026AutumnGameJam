using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// タイトル画面の表示。対戦設定の4行とゲームスタートのどれを選んでいるかを管理する。マウスのクリックも受け付ける
/// </summary>
public class UiTitleView : MonoBehaviour
{
    private const int ModeRow = 0;
    private const int CpuLevelRow = 1;
    private const int WinRow = 2;
    private const int ShortenRow = 3;
    private const float DisabledAlpha = 0.35f;
    private const float StartFocusedScale = 1.08f;
    private const float StartPulseAmplitude = 0.03f;
    private const float StartPulseSpeed = 6f;
    private const float StartScaleFollowSpeed = 12f;
    private const float StartUnfocusedBrightness = 0.75f;

    [SerializeField, Tooltip("対戦設定の行（上から：モード、CPUの強さ、勝利条件、時間短縮）")] private UiOptionRow[] _rows;
    [SerializeField, Tooltip("CPUの強さの行。2人対戦のときは薄くする")] private CanvasGroup _cpuLevelGroup;
    [SerializeField, Tooltip("ゲームスタートのボタン（マウスで押す用）")] private Button _startButton;
    [SerializeField, Tooltip("ルールの飛び出すタブ")] private UiRulesTab _rulesTab;

    private int _focusIndex;
    private Transform _startButtonTransform;
    private Graphic[] _startButtonGraphics;

    /// <summary>
    /// ゲームスタートがマウスでクリックされたときに呼ばれる
    /// </summary>
    public event Action StartClicked;

    /// <summary>
    /// CPU対戦を選んでいるか
    /// </summary>
    public bool IsCpuMode => _rows[ModeRow].SelectedIndex == 1;

    /// <summary>
    /// CPUの強さ（0：やさしい、1：ふつう、2：つよい）
    /// </summary>
    public int CpuLevel => _rows[CpuLevelRow].SelectedIndex;

    /// <summary>
    /// 何本先取で勝ちか
    /// </summary>
    public int WinsToMatch => _rows[WinRow].SelectedIndex == 0 ? 2 : 3;

    /// <summary>
    /// パス10回目から持ち時間を短くするか
    /// </summary>
    public bool IsShortenEnabled => _rows[ShortenRow].SelectedIndex == 0;

    /// <summary>
    /// ゲームスタートを選んでいるか
    /// </summary>
    public bool IsStartFocused => _focusIndex == _rows.Length;

    /// <summary>
    /// ルールのタブを開いているか（開いている間は、設定の操作とゲームスタートを止める）
    /// </summary>
    public bool IsRulesOpen => _rulesTab != null && _rulesTab.IsOpen;

    /// <summary>
    /// マウスでクリックできるように準備する
    /// </summary>
    private void Awake()
    {
        UiEventSystem.Ensure();

        for (int i = 0; i < _rows.Length; i++)
        {
            int rowIndex = i;
            _rows[i].OptionClicked += _ => OnOptionClicked(rowIndex);
        }

        _startButton.onClick.AddListener(OnStartClicked);
        _startButtonTransform = _startButton.transform;
        _startButtonGraphics = _startButton.GetComponentsInChildren<Graphic>(true);
    }

    /// <summary>
    /// ゲームスタートを選んでいる間は、ボタンを大きくして脈打たせる。選んでいないときは元の大きさに戻す
    /// </summary>
    private void Update()
    {
        float targetScale = 1f;

        if (IsStartFocused && !IsRulesOpen)
        {
            targetScale = StartFocusedScale + StartPulseAmplitude * Mathf.Sin(Time.unscaledTime * StartPulseSpeed);
        }

        float scale = Mathf.Lerp(_startButtonTransform.localScale.x, targetScale, 1f - Mathf.Exp(-StartScaleFollowSpeed * Time.unscaledDeltaTime));
        _startButtonTransform.localScale = new Vector3(scale, scale, 1f);
    }

    /// <summary>
    /// 最初はゲームスタートを選んだ状態にする
    /// </summary>
    private void Start()
    {
        _focusIndex = _rows.Length;
        RefreshFocus();
        RefreshCpuLevelRow();
    }

    /// <summary>
    /// 選んでいる行を上下に動かす。2人対戦のときはCPUの強さを飛ばす
    /// </summary>
    /// <param name="delta">上なら -1、下なら 1</param>
    public void MoveFocus(int delta)
    {
        if (IsRulesOpen)
        {
            return;
        }

        int next = Mathf.Clamp(_focusIndex + delta, 0, _rows.Length);

        if (next == CpuLevelRow && !IsCpuMode)
        {
            next = Mathf.Clamp(next + delta, 0, _rows.Length);
        }

        if (next != _focusIndex)
        {
            SoundPlayer.PlaySe(SoundId.Cursor);
        }

        _focusIndex = next;
        RefreshFocus();
    }

    /// <summary>
    /// 勝利条件と時間短縮の行を、渡されたルールに合わせて選び直す（タイトルに戻ってきたときに、前に選んだ値を出す用）
    /// </summary>
    /// <param name="winsToMatch">何本先取か（3以上なら「3本先取」、それ以外は「2本先取」を選ぶ）</param>
    /// <param name="isShortenEnabled">時間短縮を使うか</param>
    public void SelectMatchRules(int winsToMatch, bool isShortenEnabled)
    {
        _rows[WinRow].Select(winsToMatch >= 3 ? 1 : 0);
        _rows[ShortenRow].Select(isShortenEnabled ? 0 : 1);
    }

    /// <summary>
    /// 選んでいる行の選択肢を左右に動かす
    /// </summary>
    /// <param name="delta">左なら -1、右なら 1</param>
    public void ChangeOption(int delta)
    {
        if (IsStartFocused || IsRulesOpen)
        {
            return;
        }

        int before = _rows[_focusIndex].SelectedIndex;
        _rows[_focusIndex].Move(delta);

        if (_rows[_focusIndex].SelectedIndex != before)
        {
            SoundPlayer.PlaySe(SoundId.Cursor);
        }

        RefreshCpuLevelRow();
    }

    /// <summary>
    /// ルールのタブを開閉する（タブがなければ何もしない）
    /// </summary>
    public void ToggleRules()
    {
        if (_rulesTab != null)
        {
            _rulesTab.Toggle();
        }
    }

    /// <summary>
    /// ルールのタブを閉じる（タブがなければ何もしない）
    /// </summary>
    public void CloseRules()
    {
        if (_rulesTab != null)
        {
            _rulesTab.Close();
        }
    }

    /// <summary>
    /// クリックされた選択肢の行を、選んでいる行にする（選択肢を変える処理は行の側で済んでいる）
    /// </summary>
    /// <param name="rowIndex">クリックされた行の番号</param>
    private void OnOptionClicked(int rowIndex)
    {
        SoundPlayer.PlaySe(SoundId.Cursor);
        _focusIndex = rowIndex;
        RefreshFocus();
        RefreshCpuLevelRow();
        UiEventSystem.ClearSelection();
    }

    /// <summary>
    /// ゲームスタートがクリックされたので、ゲームスタートを選んだ状態にして知らせる
    /// </summary>
    private void OnStartClicked()
    {
        _focusIndex = _rows.Length;
        RefreshFocus();
        UiEventSystem.ClearSelection();
        StartClicked?.Invoke();
    }

    /// <summary>
    /// 選んでいる行にだけ枠を出す。ゲームスタートは、選んでいるときだけ明るくする（選んでいないときは少し暗くする）
    /// </summary>
    private void RefreshFocus()
    {
        for (int i = 0; i < _rows.Length; i++)
        {
            _rows[i].SetFocused(i == _focusIndex);
        }

        float brightness = IsStartFocused ? 1f : StartUnfocusedBrightness;
        Color tint = new Color(brightness, brightness, brightness, 1f);

        foreach (Graphic graphic in _startButtonGraphics)
        {
            graphic.canvasRenderer.SetColor(tint);
        }
    }

    /// <summary>
    /// 2人対戦のときは、CPUの強さの行を薄くして、クリックも効かなくする
    /// </summary>
    private void RefreshCpuLevelRow()
    {
        _cpuLevelGroup.alpha = IsCpuMode ? 1f : DisabledAlpha;
        _cpuLevelGroup.interactable = IsCpuMode;
    }
}

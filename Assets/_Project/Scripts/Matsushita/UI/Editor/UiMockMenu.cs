/// <summary>
/// メニューバー「Tools/UI仮組」の項目の場所と並び順を、ひとまとめにしておく
/// （項目を足すときは、ここに道筋と並び順を足してから MenuItem で使う）
/// </summary>
public static class UiMockMenu
{
    private const string Root = "Tools/UI仮組/";
    private const string RebuildFolder = Root + "画面を作り直す（手で直した分は消える）/";
    private const string AddFolder = Root + "試合画面に部品を足す/";
    private const string ArtFolder = Root + "絵を差し替える/";
    private const string LegacyFolder = Root + "古いプレハブの更新（ふだんは使わない）/";
    private const string CheckFolder = Root + "確認用/";

    // 並び順は 11 以上あけると、メニューに区切り線が入る

    /// <summary>素材を割り当てて反映（いちばんよく使うので一番上）</summary>
    public const string AssignArt = Root + "素材を割り当てて反映";
    public const int AssignArtPriority = 0;

    /// <summary>タイトルのプレハブとテストシーンを作り直す</summary>
    public const string BuildTitle = RebuildFolder + "タイトル";
    public const int BuildTitlePriority = 20;

    /// <summary>試合画面のプレハブとテストシーンを作り直す</summary>
    public const string BuildGame = RebuildFolder + "試合画面";
    public const int BuildGamePriority = 21;

    /// <summary>リザルト画面のプレハブとテストシーンを作り直す</summary>
    public const string BuildResult = RebuildFolder + "リザルト画面";
    public const int BuildResultPriority = 22;

    /// <summary>試合画面に PC画面を足す</summary>
    public const string AddPcScreen = AddFolder + "PC画面";
    public const int AddPcScreenPriority = 40;

    /// <summary>試合画面にベルトの粒を足す</summary>
    public const string AddConveyor = AddFolder + "ベルトの粒";
    public const int AddConveyorPriority = 41;

    /// <summary>試合画面にクイックテキストを足す</summary>
    public const string AddQuickText = AddFolder + "クイックテキスト";
    public const int AddQuickTextPriority = 42;

    /// <summary>試合画面のキャラに勝ち顔を足す</summary>
    public const string AddWinFace = AddFolder + "キャラの勝ち顔";
    public const int AddWinFacePriority = 43;

    /// <summary>試合画面の導火線に絵を入れる（鎌倉）</summary>
    public const string AddFuseArt = AddFolder + "導火線の絵";
    public const int AddFuseArtPriority = 44;

    /// <summary>試合画面に爆発のエフェクトを足す（鎌倉）</summary>
    public const string AddExplosion = AddFolder + "爆発のエフェクト";
    public const int AddExplosionPriority = 45;

    /// <summary>試合画面の配線にコードの絵を入れる</summary>
    public const string AddCodeArt = AddFolder + "配線のコードの絵";
    public const int AddCodeArtPriority = 46;

    /// <summary>枠線の素材を反映する</summary>
    public const string ApplyWakusen = ArtFolder + "枠線の素材を反映";
    public const int ApplyWakusenPriority = 60;

    /// <summary>タイトルロゴ（白い縁取り）・選択肢ボタン・ゲームスタートボタン・「WIN」「LOSE」の絵を入れる</summary>
    public const string ApplyButtonArt = ArtFolder + "ロゴ・ボタン・勝ち負けの文字の絵を入れる";
    public const int ApplyButtonArtPriority = 64;

    /// <summary>P1 の立ち絵を新しい絵にする</summary>
    public const string ReplaceP1Art = ArtFolder + "P1の立ち絵を新しい絵にする";
    public const int ReplaceP1ArtPriority = 61;

    /// <summary>P2 の立ち絵を新しい絵にする</summary>
    public const string ReplaceP2Art = ArtFolder + "P2の立ち絵を新しい絵にする";
    public const int ReplaceP2ArtPriority = 62;

    /// <summary>タイトルの背景をラボにする</summary>
    public const string TitleLabBackground = ArtFolder + "タイトルの背景をラボにする";
    public const int TitleLabBackgroundPriority = 63;

    /// <summary>タイトルのルールをタブにする（古いプレハブ用）</summary>
    public const string TitleRulesTab = LegacyFolder + "タイトルのルールをタブにする";
    public const int TitleRulesTabPriority = 100;

    /// <summary>タイトルのメニューの中身を枠の内側に収め、読み上げの行を消す（古いプレハブ用）</summary>
    public const string FitTitleMenus = LegacyFolder + "タイトルのメニューを枠に収める";
    public const int FitTitleMenusPriority = 103;

    /// <summary>立ち絵と爆弾の本体を GameObject にする（古いプレハブ用）</summary>
    public const string ConvertToGameObject = LegacyFolder + "立ち絵と爆弾の本体をGameObjectにする";
    public const int ConvertToGameObjectPriority = 101;

    /// <summary>立ち絵をラフ絵に戻す（新しい絵が入る前の状態に戻すので注意）</summary>
    public const string ReplaceWithRoughArt = LegacyFolder + "立ち絵をラフ絵に戻す";
    public const int ReplaceWithRoughArtPriority = 102;

    /// <summary>タイトルと試合画面の爆弾のひし形ボタン・ランプ・コードを、本体の絵に合わせ直す（古いプレハブ用）</summary>
    public const string AlignBombButtons = LegacyFolder + "爆弾のボタン・ランプ・コードを本体の絵に合わせる";
    public const int AlignBombButtonsPriority = 104;

    /// <summary>Title シーンの UI_Title の上書きを外して、プレハブ（UiMock_Title の見た目）と同じにする</summary>
    public const string ApplyMockToTitleScene = Root + "タイトルのモックをTitleシーンに反映";
    public const int ApplyMockToTitleScenePriority = 10;

    /// <summary>ラフ絵を 2D オブジェクトで並べたシーンを作る</summary>
    public const string RoughScene = CheckFolder + "ラフ絵を2Dオブジェクトで並べる";
    public const int RoughScenePriority = 120;
}

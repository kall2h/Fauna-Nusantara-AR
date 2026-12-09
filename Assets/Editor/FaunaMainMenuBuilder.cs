#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.TextCore.LowLevel;
using UnityEngine.UI;
using TMPro;

public static class FaunaMainMenuBuilder
{
    private const string GenFolder = "Assets/UI_Generated";
    private const string IconsFolder = "Assets/Icons";
    private const string FontsFolder = "Assets/Fonts";
    private const string TmpFontsFolder = "Assets/Fonts/TMP";
    private const string ScenesFolder = "Assets/Scenes";

    private const string PreloadCharacters =
        "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789 " +
        ".,!?()-:/+%&'\"<>[]_@#*=|";

    // Palet warna Figma FaunaNusantara AR
    private static readonly Color ColBgTop = new Color32(22, 68, 50, 255);
    private static readonly Color ColBgBottom = new Color32(8, 32, 23, 255);
    private static readonly Color ColCardDark = new Color32(28, 63, 49, 235);
    private static readonly Color ColCardBorder = new Color32(55, 96, 77, 150);
    private static readonly Color ColCardKuis = new Color32(74, 59, 26, 220);
    private static readonly Color ColCardKuisBorder = new Color32(158, 120, 40, 175);
    private static readonly Color ColGreenBtn = new Color32(43, 124, 90, 255);
    private static readonly Color ColOrange = new Color32(236, 146, 15, 255);
    private static readonly Color ColGoldText = new Color32(236, 165, 32, 255);
    private static readonly Color ColGoldBorder = new Color32(170, 122, 34, 180);
    private static readonly Color ColTextWhite = Color.white;
    private static readonly Color ColTextMuted = new Color32(167, 196, 181, 255);
    private static readonly Color ColDarkBtnBg = new Color32(14, 42, 31, 200);
    private static readonly Color ColTrackDark = new Color32(34, 67, 54, 255);

    private static Sprite sprBgGrad;
    private static Sprite sprProgressGrad;
    private static Sprite sprSoftOrb;
    private static Sprite sprScanArc;
    private static Sprite sprRounded;
    private static Sprite sprRoundedOutline;
    private static Sprite sprPillOutline;
    private static Sprite sprCircle;
    private static Sprite sprRing;
    private static TMP_FontAsset fontRegular;
    private static TMP_FontAsset fontBold;
    private static bool usingPoppins;

    [MenuItem("FaunaNusantara/Convert Semua Font di Assets/Fonts ke TMP")]
    public static void ConvertAllFontsMenu()
    {
        if (EditorApplication.isPlaying)
        {
            EditorUtility.DisplayDialog("Matikan Play Mode Dulu", "Hentikan Play Mode dulu sebelum convert font.", "OK");
            return;
        }

        int count = ConvertAllFontsInFolder(true);
        EditorUtility.DisplayDialog(
            "Convert Font Selesai!",
            $"{count} variasi font di Assets/Fonts sudah dikonversi rapi ke folder:\n{TmpFontsFolder}\n\nSekarang semua ketebalan Poppins (Light, Regular, Medium, SemiBold, Bold, Black, dll) siap dipilih di Inspector!",
            "Mantap"
        );
    }

    [MenuItem("FaunaNusantara/Build Semua Scene (MainMenu, Panduan, MiniKuis)")]
    public static void BuildAllScenes()
    {
        if (EditorApplication.isPlaying)
        {
            EditorUtility.DisplayDialog("Matikan Play Mode Dulu", "Klik tombol Play (biru) di atas untuk berhenti dulu, lalu jalankan menu ini lagi.", "OK");
            return;
        }

        PrepareSharedAssets();

        BuildSceneMainMenuInternal();
        BuildScenePanduanInternal();
        BuildSceneMiniKuisInternal();
        RegisterScenesInBuildSettings();

        EditorSceneManager.OpenScene($"{ScenesFolder}/MainMenu.unity", OpenSceneMode.Single);

        string fontInfo = usingPoppins
            ? $"Font: Poppins aktif rapi (semua variasi tersimpan di {TmpFontsFolder})."
            : "Font: Default TMP.";

        EditorUtility.DisplayDialog(
            "Semua Scene Berhasil Diperbarui!",
            $"3 Scene (MainMenu, Panduan, MiniKuis) sudah selesai dibuat ulang dengan font Poppins bersih (tanpa huruf belang/fallback).\n\n{fontInfo}",
            "Mantap"
        );
    }

    [MenuItem("FaunaNusantara/Rebuild Scene/1. MainMenu saja")]
    public static void BuildMainMenuOnly()
    {
        if (EditorApplication.isPlaying) return;
        PrepareSharedAssets();
        BuildSceneMainMenuInternal();
        RegisterScenesInBuildSettings();
        EditorSceneManager.OpenScene($"{ScenesFolder}/MainMenu.unity", OpenSceneMode.Single);
    }

    [MenuItem("FaunaNusantara/Rebuild Scene/2. Panduan saja")]
    public static void BuildPanduanOnly()
    {
        if (EditorApplication.isPlaying) return;
        PrepareSharedAssets();
        BuildScenePanduanInternal();
        RegisterScenesInBuildSettings();
        EditorSceneManager.OpenScene($"{ScenesFolder}/Panduan.unity", OpenSceneMode.Single);
    }

    [MenuItem("FaunaNusantara/Rebuild Scene/3. MiniKuis saja")]
    public static void BuildMiniKuisOnly()
    {
        if (EditorApplication.isPlaying) return;
        PrepareSharedAssets();
        BuildSceneMiniKuisInternal();
        RegisterScenesInBuildSettings();
        EditorSceneManager.OpenScene($"{ScenesFolder}/MiniKuis.unity", OpenSceneMode.Single);
    }

    private static void PrepareSharedAssets()
    {
        if (!Directory.Exists(ScenesFolder))
            Directory.CreateDirectory(ScenesFolder);

        EnsureGeneratedSprites();
        EnsureIconsAreSprites();
        SetupPoppinsFonts();
    }

    // ==================== SCENE 1: MAINMENU ====================
    private static void BuildSceneMainMenuInternal()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        GameObject canvasObj = CreateBaseCanvasAndBackground();
        var ctrl = canvasObj.AddComponent<MainMenuController>();

        GameObject panel = CreateFullPanel("Panel_Beranda", canvasObj.transform);

        Sprite leafSpr = LoadIcon("Ikon leaf (1)", "leaf");
        if (leafSpr != null)
        {
            var leaf = CreateImage("Img_LeafDecor", panel.transform, leafSpr, new Color(1f, 1f, 1f, 0.12f));
            SetAnchorPosSize(leaf.rectTransform, new Vector2(0, 1), new Vector2(0, 1), new Vector2(20, -45), new Vector2(140, 140));
            leaf.preserveAspect = true;
            leaf.raycastTarget = false;
        }

        CreatePillBadge("Badge_Edukasi", panel.transform, "AR Edukasi Fauna Langka",
            new Vector2(0.5f, 1f), new Vector2(0, -108), new Vector2(206, 30));

        CreateTMP("Txt_Judul", panel.transform, "FaunaNusantara AR", 26, FontStyles.Bold, ColTextWhite,
            TextAlignmentOptions.Center, new Vector2(0.5f, 1f), new Vector2(0, -168), new Vector2(350, 44));

        CreateTMP("Txt_Subjudul", panel.transform, "Kenali Keanekaragaman Indonesia\nlewat dunia 3D interaktif", 11.5f, FontStyles.Normal, ColTextMuted,
            TextAlignmentOptions.Center, new Vector2(0.5f, 1f), new Vector2(0, -214), new Vector2(320, 42));

        GameObject camBtnObj = CreateUIObject("Btn_MulaiScanAR", panel.transform);
        SetAnchorPosSize(camBtnObj.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 45), new Vector2(186, 186));
        var outerGlow = camBtnObj.AddComponent<Image>();
        outerGlow.sprite = sprCircle;
        outerGlow.color = new Color32(43, 124, 90, 45);
        ctrl.btnMulaiScanAR = camBtnObj.AddComponent<Button>();

        var waveAnim = camBtnObj.AddComponent<ScanButtonWaveAnimator>();
        waveAnim.waveRings = new RectTransform[3];
        waveAnim.waveRingImages = new Image[3];
        for (int i = 0; i < 3; i++)
        {
            var waveImg = CreateImage($"WaveRing_{i + 1}", camBtnObj.transform, sprRing, new Color32(95, 224, 160, 140));
            SetAnchorPosSize(waveImg.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(186, 186));
            waveImg.raycastTarget = false;
            waveAnim.waveRings[i] = waveImg.rectTransform;
            waveAnim.waveRingImages[i] = waveImg;
        }

        var midCircle = CreateImage("Circle_Mid", camBtnObj.transform, sprCircle, new Color32(43, 124, 90, 95));
        SetAnchorPosSize(midCircle.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(150, 150));
        midCircle.raycastTarget = false;
        waveAnim.midCircleRect = midCircle.rectTransform;

        var innerCircle = CreateImage("Circle_Inner", camBtnObj.transform, sprCircle, new Color32(41, 108, 79, 255));
        SetAnchorPosSize(innerCircle.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(118, 118));
        innerCircle.raycastTarget = false;

        var whiteRing = CreateImage("Circle_Ring", camBtnObj.transform, sprRing, new Color32(255, 255, 255, 190));
        SetAnchorPosSize(whiteRing.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(118, 118));
        whiteRing.raycastTarget = false;

        var scanArc = CreateImage("Scanner_Arc", camBtnObj.transform, sprScanArc, new Color32(130, 248, 186, 240));
        SetAnchorPosSize(scanArc.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(128, 128));
        scanArc.raycastTarget = false;
        waveAnim.scannerArcRect = scanArc.rectTransform;

        Sprite camIcon = LoadIcon("Subtract", "camera");
        var camImg = CreateImage("Icon_Camera", camBtnObj.transform, camIcon != null ? camIcon : sprCircle, Color.white);
        SetAnchorPosSize(camImg.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(44, 38));
        camImg.preserveAspect = true;
        camImg.raycastTarget = false;
        waveAnim.cameraIconRect = camImg.rectTransform;

        CreateTMP("Txt_MulaiScanAR", panel.transform, "Mulai Scan AR", 15f, FontStyles.Bold, ColTextWhite,
            TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f), new Vector2(0, -70), new Vector2(200, 30));

        ctrl.btnPanduan = CreateMenuCard(
            "Btn_Panduan", panel.transform,
            new Vector2(-88, -188), new Vector2(164, 134),
            ColCardDark, ColCardBorder,
            LoadIcon("Icon book", "book"),
            "Panduan", "Cara scan kartu fauna"
        );

        ctrl.btnMiniKuis = CreateMenuCard(
            "Btn_MiniKuis", panel.transform,
            new Vector2(88, -188), new Vector2(164, 134),
            ColCardKuis, ColCardKuisBorder,
            LoadIcon("Ikon trophy", "trophy"),
            "Mini Kuis", "Uji pengetahuanmu"
        );

        ctrl.btnKeluar = CreateRoundedButton(
            "Btn_Keluar", panel.transform, "Keluar",
            new Vector2(0.5f, 0f), new Vector2(0, 62), new Vector2(340, 52),
            ColDarkBtnBg, ColCardBorder, ColTextWhite, 14f, true
        );

        EditorSceneManager.SaveScene(scene, $"{ScenesFolder}/MainMenu.unity");
    }

    // ==================== SCENE 2: PANDUAN ====================
    private static void BuildScenePanduanInternal()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        GameObject canvasObj = CreateBaseCanvasAndBackground();
        var ctrl = canvasObj.AddComponent<MainMenuController>();

        GameObject panel = CreateFullPanel("Panel_Panduan", canvasObj.transform);

        CreatePillBadge("Badge_Panduan", panel.transform, "Panduan",
            new Vector2(0f, 1f), new Vector2(64, -74), new Vector2(84, 26));

        CreateTMP("Txt_JudulPanduan", panel.transform, "Cara Scan Kartu", 23, FontStyles.Bold, ColTextWhite,
            TextAlignmentOptions.MidlineLeft, new Vector2(0f, 1f), new Vector2(195, -114), new Vector2(342, 36));

        CreateTMP("Txt_SubPanduan", panel.transform, "Tiga langkah untuk menemukan satwa 3D", 11.5f, FontStyles.Normal, ColTextMuted,
            TextAlignmentOptions.MidlineLeft, new Vector2(0f, 1f), new Vector2(195, -142), new Vector2(342, 24));

        CreateStepCard("Step_1", panel.transform, "1", "Cari tempat terang",
            "Pastikan pencahayaan merata dan tidak ada pantulan cahaya.", -212);
        CreateStepCard("Step_2", panel.transform, "2", "Arahkan kamera ke kartu",
            "Tahan kartu di dalam bingkai kamera, lalu biarkan kamera memindainya.", -310);
        CreateStepCard("Step_3", panel.transform, "3", "Siap berinteraksi",
            "Satwa muncul di depanmu. Geser atau cubit untuk memutar dan memperbesar!", -408);

        GameObject funcCard = CreateCardContainer("Card_FungsiTombol", panel.transform,
            new Vector2(0.5f, 1f), new Vector2(0, -562), new Vector2(342, 162), ColCardDark, ColCardBorder);

        CreateTMP("Txt_FungsiHeader", funcCard.transform, "Fungsi Tombol", 13f, FontStyles.Bold, ColTextWhite,
            TextAlignmentOptions.MidlineLeft, new Vector2(0f, 1f), new Vector2(120, -24), new Vector2(200, 24));

        CreateFuncItem(funcCard.transform, "Putar Satwa", LoadIcon("Ikon rotate", "rotate"), new Vector2(-78, 12));
        CreateFuncItem(funcCard.transform, "Zoom & Rotasi", LoadIcon("Ikon hand", "hand"), new Vector2(82, 12));
        CreateFuncItem(funcCard.transform, "Suara Satwa", LoadIcon("Ikon volume", "volume"), new Vector2(-78, -42));
        CreateFuncItem(funcCard.transform, "Informasi", LoadIcon("Ikon info", "info"), new Vector2(82, -42));

        ctrl.btnKembaliMainMenu = CreateRoundedButton(
            "Btn_TutupPanduan", panel.transform, "Tutup",
            new Vector2(0.5f, 0f), new Vector2(0, 62), new Vector2(342, 52),
            ColGreenBtn, Color.clear, ColTextWhite, 14.5f, false
        );

        EditorSceneManager.SaveScene(scene, $"{ScenesFolder}/Panduan.unity");
    }

    // ==================== SCENE 3: MINI KUIS ====================
    private static void BuildSceneMiniKuisInternal()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        GameObject canvasObj = CreateBaseCanvasAndBackground();
        var ctrl = canvasObj.AddComponent<MiniKuisController>();

        GameObject panelKuis = CreateFullPanel("Panel_Kuis", canvasObj.transform);
        ctrl.panelKuis = panelKuis;

        GameObject closeObj = CreateUIObject("Btn_TutupKuis", panelKuis.transform);
        SetAnchorPosSize(closeObj.GetComponent<RectTransform>(), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(44, -72), new Vector2(36, 36));
        var closeBg = closeObj.AddComponent<Image>();
        closeBg.sprite = sprCircle;
        closeBg.color = ColCardDark;
        ctrl.btnTutupKuis = closeObj.AddComponent<Button>();

        Sprite closeIcon = LoadIcon("Vector (1)", "close");
        if (closeIcon != null)
        {
            var cImg = CreateImage("Icon_Close", closeObj.transform, closeIcon, ColTextWhite);
            SetAnchorPosSize(cImg.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(14, 14));
            cImg.preserveAspect = true;
            cImg.raycastTarget = false;
        }
        else
        {
            CreateTMP("Txt_X", closeObj.transform, "X", 14, FontStyles.Bold, ColTextWhite,
                TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(30, 30));
        }

        ctrl.txtNomorSoal = CreatePillBadge("Badge_Soal", panelKuis.transform, "Soal 1/10",
            new Vector2(0.5f, 1f), new Vector2(0, -72), new Vector2(106, 28));

        var barTrack = CreateImage("Progress_Track", panelKuis.transform, sprRounded, ColTrackDark);
        barTrack.type = Image.Type.Sliced;
        SetAnchorPosSize(barTrack.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -116), new Vector2(342, 10));

        GameObject fillMaskObj = CreateUIObject("Progress_Fill_Mask", barTrack.transform);
        var fillMaskImg = fillMaskObj.AddComponent<Image>();
        fillMaskImg.sprite = sprRounded;
        fillMaskImg.type = Image.Type.Sliced;
        fillMaskImg.color = Color.white;
        var mask = fillMaskObj.AddComponent<Mask>();
        mask.showMaskGraphic = false;

        var gradImg = CreateImage("Progress_Gradient", fillMaskObj.transform, sprProgressGrad, Color.white);
        gradImg.raycastTarget = false;

        var roundedBar = barTrack.gameObject.AddComponent<RoundedProgressBar>();
        roundedBar.trackImage = barTrack;
        roundedBar.fillMaskRect = fillMaskObj.GetComponent<RectTransform>();
        roundedBar.fillMaskImage = fillMaskImg;
        roundedBar.gradientRect = gradImg.rectTransform;
        roundedBar.roundness = 1f;
        roundedBar.progress = 0.1f;
        roundedBar.ApplyVisuals();
        ctrl.progressBar = roundedBar;

        GameObject qCard = CreateCardContainer("Card_Pertanyaan", panelKuis.transform,
            new Vector2(0.5f, 1f), new Vector2(0, -220), new Vector2(342, 162), ColCardDark, ColCardBorder);
        ctrl.cardPertanyaanRect = qCard.GetComponent<RectTransform>();

        var qIconBox = CreateImage("Box_QIcon", qCard.transform, sprRounded, ColOrange);
        qIconBox.type = Image.Type.Sliced;
        qIconBox.pixelsPerUnitMultiplier = 2.5f;
        SetAnchorPosSize(qIconBox.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(38, -38), new Vector2(36, 36));

        Sprite qIcon = LoadIcon("Vector (2)", "target");
        if (qIcon != null)
        {
            var qi = CreateImage("Icon_Q", qIconBox.transform, qIcon, Color.white);
            SetAnchorPosSize(qi.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(19, 19));
            qi.preserveAspect = true;
        }

        ctrl.txtPertanyaan = CreateTMP("Txt_Pertanyaan", qCard.transform, "Komodo berasal dari daerah mana di Indonesia?", 15.5f, FontStyles.Bold, ColTextWhite,
            TextAlignmentOptions.TopLeft, new Vector2(0.5f, 1f), new Vector2(0, -108), new Vector2(302, 84));

        string[] huruf = { "A", "B", "C", "D" };
        float startY = -352f;
        float stepY = -72f;

        for (int i = 0; i < 4; i++)
        {
            GameObject optObj = CreateCardContainer($"Btn_Opsi_{huruf[i]}", panelKuis.transform,
                new Vector2(0.5f, 1f), new Vector2(0, startY + i * stepY), new Vector2(342, 58), ColCardDark, ColCardBorder);

            ctrl.btnOpsi[i] = optObj.AddComponent<Button>();
            ctrl.imgOpsiBg[i] = optObj.GetComponent<Image>();
            ctrl.imgOpsiBorder[i] = optObj.transform.Find("Border").GetComponent<Image>();

            var badgeImg = CreateImage("Badge_Huruf", optObj.transform, sprCircle, new Color32(18, 45, 34, 255));
            SetAnchorPosSize(badgeImg.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(34, 0), new Vector2(30, 30));
            badgeImg.raycastTarget = false;
            ctrl.imgOpsiBadge[i] = badgeImg;

            ctrl.txtOpsiBadge[i] = CreateTMP("Txt_Huruf", badgeImg.transform, huruf[i], 12.5f, FontStyles.Bold, ColTextWhite,
                TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(30, 30));

            ctrl.txtOpsiLabel[i] = CreateTMP("Txt_Jawaban", optObj.transform, $"Pilihan {huruf[i]}", 13f, FontStyles.Normal, ColTextWhite,
                TextAlignmentOptions.MidlineLeft, new Vector2(0f, 0.5f), new Vector2(184, 0), new Vector2(236, 44));

            ctrl.txtOpsiStatus[i] = CreateTMP("Txt_Status", optObj.transform, "v", 14f, FontStyles.Bold, new Color32(130, 230, 170, 255),
                TextAlignmentOptions.Center, new Vector2(1f, 0.5f), new Vector2(-26, 0), new Vector2(26, 26));
            ctrl.txtOpsiStatus[i].gameObject.SetActive(false);
        }

        ctrl.txtFeedback = CreateTMP("Txt_Feedback", panelKuis.transform, "", 11.5f, FontStyles.Normal, new Color32(167, 235, 195, 255),
            TextAlignmentOptions.Center, new Vector2(0.5f, 0f), new Vector2(0, 126), new Vector2(342, 42));

        ctrl.btnLanjut = CreateRoundedButton(
            "Btn_Lanjut", panelKuis.transform, "Lanjut  ->",
            new Vector2(0.5f, 0f), new Vector2(0, 60), new Vector2(342, 52),
            ColOrange, Color.clear, ColTextWhite, 14.5f, false
        );
        ctrl.imgBtnLanjut = ctrl.btnLanjut.GetComponent<Image>();
        ctrl.txtBtnLanjut = ctrl.btnLanjut.GetComponentInChildren<TextMeshProUGUI>();

        GameObject panelHasil = CreateFullPanel("Panel_HasilKuis", canvasObj.transform);
        ctrl.panelHasilKuis = panelHasil;

        CreatePillBadge("Badge_Selesai", panelHasil.transform, "Kuis Selesai",
            new Vector2(0.5f, 1f), new Vector2(0, -86), new Vector2(110, 28));

        GameObject ringContainer = CreateUIObject("Score_Ring_Container", panelHasil.transform);
        SetAnchorPosSize(ringContainer.GetComponent<RectTransform>(), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -245), new Vector2(184, 184));

        var trackRing = CreateImage("Ring_Track", ringContainer.transform, sprRing, ColTrackDark);
        SetStretch(trackRing.rectTransform);

        var fillRing = CreateImage("Ring_Fill", ringContainer.transform, sprRing, ColOrange);
        fillRing.type = Image.Type.Filled;
        fillRing.fillMethod = Image.FillMethod.Radial360;
        fillRing.fillOrigin = (int)Image.Origin360.Top;
        fillRing.fillClockwise = true;
        fillRing.fillAmount = 0.8f;
        SetStretch(fillRing.rectTransform);
        ctrl.imgSkorRing = fillRing;

        ctrl.txtSkorAngka = CreateTMP("Txt_SkorAngka", ringContainer.transform, "80", 46f, FontStyles.Bold, ColTextWhite,
            TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f), new Vector2(0, 10), new Vector2(140, 60));

        CreateTMP("Txt_SkorLabel", ringContainer.transform, "SKOR AKHIR", 10f, FontStyles.Bold, ColTextMuted,
            TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f), new Vector2(0, -28), new Vector2(120, 22));

        Sprite trophySpr = LoadIcon("Ikon trophy", "trophy");
        var trophyImg = CreateImage("Icon_Trophy", panelHasil.transform, trophySpr != null ? trophySpr : sprCircle, trophySpr != null ? Color.white : ColGoldText);
        SetAnchorPosSize(trophyImg.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -396), new Vector2(36, 36));
        trophyImg.preserveAspect = true;

        ctrl.txtHasilJudul = CreateTMP("Txt_HasilJudul", panelHasil.transform, "Hebat, Pelindung Satwa!", 21f, FontStyles.Bold, ColTextWhite,
            TextAlignmentOptions.Center, new Vector2(0.5f, 1f), new Vector2(0, -450), new Vector2(342, 36));

        ctrl.txtHasilSubjudul = CreateTMP("Txt_HasilSubjudul", panelHasil.transform,
            "Kamu menjawab 8 dari 10 soal dengan benar. Terus belajar dan lestarikan satwa Indonesia.",
            12f, FontStyles.Normal, ColTextMuted,
            TextAlignmentOptions.Center, new Vector2(0.5f, 1f), new Vector2(0, -504), new Vector2(310, 56));

        ctrl.btnUlangiKuis = CreateRoundedButton(
            "Btn_UlangiKuis", panelHasil.transform, "Ulangi Kuis",
            new Vector2(0.5f, 0f), new Vector2(0, 130), new Vector2(342, 52),
            ColOrange, Color.clear, ColTextWhite, 14.5f, false
        );

        ctrl.btnMenuUtama = CreateRoundedButton(
            "Btn_MenuUtama", panelHasil.transform, "Menu Utama",
            new Vector2(0.5f, 0f), new Vector2(0, 64), new Vector2(342, 52),
            ColDarkBtnBg, ColCardBorder, ColTextWhite, 14f, true
        );

        GameObject confettiLayer = CreateFullPanel("Confetti_Layer", panelHasil.transform);
        ctrl.confettiContainer = confettiLayer.GetComponent<RectTransform>();

        panelKuis.SetActive(true);
        panelHasil.SetActive(false);

        EditorSceneManager.SaveScene(scene, $"{ScenesFolder}/MiniKuis.unity");
    }

    // ==================== BUILD SETTINGS REGISTRATION ====================
    private static void RegisterScenesInBuildSettings()
    {
        string[] orderedPaths =
        {
            $"{ScenesFolder}/MainMenu.unity",
            $"{ScenesFolder}/Panduan.unity",
            $"{ScenesFolder}/MiniKuis.unity",
            $"{ScenesFolder}/ARCamera.unity"
        };

        var buildScenes = new List<EditorBuildSettingsScene>();
        foreach (string path in orderedPaths)
        {
            if (File.Exists(path))
                buildScenes.Add(new EditorBuildSettingsScene(path, true));
        }

        EditorBuildSettings.scenes = buildScenes.ToArray();
    }

    // ==================== SHARED CANVAS & ANIMATED BACKGROUND ====================
    private static GameObject CreateBaseCanvasAndBackground()
    {
        if (Object.FindFirstObjectByType<EventSystem>() == null)
        {
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        }

        GameObject canvasObj = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasObj.layer = LayerMask.NameToLayer("UI");

        var canvas = canvasObj.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        var scaler = canvasObj.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(390f, 900f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        GameObject bgObj = CreateUIObject("Background", canvasObj.transform);
        SetStretch(bgObj.GetComponent<RectTransform>());
        var bgImg = bgObj.AddComponent<Image>();
        bgImg.sprite = sprBgGrad;
        bgImg.color = Color.white;

        var bgFx = bgObj.AddComponent<AnimatedBackgroundFX>();
        bgFx.softOrbSprite = sprSoftOrb;

        return canvasObj;
    }

    private static GameObject CreateFullPanel(string name, Transform parent)
    {
        GameObject obj = CreateUIObject(name, parent);
        SetStretch(obj.GetComponent<RectTransform>());
        return obj;
    }

    private static GameObject CreateUIObject(string name, Transform parent)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform));
        obj.layer = LayerMask.NameToLayer("UI");
        obj.transform.SetParent(parent, false);
        return obj;
    }

    private static Image CreateImage(string name, Transform parent, Sprite sprite, Color color)
    {
        GameObject obj = CreateUIObject(name, parent);
        var img = obj.AddComponent<Image>();
        img.sprite = sprite;
        img.color = color;
        return img;
    }

    private static TextMeshProUGUI CreateTMP(string name, Transform parent, string text, float size, FontStyles style, Color color,
        TextAlignmentOptions align, Vector2 anchor, Vector2 pos, Vector2 rectSize)
    {
        GameObject obj = CreateUIObject(name, parent);
        SetAnchorPosSize(obj.GetComponent<RectTransform>(), anchor, anchor, pos, rectSize);
        var tmp = obj.AddComponent<TextMeshProUGUI>();

        bool wantsBold = (style & FontStyles.Bold) != 0;
        TMP_FontAsset chosenFont = (wantsBold && fontBold != null) ? fontBold : fontRegular;

        if (chosenFont != null && chosenFont.material != null)
        {
            tmp.font = chosenFont;
            tmp.fontSharedMaterial = chosenFont.material;
        }

        if (wantsBold && fontBold != null && fontBold != fontRegular)
            tmp.fontStyle = FontStyles.Normal;
        else
            tmp.fontStyle = style;

        tmp.text = text;
        tmp.fontSize = size;
        tmp.color = color;
        tmp.alignment = align;
        tmp.textWrappingMode = TextWrappingModes.Normal;
        tmp.raycastTarget = false;
        return tmp;
    }

    private static TextMeshProUGUI CreatePillBadge(string name, Transform parent, string label, Vector2 anchor, Vector2 pos, Vector2 size)
    {
        GameObject obj = CreateUIObject(name, parent);
        SetAnchorPosSize(obj.GetComponent<RectTransform>(), anchor, anchor, pos, size);

        var bg = obj.AddComponent<Image>();
        bg.sprite = sprRounded;
        bg.type = Image.Type.Sliced;
        bg.pixelsPerUnitMultiplier = 2.2f;
        bg.color = new Color32(19, 51, 38, 180);

        var border = CreateImage("Border", obj.transform, sprPillOutline, ColGoldBorder);
        border.type = Image.Type.Sliced;
        border.pixelsPerUnitMultiplier = 4f;
        SetStretch(border.rectTransform);
        border.raycastTarget = false;

        return CreateTMP("Txt_Badge", obj.transform, label, 10.5f, FontStyles.Bold, ColGoldText,
            TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f), Vector2.zero, size);
    }

    private static GameObject CreateCardContainer(string name, Transform parent, Vector2 anchor, Vector2 pos, Vector2 size, Color fill, Color borderCol)
    {
        GameObject obj = CreateUIObject(name, parent);
        SetAnchorPosSize(obj.GetComponent<RectTransform>(), anchor, anchor, pos, size);

        var bg = obj.AddComponent<Image>();
        bg.sprite = sprRounded;
        bg.type = Image.Type.Sliced;
        bg.pixelsPerUnitMultiplier = 2.2f;
        bg.color = fill;

        var border = CreateImage("Border", obj.transform, sprRoundedOutline, borderCol);
        border.type = Image.Type.Sliced;
        border.pixelsPerUnitMultiplier = 2.2f;
        SetStretch(border.rectTransform);
        border.raycastTarget = false;

        return obj;
    }

    private static Button CreateMenuCard(string name, Transform parent, Vector2 pos, Vector2 size, Color fill, Color borderCol, Sprite icon, string title, string sub)
    {
        GameObject card = CreateCardContainer(name, parent, new Vector2(0.5f, 0.5f), pos, size, fill, borderCol);
        var btn = card.AddComponent<Button>();

        if (icon != null)
        {
            var ic = CreateImage("Icon", card.transform, icon, Color.white);
            SetAnchorPosSize(ic.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(30, -32), new Vector2(28, 28));
            ic.preserveAspect = true;
            ic.raycastTarget = false;
        }

        CreateTMP("Txt_Title", card.transform, title, 15.5f, FontStyles.Bold, ColTextWhite,
            TextAlignmentOptions.MidlineLeft, new Vector2(0f, 0.5f), new Vector2(88, -14), new Vector2(138, 28));

        CreateTMP("Txt_Sub", card.transform, sub, 10f, FontStyles.Normal, ColTextMuted,
            TextAlignmentOptions.MidlineLeft, new Vector2(0f, 0.5f), new Vector2(88, -36), new Vector2(138, 24));

        return btn;
    }

    private static Button CreateRoundedButton(string name, Transform parent, string label, Vector2 anchor, Vector2 pos, Vector2 size,
        Color fill, Color borderCol, Color textCol, float fontSize, bool withBorder)
    {
        GameObject obj = CreateUIObject(name, parent);
        SetAnchorPosSize(obj.GetComponent<RectTransform>(), anchor, anchor, pos, size);

        var bg = obj.AddComponent<Image>();
        bg.sprite = sprRounded;
        bg.type = Image.Type.Sliced;
        bg.pixelsPerUnitMultiplier = 2.4f;
        bg.color = fill;

        if (withBorder)
        {
            var border = CreateImage("Border", obj.transform, sprRoundedOutline, borderCol);
            border.type = Image.Type.Sliced;
            border.pixelsPerUnitMultiplier = 2.4f;
            SetStretch(border.rectTransform);
            border.raycastTarget = false;
        }

        var btn = obj.AddComponent<Button>();
        CreateTMP("Txt_Label", obj.transform, label, fontSize, FontStyles.Bold, textCol,
            TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f), Vector2.zero, size);
        return btn;
    }

    private static void CreateStepCard(string name, Transform parent, string num, string title, string desc, float posY)
    {
        GameObject card = CreateCardContainer(name, parent, new Vector2(0.5f, 1f), new Vector2(0, posY), new Vector2(342, 84), ColCardDark, ColCardBorder);

        var numCircle = CreateImage("Badge_Num", card.transform, sprCircle, ColOrange);
        SetAnchorPosSize(numCircle.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(36, 0), new Vector2(34, 34));

        CreateTMP("Txt_Num", numCircle.transform, num, 14.5f, FontStyles.Bold, ColTextWhite,
            TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(34, 34));

        CreateTMP("Txt_Title", card.transform, title, 13.5f, FontStyles.Bold, ColTextWhite,
            TextAlignmentOptions.MidlineLeft, new Vector2(0f, 1f), new Vector2(194, -24), new Vector2(256, 24));

        CreateTMP("Txt_Desc", card.transform, desc, 10f, FontStyles.Normal, ColTextMuted,
            TextAlignmentOptions.TopLeft, new Vector2(0f, 1f), new Vector2(194, -56), new Vector2(256, 36));
    }

    private static void CreateFuncItem(Transform parent, string label, Sprite icon, Vector2 pos)
    {
        GameObject item = CreateUIObject("Func_" + label, parent);
        SetAnchorPosSize(item.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), pos, new Vector2(148, 40));

        var circle = CreateImage("Circle", item.transform, sprCircle, new Color32(43, 124, 90, 90));
        SetAnchorPosSize(circle.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(18, 0), new Vector2(32, 32));

        if (icon != null)
        {
            var ic = CreateImage("Icon", circle.transform, icon, Color.white);
            SetAnchorPosSize(ic.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(17, 17));
            ic.preserveAspect = true;
        }

        CreateTMP("Txt", item.transform, label, 11f, FontStyles.Bold, ColTextWhite,
            TextAlignmentOptions.MidlineLeft, new Vector2(0f, 0.5f), new Vector2(92, 0), new Vector2(104, 28));
    }

    private static void SetStretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        rt.localScale = Vector3.one;
    }

    private static void SetAnchorPosSize(RectTransform rt, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPos, Vector2 size)
    {
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta = size;
        rt.localScale = Vector3.one;
    }

    // ==================== POPPINS FONT CONVERTER (SEMUA VARIASI + PRELOAD ATLAS) ====================
    private static int ConvertAllFontsInFolder(bool forceRebuild)
    {
        if (!AssetDatabase.IsValidFolder(FontsFolder)) return 0;
        if (!Directory.Exists(TmpFontsFolder))
            Directory.CreateDirectory(TmpFontsFolder);

        // Bersihkan 2 font lama yang sempat belang di UI_Generated
        if (File.Exists($"{GenFolder}/Poppins_Regular_SDF.asset"))
            AssetDatabase.DeleteAsset($"{GenFolder}/Poppins_Regular_SDF.asset");
        if (File.Exists($"{GenFolder}/Poppins_Bold_SDF.asset"))
            AssetDatabase.DeleteAsset($"{GenFolder}/Poppins_Bold_SDF.asset");

        string[] fontGuids = AssetDatabase.FindAssets("t:Font", new[] { FontsFolder });
        int converted = 0;

        foreach (string guid in fontGuids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            Font ttf = AssetDatabase.LoadAssetAtPath<Font>(path);
            if (ttf == null) continue;

            string baseName = Path.GetFileNameWithoutExtension(path);
            string savePath = $"{TmpFontsFolder}/{baseName}_SDF.asset";

            if (CreateOrLoadPersistentTMPFont(ttf, savePath, forceRebuild) != null)
                converted++;
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        return converted;
    }

    private static void SetupPoppinsFonts()
    {
        fontRegular = null;
        fontBold = null;
        usingPoppins = false;

        // Pastikan semua file .ttf/.otf di Assets/Fonts sudah terkonversi bersih dengan atlas penuh
        ConvertAllFontsInFolder(true);

        if (AssetDatabase.IsValidFolder(TmpFontsFolder))
        {
            string[] tmpGuids = AssetDatabase.FindAssets("t:TMP_FontAsset", new[] { TmpFontsFolder });
            TMP_FontAsset fallbackNonItalic = null;

            foreach (string guid in tmpGuids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                string lower = Path.GetFileNameWithoutExtension(path).ToLowerInvariant();
                if (!lower.Contains("poppins") || lower.Contains("italic")) continue;

                var f = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path);
                if (!IsValidFont(f)) continue;

                if (fallbackNonItalic == null) fallbackNonItalic = f;

                // Pilih tepat Poppins-Regular untuk teks biasa
                if (lower == "poppins-regular_sdf" || lower.Contains("regular"))
                    fontRegular = f;
                else if (fontRegular == null && lower.Contains("medium"))
                    fontRegular = f;

                // Pilih tepat Poppins-Bold (bukan ExtraBold/SemiBold) untuk judul & tombol
                if (lower == "poppins-bold_sdf")
                    fontBold = f;
                else if (fontBold == null && lower.Contains("semibold"))
                    fontBold = f;
            }

            if (fontRegular == null) fontRegular = fallbackNonItalic;
            if (fontBold == null) fontBold = fontRegular;
        }

        if (fontRegular != null)
        {
            usingPoppins = true;
            return;
        }

        if (IsValidFont(TMP_Settings.defaultFontAsset))
        {
            fontRegular = TMP_Settings.defaultFontAsset;
            fontBold = TMP_Settings.defaultFontAsset;
        }
    }

    private static bool IsValidFont(TMP_FontAsset f)
    {
        return f != null && f.material != null && f.atlasTexture != null;
    }

    private static TMP_FontAsset CreateOrLoadPersistentTMPFont(Font sourceFont, string savePath, bool forceRebuild)
    {
        if (!forceRebuild)
        {
            var existing = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(savePath);
            if (IsValidFont(existing)) return existing;
        }

        if (File.Exists(savePath))
            AssetDatabase.DeleteAsset(savePath);

        // Buat SDFAA resolusi tinggi (1024x1024) dan langsung isi semua huruf agar tidak pernah belang/fallback
        TMP_FontAsset fontAsset = TMP_FontAsset.CreateFontAsset(
            sourceFont,
            90,
            9,
            GlyphRenderMode.SDFAA,
            1024,
            1024,
            AtlasPopulationMode.Dynamic,
            true
        );

        if (fontAsset == null) return null;

        fontAsset.TryAddCharacters(PreloadCharacters, out _);
        fontAsset.name = Path.GetFileNameWithoutExtension(savePath);

        AssetDatabase.CreateAsset(fontAsset, savePath);

        if (fontAsset.atlasTexture != null)
        {
            fontAsset.atlasTexture.name = fontAsset.name + " Atlas";
            AssetDatabase.AddObjectToAsset(fontAsset.atlasTexture, fontAsset);
        }

        if (fontAsset.material != null)
        {
            fontAsset.material.name = fontAsset.name + " Material";
            AssetDatabase.AddObjectToAsset(fontAsset.material, fontAsset);
        }

        EditorUtility.SetDirty(fontAsset);
        return fontAsset;
    }

    // ==================== PROCEDURAL SPRITE GENERATOR ====================
    private static void EnsureGeneratedSprites()
    {
        if (!Directory.Exists(GenFolder))
            Directory.CreateDirectory(GenFolder);

        sprBgGrad = CreateAndLoadSprite($"{GenFolder}/bg_gradient.png", GenerateGradientTexture(64, 512, ColBgTop, ColBgBottom), Vector4.zero);
        sprProgressGrad = CreateAndLoadSprite($"{GenFolder}/ui_progress_gradient.png", GenerateHorizontalGradientRect(512, 32), Vector4.zero);
        sprSoftOrb = CreateAndLoadSprite($"{GenFolder}/ui_soft_orb.png", GenerateSoftOrbTexture(256), Vector4.zero);
        sprScanArc = CreateAndLoadSprite($"{GenFolder}/ui_scan_arc.png", GenerateScannerArcTexture(256, 12f), Vector4.zero);
        sprRounded = CreateAndLoadSprite($"{GenFolder}/ui_rounded_rect.png", GenerateRoundedRectTexture(256, 256, 40f, 0f, true), new Vector4(48, 48, 48, 48));
        sprRoundedOutline = CreateAndLoadSprite($"{GenFolder}/ui_rounded_outline.png", GenerateRoundedRectTexture(256, 256, 40f, 4f, false), new Vector4(48, 48, 48, 48));
        sprPillOutline = CreateAndLoadSprite($"{GenFolder}/ui_pill_outline.png", GenerateRoundedRectTexture(256, 128, 60f, 4f, false), new Vector4(62, 10, 62, 10));
        sprCircle = CreateAndLoadSprite($"{GenFolder}/ui_circle.png", GenerateCircleTexture(256, 0f, true), Vector4.zero);
        sprRing = CreateAndLoadSprite($"{GenFolder}/ui_ring.png", GenerateCircleTexture(256, 16f, false), Vector4.zero);
    }

    private static Sprite CreateAndLoadSprite(string assetPath, Texture2D tex, Vector4 border)
    {
        File.WriteAllBytes(assetPath, ImageConversion.EncodeToPNG(tex));
        Object.DestroyImmediate(tex);
        AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);

        var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
        if (importer != null)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spriteBorder = border;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
    }

    private static Texture2D GenerateGradientTexture(int w, int h, Color top, Color bottom)
    {
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        for (int y = 0; y < h; y++)
        {
            Color c = Color.Lerp(bottom, top, (float)y / (h - 1));
            for (int x = 0; x < w; x++) tex.SetPixel(x, y, c);
        }
        tex.Apply();
        return tex;
    }

    private static Texture2D GenerateHorizontalGradientRect(int w, int h)
    {
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        Color cStart = new Color32(236, 146, 15, 255);
        Color cMid = new Color32(246, 195, 67, 255);
        Color cEnd = new Color32(54, 194, 125, 255);

        for (int x = 0; x < w; x++)
        {
            float t = (float)x / (w - 1);
            Color grad = t < 0.5f
                ? Color.Lerp(cStart, cMid, t * 2f)
                : Color.Lerp(cMid, cEnd, (t - 0.5f) * 2f);
            for (int y = 0; y < h; y++) tex.SetPixel(x, y, grad);
        }
        tex.Apply();
        return tex;
    }

    private static Texture2D GenerateSoftOrbTexture(int size)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        float center = (size - 1) * 0.5f;
        float radius = size * 0.5f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), new Vector2(center, center)) / radius;
                float alpha = Mathf.Pow(Mathf.Clamp01(1f - d), 2.2f);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
            }
        }
        tex.Apply();
        return tex;
    }

    private static Texture2D GenerateScannerArcTexture(int size, float thickness)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        float center = (size - 1) * 0.5f;
        float radius = size * 0.5f - 4f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = x - center;
                float dy = y - center;
                float d = Mathf.Sqrt(dx * dx + dy * dy);

                float ringOuter = Mathf.Clamp01(radius - d + 0.5f);
                float ringInner = Mathf.Clamp01((radius - thickness) - d + 0.5f);
                float ringMask = Mathf.Clamp01(ringOuter - ringInner);

                float angle = Mathf.Atan2(dy, dx) * Mathf.Rad2Deg;
                if (angle < 0f) angle += 360f;

                float arcFade = 0f;
                if (angle <= 110f)
                    arcFade = Mathf.Pow(angle / 110f, 1.5f);

                tex.SetPixel(x, y, new Color(1f, 1f, 1f, ringMask * arcFade));
            }
        }
        tex.Apply();
        return tex;
    }

    private static Texture2D GenerateRoundedRectTexture(int w, int h, float radius, float stroke, bool filled)
    {
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        float halfW = w * 0.5f - 2f;
        float halfH = h * 0.5f - 2f;
        float bx = halfW - radius;
        float by = halfH - radius;

        for (int y = 0; y < h; y++)
        {
            float py = Mathf.Abs(y - (h - 1) * 0.5f);
            for (int x = 0; x < w; x++)
            {
                float px = Mathf.Abs(x - (w - 1) * 0.5f);
                float dx = Mathf.Max(px - bx, 0f);
                float dy = Mathf.Max(py - by, 0f);
                float dist = Mathf.Sqrt(dx * dx + dy * dy) - radius;

                float alpha;
                if (filled)
                {
                    alpha = Mathf.Clamp01(0.5f - dist);
                }
                else
                {
                    float outer = Mathf.Clamp01(0.5f - dist);
                    float inner = Mathf.Clamp01(0.5f - (dist + stroke));
                    alpha = Mathf.Clamp01(outer - inner);
                }
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
            }
        }
        tex.Apply();
        return tex;
    }

    private static Texture2D GenerateCircleTexture(int size, float thickness, bool filled)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        float center = (size - 1) * 0.5f;
        float radius = size * 0.5f - 2f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), new Vector2(center, center));
                float alpha;
                if (filled)
                {
                    alpha = Mathf.Clamp01(radius - d + 0.5f);
                }
                else
                {
                    float outer = Mathf.Clamp01(radius - d + 0.5f);
                    float inner = Mathf.Clamp01((radius - thickness) - d + 0.5f);
                    alpha = Mathf.Clamp01(outer - inner);
                }
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
            }
        }
        tex.Apply();
        return tex;
    }

    private static void EnsureIconsAreSprites()
    {
        if (!Directory.Exists(IconsFolder)) return;

        bool changed = false;
        string[] files = Directory.GetFiles(IconsFolder);
        foreach (string file in files)
        {
            if (file.EndsWith(".meta")) continue;
            string assetPath = file.Replace("\\", "/");
            var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer != null && (importer.textureType != TextureImporterType.Sprite || importer.spriteImportMode != SpriteImportMode.Single))
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.alphaIsTransparency = true;
                importer.mipmapEnabled = false;
                importer.SaveAndReimport();
                changed = true;
            }
        }
        if (changed) AssetDatabase.Refresh();
    }

    private static Sprite LoadIcon(string exactName, string fallbackKeyword)
    {
        if (!Directory.Exists(IconsFolder)) return null;

        string[] files = Directory.GetFiles(IconsFolder);
        Sprite fallbackMatch = null;

        foreach (string file in files)
        {
            if (file.EndsWith(".meta")) continue;
            string assetPath = file.Replace("\\", "/");
            string fileName = Path.GetFileNameWithoutExtension(assetPath);

            Sprite spr = LoadSpriteFromPath(assetPath);
            if (spr == null) continue;

            if (string.Equals(fileName, exactName, System.StringComparison.OrdinalIgnoreCase))
                return spr;

            if (fallbackMatch == null && fileName.ToLowerInvariant().Contains(fallbackKeyword.ToLowerInvariant()))
                fallbackMatch = spr;
        }
        return fallbackMatch;
    }

    private static Sprite LoadSpriteFromPath(string assetPath)
    {
        Sprite spr = AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
        if (spr != null) return spr;

        Object[] all = AssetDatabase.LoadAllAssetsAtPath(assetPath);
        foreach (Object o in all)
        {
            if (o is Sprite s) return s;
        }
        return null;
    }
}
#endif
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class MiniKuisController : MonoBehaviour
{
    [Header("Panel di Scene MiniKuis")]
    public GameObject panelKuis;
    public GameObject panelHasilKuis;

    [Header("Komponen Kuis (Layar 03)")]
    public Button btnTutupKuis;
    public TextMeshProUGUI txtNomorSoal;
    public RoundedProgressBar progressBar;
    public RectTransform cardPertanyaanRect;
    public TextMeshProUGUI txtPertanyaan;
    public TextMeshProUGUI txtFeedback;
    public Button[] btnOpsi = new Button[4];
    public Image[] imgOpsiBg = new Image[4];
    public Image[] imgOpsiBorder = new Image[4];
    public Image[] imgOpsiBadge = new Image[4];
    public TextMeshProUGUI[] txtOpsiBadge = new TextMeshProUGUI[4];
    public TextMeshProUGUI[] txtOpsiLabel = new TextMeshProUGUI[4];
    public TextMeshProUGUI[] txtOpsiStatus = new TextMeshProUGUI[4];
    public Button btnLanjut;
    public Image imgBtnLanjut;
    public TextMeshProUGUI txtBtnLanjut;

    [Header("Komponen Hasil Kuis (Layar 04)")]
    public Image imgSkorRing;
    public TextMeshProUGUI txtSkorAngka;
    public TextMeshProUGUI txtHasilJudul;
    public TextMeshProUGUI txtHasilSubjudul;
    public RectTransform confettiContainer;
    public Button btnUlangiKuis;
    public Button btnMenuUtama;

    [Header("Nama Scene MainMenu")]
    public string sceneMainMenu = "MainMenu";

    [Serializable]
    public struct SoalKuis
    {
        public string pertanyaan;
        public string[] pilihan;
        public int jawabanBenar; // 0=A, 1=B, 2=C, 3=D
        public string faktaSingkat;
    }

    private SoalKuis[] daftarSoal;
    private int indexSoal = 0;
    private bool sudahMenjawab = false;
    private int jumlahBenar = 0;
    private float currentProgress = 0f;

    private Vector2[] posisiAsliOpsi = new Vector2[4];
    private bool posisiSudahDisimpan = false;
    private Coroutine progressRoutine;
    private Coroutine hasilRoutine;
    private Coroutine confettiRoutine;
    private readonly List<GameObject> spawnedConfetti = new List<GameObject>();

    private static readonly Color ColOpsiNormalBg = new Color32(29, 64, 49, 235);
    private static readonly Color ColOpsiNormalBorder = new Color32(55, 96, 77, 160);
    private static readonly Color ColOpsiNormalBadge = new Color32(18, 45, 34, 255);

    private static readonly Color ColBenarBg = new Color32(34, 128, 84, 255);
    private static readonly Color ColBenarBorder = new Color32(115, 235, 168, 255);
    private static readonly Color ColBenarBadge = new Color32(255, 255, 255, 255);

    private static readonly Color ColSalahBg = new Color32(148, 42, 42, 245);
    private static readonly Color ColSalahBorder = new Color32(255, 118, 118, 255);
    private static readonly Color ColSalahBadge = new Color32(255, 224, 224, 255);

    private static readonly Color ColTeksNormal = new Color32(226, 240, 233, 255);
    private static readonly Color ColTeksGelap = new Color32(17, 56, 40, 255);
    private static readonly Color ColTeksMerahGelap = new Color32(120, 22, 22, 255);

    private static readonly Color ColBtnAktif = new Color32(236, 146, 15, 255);
    private static readonly Color ColBtnNonaktif = new Color32(110, 82, 40, 170);

    private static readonly Color[] ConfettiColors =
    {
        new Color32(246, 195, 67, 255),
        new Color32(54, 194, 125, 255),
        new Color32(236, 146, 15, 255),
        new Color32(255, 255, 255, 255),
        new Color32(118, 224, 245, 255),
        new Color32(255, 112, 142, 255)
    };

    private void Awake()
    {
        InisialisasiSoal();
    }

    private void Start()
    {
        SimpanPosisiAsliOpsi();

        if (btnTutupKuis != null) btnTutupKuis.onClick.AddListener(KembaliKeMainMenu);
        if (btnLanjut != null) btnLanjut.onClick.AddListener(LanjutSoal);
        if (btnUlangiKuis != null) btnUlangiKuis.onClick.AddListener(MulaiKuis);
        if (btnMenuUtama != null) btnMenuUtama.onClick.AddListener(KembaliKeMainMenu);

        for (int i = 0; i < btnOpsi.Length; i++)
        {
            int idx = i;
            if (btnOpsi[i] != null)
                btnOpsi[i].onClick.AddListener(() => PilihJawaban(idx));
        }

        MulaiKuis();
    }

    private void SimpanPosisiAsliOpsi()
    {
        if (posisiSudahDisimpan) return;
        for (int i = 0; i < 4; i++)
        {
            if (btnOpsi[i] != null)
                posisiAsliOpsi[i] = btnOpsi[i].GetComponent<RectTransform>().anchoredPosition;
        }
        posisiSudahDisimpan = true;
    }

    private void InisialisasiSoal()
    {
        daftarSoal = new SoalKuis[]
        {
            new SoalKuis
            {
                pertanyaan = "Komodo berasal dari daerah mana di Indonesia?",
                pilihan = new[] { "Sumatera", "Nusa Tenggara Timur", "Kalimantan", "Papua" },
                jawabanBenar = 1,
                faktaSingkat = "Komodo hidup di Pulau Komodo, Rinca, dan Flores (NTT)."
            },
            new SoalKuis
            {
                pertanyaan = "Apa makanan utama Komodo (Varanus komodoensis) di alam liar?",
                pilihan = new[] { "Buah-buahan dan dedaunan", "Rusa, babi hutan, dan kerbau", "Ikan laut dan kepiting", "Serangga dan nektar bunga" },
                jawabanBenar = 1,
                faktaSingkat = "Komodo adalah karnivora puncak pemangsa rusa dan babi hutan."
            },
            new SoalKuis
            {
                pertanyaan = "Apa nama ilmiah dari Harimau Sumatera?",
                pilihan = new[] { "Varanus komodoensis", "Pongo pygmaeus", "Panthera tigris sumatrae", "Rhinoceros sondaicus" },
                jawabanBenar = 2,
                faktaSingkat = "Harimau Sumatera memiliki nama ilmiah Panthera tigris sumatrae."
            },
            new SoalKuis
            {
                pertanyaan = "Bagaimana status konservasi Harimau Sumatera menurut IUCN?",
                pilihan = new[] { "Risiko Rendah (LC)", "Rentan (VU)", "Terancam (EN)", "Kritis (CR)" },
                jawabanBenar = 3,
                faktaSingkat = "Harimau Sumatera berstatus Kritis (Critically Endangered / CR)."
            },
            new SoalKuis
            {
                pertanyaan = "Di pulau manakah habitat alami Orangutan (Pongo pygmaeus)?",
                pilihan = new[] { "Pulau Kalimantan", "Pulau Jawa", "Pulau Sulawesi", "Pulau Bali" },
                jawabanBenar = 0,
                faktaSingkat = "Pongo pygmaeus merupakan Orangutan endemik hutan Kalimantan."
            },
            new SoalKuis
            {
                pertanyaan = "Apa makanan utama Orangutan di hutan hujan tropis?",
                pilihan = new[] { "Daging rusa dan kijang", "Buah-buahan, daun muda, dan serangga", "Rumput sabana kering", "Ikan sungai dan katak" },
                jawabanBenar = 1,
                faktaSingkat = "Orangutan adalah frugivora/omnivora yang dominan memakan buah."
            },
            new SoalKuis
            {
                pertanyaan = "Habitat terakhir Badak Jawa di Indonesia berada di kawasan...",
                pilihan = new[] { "Taman Nasional Komodo", "Taman Nasional Ujung Kulon", "Taman Nasional Lorentz", "Taman Nasional Kerinci Seblat" },
                jawabanBenar = 1,
                faktaSingkat = "Badak Jawa kini hanya tersisa di Taman Nasional Ujung Kulon, Banten."
            },
            new SoalKuis
            {
                pertanyaan = "Apa jenis makanan utama Badak Jawa (Rhinoceros sondaicus)?",
                pilihan = new[] { "Karnivora pemakan daging", "Herbivora pemakan tunas dan dedaunan", "Pemakan ikan dan kerang", "Pemakan biji-bijian kecil" },
                jawabanBenar = 1,
                faktaSingkat = "Badak Jawa adalah herbivora yang memakan tunas, ranting, dan daun."
            },
            new SoalKuis
            {
                pertanyaan = "Burung Cenderawasih (Paradisaea apoda) berasal dari wilayah...",
                pilihan = new[] { "Sumatera Utara", "Jawa Barat", "Sulawesi Selatan", "Papua dan Kepulauan Aru" },
                jawabanBenar = 3,
                faktaSingkat = "Burung Cenderawasih adalah satwa ikonik dari Papua dan Kepulauan Aru."
            },
            new SoalKuis
            {
                pertanyaan = "Di mana habitat alami Burung Cenderawasih ditemukan?",
                pilihan = new[] { "Hutan hujan tropis dataran rendah", "Padang pasir dan sabana kering", "Pantai berkarang dan laut dangkal", "Puncak bersalju pegunungan" },
                jawabanBenar = 0,
                faktaSingkat = "Cenderawasih hidup di kanopi hutan hujan tropis dataran rendah."
            }
        };
    }

    public void MulaiKuis()
    {
        HentikanAnimasiHasil();
        BersihkanConfetti();

        indexSoal = 0;
        jumlahBenar = 0;
        sudahMenjawab = false;
        currentProgress = 0f;

        if (panelKuis != null) panelKuis.SetActive(true);
        if (panelHasilKuis != null) panelHasilKuis.SetActive(false);

        if (progressBar != null) progressBar.SetProgress(0f);

        TampilkanSoal();
    }

    private void TampilkanSoal()
    {
        StopAllCoroutines();
        SimpanPosisiAsliOpsi();

        SoalKuis soal = daftarSoal[indexSoal];
        sudahMenjawab = false;

        if (txtNomorSoal != null)
            txtNomorSoal.text = $"Soal {indexSoal + 1}/{daftarSoal.Length}";

        float targetProgress = (float)(indexSoal + 1) / daftarSoal.Length;
        progressRoutine = StartCoroutine(AnimasiProgressBar(targetProgress));

        if (txtPertanyaan != null)
            txtPertanyaan.text = soal.pertanyaan;

        if (txtFeedback != null)
            txtFeedback.text = "";

        if (cardPertanyaanRect != null)
            StartCoroutine(AnimasiPopMasuk(cardPertanyaanRect));

        for (int i = 0; i < 4; i++)
        {
            if (btnOpsi[i] != null)
            {
                btnOpsi[i].interactable = true;
                var rt = btnOpsi[i].GetComponent<RectTransform>();
                rt.anchoredPosition = posisiAsliOpsi[i];
                rt.localScale = Vector3.one;
            }

            if (txtOpsiLabel[i] != null)
                txtOpsiLabel[i].text = soal.pilihan[i];

            ResetTampilanOpsi(i);
        }

        if (txtBtnLanjut != null)
            txtBtnLanjut.text = (indexSoal == daftarSoal.Length - 1) ? "Lihat Hasil  ->" : "Lanjut  ->";

        SetStatusTombolLanjut(false);
    }

    private void PilihJawaban(int indexDipilih)
    {
        if (sudahMenjawab) return;
        sudahMenjawab = true;

        SoalKuis soal = daftarSoal[indexSoal];
        bool benar = (indexDipilih == soal.jawabanBenar);

        for (int i = 0; i < 4; i++)
        {
            if (btnOpsi[i] != null) btnOpsi[i].interactable = false;
        }

        if (benar)
        {
            jumlahBenar++;
            SetOpsiBenar(indexDipilih);
            StartCoroutine(AnimasiBounceBenar(btnOpsi[indexDipilih].GetComponent<RectTransform>()));

            if (txtFeedback != null)
            {
                txtFeedback.color = new Color32(125, 238, 172, 255);
                txtFeedback.text = $"Benar! {soal.faktaSingkat}";
            }
        }
        else
        {
            SetOpsiSalah(indexDipilih);
            StartCoroutine(AnimasiShakeSalah(btnOpsi[indexDipilih].GetComponent<RectTransform>(), posisiAsliOpsi[indexDipilih]));

            SetOpsiBenar(soal.jawabanBenar);
            StartCoroutine(AnimasiBounceBenar(btnOpsi[soal.jawabanBenar].GetComponent<RectTransform>()));

            if (txtFeedback != null)
            {
                txtFeedback.color = new Color32(255, 168, 168, 255);
                txtFeedback.text = $"Kurang tepat. {soal.faktaSingkat}";
            }
        }

        SetStatusTombolLanjut(true);
    }

    private void ResetTampilanOpsi(int i)
    {
        if (imgOpsiBg[i] != null) imgOpsiBg[i].color = ColOpsiNormalBg;
        if (imgOpsiBorder[i] != null) imgOpsiBorder[i].color = ColOpsiNormalBorder;
        if (imgOpsiBadge[i] != null) imgOpsiBadge[i].color = ColOpsiNormalBadge;
        if (txtOpsiBadge[i] != null) txtOpsiBadge[i].color = ColTeksNormal;
        if (txtOpsiStatus[i] != null) txtOpsiStatus[i].gameObject.SetActive(false);
    }

    private void SetOpsiBenar(int i)
    {
        if (imgOpsiBg[i] != null) imgOpsiBg[i].color = ColBenarBg;
        if (imgOpsiBorder[i] != null) imgOpsiBorder[i].color = ColBenarBorder;
        if (imgOpsiBadge[i] != null) imgOpsiBadge[i].color = ColBenarBadge;
        if (txtOpsiBadge[i] != null) txtOpsiBadge[i].color = ColTeksGelap;
        if (txtOpsiStatus[i] != null)
        {
            txtOpsiStatus[i].text = "v";
            txtOpsiStatus[i].color = new Color32(140, 255, 185, 255);
            txtOpsiStatus[i].gameObject.SetActive(true);
        }
    }

    private void SetOpsiSalah(int i)
    {
        if (imgOpsiBg[i] != null) imgOpsiBg[i].color = ColSalahBg;
        if (imgOpsiBorder[i] != null) imgOpsiBorder[i].color = ColSalahBorder;
        if (imgOpsiBadge[i] != null) imgOpsiBadge[i].color = ColSalahBadge;
        if (txtOpsiBadge[i] != null) txtOpsiBadge[i].color = ColTeksMerahGelap;
        if (txtOpsiStatus[i] != null)
        {
            txtOpsiStatus[i].text = "x";
            txtOpsiStatus[i].color = new Color32(255, 180, 180, 255);
            txtOpsiStatus[i].gameObject.SetActive(true);
        }
    }

    private void SetStatusTombolLanjut(bool aktif)
    {
        if (btnLanjut != null) btnLanjut.interactable = aktif;
        if (imgBtnLanjut != null) imgBtnLanjut.color = aktif ? ColBtnAktif : ColBtnNonaktif;
    }

    private void LanjutSoal()
    {
        if (!sudahMenjawab) return;

        indexSoal++;
        if (indexSoal < daftarSoal.Length)
            TampilkanSoal();
        else
            TampilkanHasil();
    }

    private void TampilkanHasil()
    {
        StopAllCoroutines();

        if (panelKuis != null) panelKuis.SetActive(false);
        if (panelHasilKuis != null) panelHasilKuis.SetActive(true);

        int skor = Mathf.RoundToInt(((float)jumlahBenar / daftarSoal.Length) * 100f);

        if (txtHasilJudul != null)
        {
            if (skor >= 80) txtHasilJudul.text = "Hebat, Pelindung Satwa!";
            else if (skor >= 60) txtHasilJudul.text = "Bagus, Terus Belajar!";
            else txtHasilJudul.text = "Yuk, Scan Kartu AR Lagi!";
        }

        if (txtHasilSubjudul != null)
            txtHasilSubjudul.text = $"Kamu menjawab {jumlahBenar} dari {daftarSoal.Length} soal dengan benar. Terus belajar dan lestarikan satwa Indonesia.";

        hasilRoutine = StartCoroutine(AnimasiSkorHasil(skor));
        confettiRoutine = StartCoroutine(AnimasiConfetti(skor >= 60 ? 55 : 25));
    }

    private IEnumerator AnimasiProgressBar(float target)
    {
        if (progressBar == null) yield break;
        float start = currentProgress;
        float durasi = 0.35f;
        float t = 0f;

        while (t < durasi)
        {
            t += Time.deltaTime;
            float ease = 1f - Mathf.Pow(1f - Mathf.Clamp01(t / durasi), 3f);
            currentProgress = Mathf.Lerp(start, target, ease);
            progressBar.SetProgress(currentProgress);
            yield return null;
        }
        currentProgress = target;
        progressBar.SetProgress(target);
    }

    private IEnumerator AnimasiPopMasuk(RectTransform rt)
    {
        if (rt == null) yield break;
        float durasi = 0.22f;
        float t = 0f;
        while (t < durasi)
        {
            t += Time.deltaTime;
            float p = Mathf.Clamp01(t / durasi);
            float scale = Mathf.Lerp(0.94f, 1f, 1f - Mathf.Pow(1f - p, 3f));
            rt.localScale = new Vector3(scale, scale, 1f);
            yield return null;
        }
        rt.localScale = Vector3.one;
    }

    private IEnumerator AnimasiBounceBenar(RectTransform rt)
    {
        if (rt == null) yield break;
        float durasi = 0.28f;
        float t = 0f;
        while (t < durasi)
        {
            t += Time.deltaTime;
            float p = Mathf.Clamp01(t / durasi);
            float scale = 1f + Mathf.Sin(p * Mathf.PI) * 0.055f;
            rt.localScale = new Vector3(scale, scale, 1f);
            yield return null;
        }
        rt.localScale = Vector3.one;
    }

    private IEnumerator AnimasiShakeSalah(RectTransform rt, Vector2 asal)
    {
        if (rt == null) yield break;
        float durasi = 0.34f;
        float amplitudo = 11f;
        float t = 0f;

        while (t < durasi)
        {
            t += Time.deltaTime;
            float p = Mathf.Clamp01(t / durasi);
            float redaman = 1f - p;
            float offsetX = Mathf.Sin(p * Mathf.PI * 6f) * amplitudo * redaman;
            rt.anchoredPosition = new Vector2(asal.x + offsetX, asal.y);
            yield return null;
        }
        rt.anchoredPosition = asal;
    }

    private IEnumerator AnimasiSkorHasil(int targetSkor)
    {
        if (imgSkorRing != null) imgSkorRing.fillAmount = 0f;
        if (txtSkorAngka != null) txtSkorAngka.text = "0";

        float durasi = 0.9f;
        float t = 0f;
        float targetFill = targetSkor / 100f;

        while (t < durasi)
        {
            t += Time.deltaTime;
            float ease = 1f - Mathf.Pow(1f - Mathf.Clamp01(t / durasi), 3f);

            if (imgSkorRing != null)
                imgSkorRing.fillAmount = Mathf.Lerp(0f, targetFill, ease);

            if (txtSkorAngka != null)
                txtSkorAngka.text = Mathf.RoundToInt(Mathf.Lerp(0f, targetSkor, ease)).ToString();

            yield return null;
        }

        if (imgSkorRing != null) imgSkorRing.fillAmount = targetFill;
        if (txtSkorAngka != null) txtSkorAngka.text = targetSkor.ToString();
    }

    private IEnumerator AnimasiConfetti(int jumlahPartikel)
    {
        if (confettiContainer == null) yield break;
        BersihkanConfetti();

        for (int i = 0; i < jumlahPartikel; i++)
        {
            StartCoroutine(GerakkanSatuConfetti(i * 0.03f));
        }
        yield return null;
    }

    private IEnumerator GerakkanSatuConfetti(float delay)
    {
        yield return new WaitForSeconds(delay);
        if (confettiContainer == null || !panelHasilKuis.activeInHierarchy) yield break;

        GameObject piece = new GameObject("ConfettiPiece", typeof(RectTransform), typeof(Image));
        piece.transform.SetParent(confettiContainer, false);
        spawnedConfetti.Add(piece);

        var img = piece.GetComponent<Image>();
        img.color = ConfettiColors[UnityEngine.Random.Range(0, ConfettiColors.Length)];
        img.raycastTarget = false;

        var rt = piece.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 1f);
        rt.anchorMax = new Vector2(0.5f, 1f);

        float width = UnityEngine.Random.Range(6f, 12f);
        float height = UnityEngine.Random.Range(10f, 18f);
        rt.sizeDelta = new Vector2(width, height);

        float startX = UnityEngine.Random.Range(-190f, 190f);
        float startY = UnityEngine.Random.Range(10f, 80f);
        float speedY = UnityEngine.Random.Range(220f, 380f);
        float swayAmp = UnityEngine.Random.Range(18f, 48f);
        float swayFreq = UnityEngine.Random.Range(2.5f, 5.5f);
        float rotSpeed = UnityEngine.Random.Range(-360f, 360f);
        float phase = UnityEngine.Random.Range(0f, Mathf.PI * 2f);

        float durasi = UnityEngine.Random.Range(2.4f, 3.6f);
        float t = 0f;

        while (t < durasi && piece != null)
        {
            t += Time.deltaTime;
            float x = startX + Mathf.Sin(t * swayFreq + phase) * swayAmp;
            float y = startY - speedY * t;
            rt.anchoredPosition = new Vector2(x, y);
            rt.localEulerAngles = new Vector3(0f, 0f, t * rotSpeed);

            if (t > durasi * 0.75f)
            {
                Color c = img.color;
                c.a = Mathf.Clamp01(1f - (t - durasi * 0.75f) / (durasi * 0.25f));
                img.color = c;
            }
            yield return null;
        }

        if (piece != null)
        {
            spawnedConfetti.Remove(piece);
            Destroy(piece);
        }
    }

    private void HentikanAnimasiHasil()
    {
        if (hasilRoutine != null) StopCoroutine(hasilRoutine);
        if (confettiRoutine != null) StopCoroutine(confettiRoutine);
        if (progressRoutine != null) StopCoroutine(progressRoutine);
    }

    private void BersihkanConfetti()
    {
        for (int i = spawnedConfetti.Count - 1; i >= 0; i--)
        {
            if (spawnedConfetti[i] != null) Destroy(spawnedConfetti[i]);
        }
        spawnedConfetti.Clear();
    }

    public void KembaliKeMainMenu()
    {
        if (Application.CanStreamedLevelBeLoaded(sceneMainMenu))
            SceneManager.LoadScene(sceneMainMenu);
        else
            Debug.LogWarning($"[FaunaNusantara AR] Scene '{sceneMainMenu}' belum ada di Build Profiles -> Scene List.");
    }
}
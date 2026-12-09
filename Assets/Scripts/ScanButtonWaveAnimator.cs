using UnityEngine;
using UnityEngine.UI;

public class ScanButtonWaveAnimator : MonoBehaviour
{
    [Header("Pengaturan Gelombang Profesional (Stroke Tebal -> Tipis)")]
    [Range(0.25f, 2f)] public float kecepatanGelombang = 0.58f;
    [Range(1, 4)] public int jumlahGelombang = 3;
    [Range(40f, 90f)] public float radiusAwal = 58f;
    [Range(95f, 165f)] public float radiusAkhir = 132f;
    [Range(4f, 24f)] public float strokeAwal = 14f;
    [Range(0.5f, 6f)] public float strokeAkhir = 1.2f;

    [Header("Warna Gelombang")]
    public Color warnaAwal = new Color32(150, 255, 200, 175);
    public Color warnaAkhir = new Color32(54, 194, 125, 0);

    [Header("Animasi Radar & Ikon")]
    [Range(20f, 180f)] public float kecepatanPutarScanner = 72f;
    [Range(0f, 0.1f)] public float amplitudoDenyutIkon = 0.038f;

    [Header("Referensi Elemen (Terisi Otomatis)")]
    public RectTransform[] waveRings;
    public Image[] waveRingImages;
    public RectTransform scannerArcRect;
    public RectTransform midCircleRect;
    public RectTransform cameraIconRect;

    private ProceduralWaveRing[] dynamicRings;

    private void Start()
    {
        // Sembunyikan wave ring PNG lama agar digantikan vector ring dinamis
        if (waveRingImages != null)
        {
            for (int i = 0; i < waveRingImages.Length; i++)
            {
                if (waveRingImages[i] != null)
                    waveRingImages[i].gameObject.SetActive(false);
            }
        }

        BuatDynamicWaveRings();
    }

    private void BuatDynamicWaveRings()
    {
        int count = Mathf.Clamp(jumlahGelombang, 1, 4);
        dynamicRings = new ProceduralWaveRing[count];

        int insertIndex = midCircleRect != null ? midCircleRect.GetSiblingIndex() : 0;

        for (int i = 0; i < count; i++)
        {
            GameObject ringObj = new GameObject($"ProWaveRing_{i + 1}", typeof(RectTransform), typeof(CanvasRenderer));
            ringObj.layer = gameObject.layer;
            ringObj.transform.SetParent(transform, false);
            ringObj.transform.SetSiblingIndex(insertIndex);

            var rt = ringObj.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = new Vector2(radiusAkhir * 2.2f, radiusAkhir * 2.2f);
            rt.localScale = Vector3.one;

            var graphic = ringObj.AddComponent<ProceduralWaveRing>();
            graphic.raycastTarget = false;
            dynamicRings[i] = graphic;
        }
    }

    private void Update()
    {
        float t = Time.time;

        // 1. Gelombang radar profesional: membesar halus (ease-out) sambil stroke menipis (tebal -> tipis)
        if (dynamicRings != null)
        {
            int count = dynamicRings.Length;
            for (int i = 0; i < count; i++)
            {
                var ring = dynamicRings[i];
                if (ring == null) continue;

                float phase = (t * kecepatanGelombang + (float)i / count) % 1f;

                // Cubic ease-out: keluar bertenaga di awal, melambat elegan di ujung
                float radiusEase = 1f - Mathf.Pow(1f - phase, 3f);
                // Quadratic ease-out untuk penipisan stroke yang halus
                float strokeEase = 1f - Mathf.Pow(1f - phase, 2.2f);

                float currentRadius = Mathf.Lerp(radiusAwal, radiusAkhir, radiusEase);
                float currentStroke = Mathf.Lerp(strokeAwal, strokeAkhir, strokeEase);

                // Fade-in super cepat di 12% awal, lalu memudar mulus ke 0
                float fadeIn = Mathf.Clamp01(phase / 0.12f);
                float fadeOut = Mathf.Pow(1f - phase, 1.5f);
                Color col = Color.Lerp(warnaAwal, warnaAkhir, phase);
                col.a = warnaAwal.a * fadeIn * fadeOut;

                ring.UpdateRing(currentRadius, currentStroke, col);
            }
        }

        // 2. Busur scanner berputar dengan ritme akselerasi halus (tidak kaku)
        if (scannerArcRect != null)
        {
            float speedMod = 1f + 0.35f * Mathf.Sin(t * 1.6f);
            scannerArcRect.Rotate(0f, 0f, -kecepatanPutarScanner * speedMod * Time.deltaTime);
        }

        // 3. Lingkaran tengah berdenyut sinkron dengan pancaran gelombang
        if (midCircleRect != null)
        {
            float pulse = Mathf.Sin(t * kecepatanGelombang * Mathf.PI * 2f);
            float midScale = 1f + pulse * 0.032f;
            midCircleRect.localScale = new Vector3(midScale, midScale, 1f);
        }

        // 4. Ikon kamera bernapas lembut dan elegan
        if (cameraIconRect != null)
        {
            float iconScale = 1f + Mathf.Sin(t * 2.4f + 0.5f) * amplitudoDenyutIkon;
            cameraIconRect.localScale = new Vector3(iconScale, iconScale, 1f);
        }
    }
}

/// <summary>
/// Vector UI Ring dengan anti-aliasing halus dan ketebalan stroke dinamis setiap frame.
/// </summary>
public class ProceduralWaveRing : MaskableGraphic
{
    private float radius = 60f;
    private float thickness = 10f;
    private const int Segments = 96;
    private const float Feather = 1.6f;

    public void UpdateRing(float newRadius, float newThickness, Color newColor)
    {
        radius = Mathf.Max(2f, newRadius);
        thickness = Mathf.Max(0.4f, newThickness);
        color = newColor;
        SetVerticesDirty();
    }

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();
        if (color.a <= 0.002f) return;

        float halfThick = thickness * 0.5f;
        float r0 = Mathf.Max(0.5f, radius - halfThick - Feather);
        float r1 = Mathf.Max(0.5f, radius - halfThick);
        float r2 = radius + halfThick;
        float r3 = radius + halfThick + Feather;

        Color32 solidCol = color;
        Color32 fadeCol = new Color32(solidCol.r, solidCol.g, solidCol.b, 0);

        UIVertex vert = UIVertex.simpleVert;

        for (int i = 0; i <= Segments; i++)
        {
            float angle = ((float)i / Segments) * Mathf.PI * 2f;
            float cos = Mathf.Cos(angle);
            float sin = Mathf.Sin(angle);

            vert.color = fadeCol;
            vert.position = new Vector3(cos * r0, sin * r0, 0f);
            vh.AddVert(vert);

            vert.color = solidCol;
            vert.position = new Vector3(cos * r1, sin * r1, 0f);
            vh.AddVert(vert);

            vert.color = solidCol;
            vert.position = new Vector3(cos * r2, sin * r2, 0f);
            vh.AddVert(vert);

            vert.color = fadeCol;
            vert.position = new Vector3(cos * r3, sin * r3, 0f);
            vh.AddVert(vert);
        }

        for (int i = 0; i < Segments; i++)
        {
            int cur = i * 4;
            int nxt = (i + 1) * 4;

            // Band 1: Inner anti-alias feather
            AddQuad(vh, cur + 0, cur + 1, nxt + 1, nxt + 0);
            // Band 2: Solid ring body
            AddQuad(vh, cur + 1, cur + 2, nxt + 2, nxt + 1);
            // Band 3: Outer anti-alias feather
            AddQuad(vh, cur + 2, cur + 3, nxt + 3, nxt + 2);
        }
    }

    private static void AddQuad(VertexHelper vh, int a, int b, int c, int d)
    {
        vh.AddTriangle(a, b, c);
        vh.AddTriangle(a, c, d);
    }
}
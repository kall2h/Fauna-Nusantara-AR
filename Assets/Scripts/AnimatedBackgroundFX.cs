using UnityEngine;
using UnityEngine.UI;

public class AnimatedBackgroundFX : MonoBehaviour
{
    [Header("Sprite Cahaya Lembut (Terisi Otomatis)")]
    public Sprite softOrbSprite;

    [Header("Pengaturan Animasi Latar Belakang")]
    [Range(0.2f, 3f)] public float kecepatanGerak = 1f;
    [Range(0.02f, 0.25f)] public float transparansiCahaya = 0.11f;
    public int jumlahKunang = 12;

    private struct FloatingOrb
    {
        public RectTransform rect;
        public Image image;
        public Vector2 basePos;
        public Vector2 amp;
        public Vector2 freq;
        public float phase;
        public float baseAlpha;
    }

    private struct RisingMote
    {
        public RectTransform rect;
        public Image image;
        public float x;
        public float speedY;
        public float swayAmp;
        public float phase;
    }

    private FloatingOrb[] orbs;
    private RisingMote[] motes;
    private Image bgImage;

    private void Start()
    {
        bgImage = GetComponent<Image>();
        BuatEfekLatar();
    }

    private void BuatEfekLatar()
    {
        GameObject fxRoot = new GameObject("BG_AnimatedFX", typeof(RectTransform));
        fxRoot.layer = gameObject.layer;
        fxRoot.transform.SetParent(transform, false);
        var rootRt = fxRoot.GetComponent<RectTransform>();
        rootRt.anchorMin = Vector2.zero;
        rootRt.anchorMax = Vector2.one;
        rootRt.offsetMin = Vector2.zero;
        rootRt.offsetMax = Vector2.zero;

        // 5 Cahaya Aurora / Bokeh lembut bergerak lambat
        Color[] orbColors =
        {
            new Color32(46, 168, 114, 255), // Hijau Emerald
            new Color32(236, 165, 32, 255), // Emas Hangat
            new Color32(34, 138, 96, 255),  // Hijau Hutan Terang
            new Color32(95, 210, 152, 255), // Mint Lembut
            new Color32(214, 140, 28, 255)  // Amber Hangat
        };

        Vector2[] startPositions =
        {
            new Vector2(-120, 260),
            new Vector2(130, 140),
            new Vector2(-90, -160),
            new Vector2(120, -280),
            new Vector2(0, 20)
        };

        float[] orbSizes = { 320f, 260f, 300f, 250f, 220f };

        orbs = new FloatingOrb[5];
        for (int i = 0; i < orbs.Length; i++)
        {
            GameObject o = new GameObject($"GlowOrb_{i}", typeof(RectTransform), typeof(Image));
            o.layer = gameObject.layer;
            o.transform.SetParent(fxRoot.transform, false);

            var img = o.GetComponent<Image>();
            img.sprite = softOrbSprite;
            img.raycastTarget = false;
            Color c = orbColors[i % orbColors.Length];
            float alpha = (i % 2 == 1) ? transparansiCahaya * 0.7f : transparansiCahaya;
            c.a = alpha;
            img.color = c;

            var rt = o.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(orbSizes[i], orbSizes[i]);
            rt.anchoredPosition = startPositions[i];

            orbs[i] = new FloatingOrb
            {
                rect = rt,
                image = img,
                basePos = startPositions[i],
                amp = new Vector2(Random.Range(28f, 58f), Random.Range(35f, 70f)),
                freq = new Vector2(Random.Range(0.22f, 0.42f), Random.Range(0.18f, 0.36f)),
                phase = i * 1.35f,
                baseAlpha = alpha
            };
        }

        // Partikel cahaya kecil melayang naik pelan (nuansa hutan tropis)
        int count = Mathf.Clamp(jumlahKunang, 0, 24);
        motes = new RisingMote[count];
        for (int i = 0; i < count; i++)
        {
            GameObject m = new GameObject($"Mote_{i}", typeof(RectTransform), typeof(Image));
            m.layer = gameObject.layer;
            m.transform.SetParent(fxRoot.transform, false);

            var img = m.GetComponent<Image>();
            img.sprite = softOrbSprite;
            img.raycastTarget = false;
            img.color = (i % 3 == 0)
                ? new Color(0.96f, 0.78f, 0.30f, 0.28f)
                : new Color(0.52f, 0.92f, 0.72f, 0.24f);

            var rt = m.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            float sz = Random.Range(6f, 14f);
            rt.sizeDelta = new Vector2(sz, sz);

            float x = Random.Range(-185f, 185f);
            float y = Random.Range(-460f, 460f);
            rt.anchoredPosition = new Vector2(x, y);

            motes[i] = new RisingMote
            {
                rect = rt,
                image = img,
                x = x,
                speedY = Random.Range(14f, 30f),
                swayAmp = Random.Range(10f, 26f),
                phase = Random.Range(0f, Mathf.PI * 2f)
            };
        }
    }

    private void Update()
    {
        float t = Time.time * kecepatanGerak;

        // Denyut warna halus pada background utama
        if (bgImage != null)
        {
            float breathe = 0.96f + Mathf.Sin(t * 0.5f) * 0.04f;
            bgImage.color = new Color(breathe, 1f, breathe, 1f);
        }

        if (orbs != null)
        {
            for (int i = 0; i < orbs.Length; i++)
            {
                var orb = orbs[i];
                if (orb.rect == null) continue;

                float x = orb.basePos.x + Mathf.Sin(t * orb.freq.x + orb.phase) * orb.amp.x;
                float y = orb.basePos.y + Mathf.Cos(t * orb.freq.y + orb.phase) * orb.amp.y;
                orb.rect.anchoredPosition = new Vector2(x, y);

                float scale = 1f + Mathf.Sin(t * 0.6f + orb.phase) * 0.12f;
                orb.rect.localScale = new Vector3(scale, scale, 1f);

                Color c = orb.image.color;
                c.a = orb.baseAlpha * (0.75f + 0.25f * Mathf.Sin(t * 0.8f + orb.phase));
                orb.image.color = c;
            }
        }

        if (motes != null)
        {
            for (int i = 0; i < motes.Length; i++)
            {
                var mote = motes[i];
                if (mote.rect == null) continue;

                Vector2 pos = mote.rect.anchoredPosition;
                pos.y += mote.speedY * Time.deltaTime * kecepatanGerak;
                if (pos.y > 480f)
                {
                    pos.y = -480f;
                    mote.x = Random.Range(-185f, 185f);
                    motes[i] = mote;
                }
                pos.x = mote.x + Mathf.Sin(t * 1.1f + mote.phase) * mote.swayAmp;
                mote.rect.anchoredPosition = pos;
            }
        }
    }
}
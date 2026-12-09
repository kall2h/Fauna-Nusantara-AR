using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [Header("Tombol di Scene MainMenu")]
    public Button btnMulaiScanAR;
    public Button btnPanduan;
    public Button btnMiniKuis;
    public Button btnKeluar;

    [Header("Tombol Kembali (di Scene Panduan / Lainnya)")]
    public Button btnKembaliMainMenu;

    [Header("Nama Scene Tujuan")]
    public string sceneMainMenu = "MainMenu";
    public string scenePanduan = "Panduan";
    public string sceneMiniKuis = "MiniKuis";
    public string sceneAR = "ARCamera2";

    private void Start()
    {
        if (btnMulaiScanAR != null) btnMulaiScanAR.onClick.AddListener(() => PindahScene(sceneAR));
        if (btnPanduan != null) btnPanduan.onClick.AddListener(() => PindahScene(scenePanduan));
        if (btnMiniKuis != null) btnMiniKuis.onClick.AddListener(() => PindahScene(sceneMiniKuis));
        if (btnKembaliMainMenu != null) btnKembaliMainMenu.onClick.AddListener(() => PindahScene(sceneMainMenu));
        if (btnKeluar != null) btnKeluar.onClick.AddListener(KeluarAplikasi);
    }

    public void PindahScene(string namaScene)
    {
        if (Application.CanStreamedLevelBeLoaded(namaScene))
        {
            SceneManager.LoadScene(namaScene);
        }
        else
        {
            Debug.LogWarning($"[FaunaNusantara AR] Scene '{namaScene}' belum ada di Build Profiles -> Scene List.");
        }
    }

    public void KeluarAplikasi()
    {
        Debug.Log("[FaunaNusantara AR] Keluar dari aplikasi.");
        Application.Quit();
    }
}
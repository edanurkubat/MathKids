using UnityEngine;
using UnityEngine.SceneManagement;

public class PanelCikarmaEglence1 : MonoBehaviour
{
    // Ana Sayfa butonuna basýlýnca
    public void AnaSayfayaGit()
    {
        SceneManager.LoadScene("MainScene");
    }

    // Tekrar butonuna basýlýnca
    public void TekrarOyna()
    {
        SceneManager.LoadScene("Eglence1");
    }

    // Sonraki seviye butonuna basýlýnca
    public void SonrakiSeviye()
    {
        SceneManager.LoadScene("Eglence2"); // Sonraki seviye ne ise onu yaz
    }
}
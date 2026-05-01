using UnityEngine;
using UnityEngine.SceneManagement;

public class PanelCikarma2 : MonoBehaviour
{
    // Ana Sayfa butonuna basýlýnca
    public void AnaSayfayaGit()
    {
        SceneManager.LoadScene("MainScene");
    }

    // Tekrar butonuna basýlýnca
    public void TekrarOyna()
    {
        SceneManager.LoadScene("Cikarma2");
    }

    // Sonraki seviye butonuna basýlýnca
    public void SonrakiSeviye()
    {
        SceneManager.LoadScene("Carpma1"); // Sonraki seviye ne ise onu yaz
    }
}
using UnityEngine;
using UnityEngine.SceneManagement;

public class PanelCikarma1 : MonoBehaviour
{
    // Ana Sayfa butonuna basýlýnca
    public void AnaSayfayaGit()
    {
        SceneManager.LoadScene("MainScene");
    }

    // Tekrar butonuna basýlýnca
    public void TekrarOyna()
    {
        SceneManager.LoadScene("Cikarma1");
    }

    // Sonraki seviye butonuna basýlýnca
    public void SonrakiSeviye()
    {
        SceneManager.LoadScene("Cikarma2");
    }
}
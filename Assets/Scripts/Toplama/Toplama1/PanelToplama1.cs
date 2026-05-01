using UnityEngine;
using UnityEngine.SceneManagement;

public class PanelButonlari : MonoBehaviour
{
    // Ana Sayfa butonuna basýlýnca
    public void AnaSayfayaGit()
    {
        SceneManager.LoadScene("MainScene");
    }

    // Tekrar butonuna basýlýnca
    public void TekrarOyna()
    {
        SceneManager.LoadScene("Toplama1");
    }

    // Sonraki seviye butonuna basýlýnca
    public void SonrakiSeviye()
    {
        SceneManager.LoadScene("Toplama2");
    }
}
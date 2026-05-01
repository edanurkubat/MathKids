using UnityEngine;
using UnityEngine.SceneManagement;

public class PanelToplama2 : MonoBehaviour
{
    // Ana Sayfa butonuna basýlýnca
    public void AnaSayfayaGit()
    {
        SceneManager.LoadScene("MainScene");
    }

    // Tekrar butonuna basýlýnca
    public void TekrarOyna()
    {
        SceneManager.LoadScene("Toplama2");
    }

    // Sonraki seviye butonuna basýlýnca
   
}

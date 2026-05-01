using UnityEngine;
using TMPro;

public class SkorPanelKontrol : MonoBehaviour
{
    public GameObject skorPanel;
    public TextMeshProUGUI skorText;

    void Start()
    {
        if (skorPanel != null)
        {
            skorPanel.SetActive(false);
        }
    }

    public void PaneliAc()
    {
        if (skorPanel != null)
        {
            skorPanel.SetActive(true);
        }

        // Skoru göster
        if (skorText != null)
        {
            // Direkt PlayerPrefs'ten oku (SkorManager'a gerek yok)
            int skor = PlayerPrefs.GetInt("ToplamSkor", 0);
            skorText.text = "Toplam Skor: " + skor;
        }
    }

    public void PaneliKapat()
    {
        if (skorPanel != null)
        {
            skorPanel.SetActive(false);
        }
    }
}
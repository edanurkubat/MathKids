using UnityEngine;
using TMPro;

public class SkorUIBaglayici : MonoBehaviour
{
    public TextMeshProUGUI skorText;

    void Start()
    {
        BaglantiyiKur();
    }

    void BaglantiyiKur()
    {
        if (SkorManager.Instance != null && skorText != null)
        {
            SkorManager.Instance.UIBagla(skorText);
            Debug.Log("Skor UI baðlandý! Mevcut skor: " + SkorManager.Instance.ToplamSkorGetir());
        }
        else
        {
            Debug.LogWarning("SkorManager veya SkorText bulunamadý!");
        }
    }
}
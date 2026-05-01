using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
//using static UnityEditor.PlayerSettings;

public class SkorManager : MonoBehaviour
{
    public static SkorManager Instance { get; private set; }

    private int toplamSkor = 0;
    private TextMeshProUGUI skorText;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            // Kaydedilmiþ skoru yükle
            toplamSkor = PlayerPrefs.GetInt("ToplamSkor", 0);
            Debug.Log("SkorManager baþlatýldý. Yüklenen skor: " + toplamSkor);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Update()
    {
        // Her frame'de UI'ý güncelle
        if (skorText != null)
        {
            skorText.text = "Skor: " + toplamSkor;
        }
    }

    // Skor ekle
    public void SkorEkle(int puan)
    {
        toplamSkor += puan;
        PlayerPrefs.SetInt("ToplamSkor", toplamSkor);
        PlayerPrefs.Save();

        Debug.Log("Skor eklendi! Yeni toplam: " + toplamSkor);

        // UI'ý hemen güncelle
        if (skorText != null)
        {
            skorText.text = "Skor: " + toplamSkor;
        }
    }

    // Toplam skoru getir
    public int ToplamSkorGetir()
    {
        return toplamSkor;
    }

    // Skoru sýfýrla
    public void SkorSifirla()
    {
        toplamSkor = 0;
        PlayerPrefs.SetInt("ToplamSkor", 0);
        PlayerPrefs.Save();

        Debug.Log("Skor sýfýrlandý!");

        if (skorText != null)
        {
            skorText.text = "Skor: 0";
        }
    }

    // Yeni sahnede UI'ý baðla
    public void UIBagla(TextMeshProUGUI yeniSkorText)
    {
        skorText = yeniSkorText;

        // Hemen mevcut skoru göster
        if (skorText != null)
        {
            skorText.text = "Skor: " + toplamSkor;
            Debug.Log("UI baðlandý ve güncellendi. Skor: " + toplamSkor);
        }
    }
}

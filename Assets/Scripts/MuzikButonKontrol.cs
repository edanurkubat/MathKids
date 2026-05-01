using UnityEngine;
using UnityEngine.UI;

public class MuzikButonKontrol : MonoBehaviour
{
    private Button muzikButonu;

    void Start()
    {
        muzikButonu = GetComponent<Button>();

        if (muzikButonu != null)
        {
            muzikButonu.onClick.AddListener(MuzikButonaTiklandi);
        }
    }

    void MuzikButonaTiklandi()
    {
        if (MusicManager.Instance != null)
        {
            MusicManager.Instance.MuzikDurumDegistir();
        }
        else
        {
            Debug.LogWarning("MusicManager bulunamadý!");
        }
    }
}
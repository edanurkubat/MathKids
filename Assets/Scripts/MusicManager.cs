using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance { get; private set; }

    private AudioSource audioSource;
    private bool muzikAcik = true;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
            }

            audioSource.loop = true;
            audioSource.playOnAwake = false;

            muzikAcik = PlayerPrefs.GetInt("MuzikDurumu", 1) == 1;

            if (muzikAcik)
            {
                audioSource.Play();
            }
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void MuzikDurumDegistir()
    {
        muzikAcik = !muzikAcik;

        if (muzikAcik)
        {
            audioSource.Play();
        }
        else
        {
            audioSource.Pause();
        }

        PlayerPrefs.SetInt("MuzikDurumu", muzikAcik ? 1 : 0);
        PlayerPrefs.Save();
    }

    public bool MuzikAcikMi()
    {
        return muzikAcik;
    }
}
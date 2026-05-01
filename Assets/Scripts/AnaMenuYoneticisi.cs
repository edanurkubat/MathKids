using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class AnaMenuYoneticisi : MonoBehaviour
{
    public Button toplamaButton;
    public Button cikarmaButton;
    public Button eglenceButton;

    void Start()
    {
        toplamaButton.onClick.AddListener(ToplamaSahnesiAc);
        cikarmaButton.onClick.AddListener(CikarmaSahnesiAc);
        eglenceButton.onClick.AddListener(EglenceSahnesiAc);
    }

    void ToplamaSahnesiAc()
    {
        SceneManager.LoadScene("Toplama1");
    }

    void CikarmaSahnesiAc()
    {
        SceneManager.LoadScene("Cikarma1");
    }

    void EglenceSahnesiAc()
    {
        SceneManager.LoadScene("Eglence1");
    }
}
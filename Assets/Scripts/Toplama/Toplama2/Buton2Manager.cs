using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Buton2Manager : MonoBehaviour
{
    public Button GeriButton;

    void Start()
    {
        GeriButton.onClick.AddListener(AnaSahneAc);
    }


    void AnaSahneAc()
    {
        SceneManager.LoadScene("MainScene");
    }


}

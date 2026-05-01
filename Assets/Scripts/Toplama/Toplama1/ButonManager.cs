using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ButonManager : MonoBehaviour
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

using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public Button playButton;
    public void Play()
    {
        SceneManager.LoadScene(1);
    }
}

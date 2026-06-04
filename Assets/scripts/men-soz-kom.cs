using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader1 : MonoBehaviour
{
    public void GoToMenuScene()
    {
        SceneManager.LoadScene("sozdanie_komnati");
    }
}

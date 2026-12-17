using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneMover : MonoBehaviour
{ 
    public void ToTitleScene()
    {
        SceneManager.LoadScene("TitleScene");
    }
    public void ToGameScene()
    {
        SceneManager.LoadScene("GameScene");
    }

    public void ReStart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}

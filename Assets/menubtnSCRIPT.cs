using UnityEngine;
using UnityEngine.SceneManagement;

public class menubtnSCRIPT : MonoBehaviour
{
    public void LoadMenu()
    {
        SceneManager.LoadScene("menuSCENE");
    }

    public void CloseApp()
    {
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

}

using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuCategoryButtons : MonoBehaviour
{

    public void LoadALKURUOAT()
    {
        SceneManager.LoadScene("ALKUscene");
    }

    public void LoadPAARUOAT()
    {
        SceneManager.LoadScene("PAAscene");
    }

    public void LoadJALKIRUOAT()
    {
        SceneManager.LoadScene("JALscene");
    }

    public void LoadJUOMAT()
    {
        SceneManager.LoadScene("JUOMAscene");
    }

    public void LoadPIZZA()
    {
        SceneManager.LoadScene("PIZZAscene");
    }
}

using UnityEngine;
using UnityEngine.SceneManagement;

public class backbtnSCRIPT : MonoBehaviour
{
    public void GoBack()
    {
        SceneManager.LoadScene("sceneone");
    }


    public void LoadmenuSCENE()
    {
        SceneManager.LoadScene("menuSCENE");
    }

}

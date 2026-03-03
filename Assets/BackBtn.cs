using UnityEngine;
using UnityEngine.SceneManagement;

public class BackBtn : MonoBehaviour
{

    public void LoadMenuScene()
    {
        Debug.Log("Back button clicked! Loading menuSCENE...");
        SceneManager.LoadScene("menuSCENE");
    }


}

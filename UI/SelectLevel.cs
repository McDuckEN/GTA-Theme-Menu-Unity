using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class SelectLevel : MonoBehaviour 
{

    public GameObject SelectLevelUI;

	void Start ()
    {
        SelectLevelUI.SetActive(true);
    }
	
    public void btnViceCity_Click()
    {
        LoadingUI.NextLevelName = "Level_ViceCity";
        SceneManager.LoadScene("Level_Lodinger");
    }

    public void btnLibertyCity_Click()
    {
        LoadingUI.NextLevelName = "Level_LibertyCity";
        SceneManager.LoadScene("Level_Lodinger");
    }

    public void btnSA_Click()
    {
        LoadingUI.NextLevelName = "Level_SA";
        SceneManager.LoadScene("Level_Lodinger");
    }

    public void btnHome_Click()
    {
        LoadingUI.NextLevelName = "Level_Home";
        SceneManager.LoadScene("Level_Lodinger");
    }

    public void btnMainMenu_Click()
    {
        Application.LoadLevel("Level_00");
    }
}

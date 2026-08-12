using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public GameObject MainMenuUI;


    public void btnNewGame_Clicked()
    {
        LoadingUI.NextLevelName = "Level_ViceCity";
        SceneManager.LoadScene("Level_Lodinger");
    }

    public void btnLevelMenu_Clicked()
    {
        //SceneManager.LoadScene("Level_Home");
        Application.LoadLevel("Level_Selector");
    }

    public void btnSettings_Clicked()
    {
        Application.LoadLevel("Level_Settings");
    }

    public void btnCerators_Clicked()
    {
        Application.LoadLevel("Level_Cerators");
    }

    public void btnQuit_Clicked()
    {
        Debug.Log("Quiting...");
        Application.Quit();
    }

    public void btn_ClickingTest()
    {
        Debug.Log("Clicked !");
    }
}

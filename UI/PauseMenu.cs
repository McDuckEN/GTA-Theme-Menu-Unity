using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{

    public bool GameisPause = false;
    public GameObject PasueMenuUI;

	void Start ()
    {
        PasueMenuUI.SetActive(false);
    }
	
	void Update ()
    {
	    if(Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P))
        {
            if(GameisPause)
            {
                btnResuem_Clicked();
            }
            else
            {
                PauseGame();
            }
        }
	}

    public void PauseGame()
    {
        PasueMenuUI.SetActive(true);
        Time.timeScale = 0;
        GameisPause = true;
    }

    public void ResetGame()
    {
        Application.LoadLevel(Application.loadedLevelName);
    }

    public void btnResuem_Clicked()
    {
        PasueMenuUI.SetActive(false);
        Time.timeScale = 1;
        GameisPause = false;
    }

    public void btnLevelMenu_Clicked()
    {
        //SceneManager.LoadScene("tittle");
        Time.timeScale = 1;
        GameisPause = false;
        Application.LoadLevel("Level_Selector");
    }

    public void btnSettings_Clicked()
    {
        Time.timeScale = 1;
        GameisPause = false;
        Application.LoadLevel("Level_Settings");
    }

    public void btnMainMenu_Clicked()
    {
        Time.timeScale = 1;
        GameisPause = false;
        Application.LoadLevel("Level_00");
        Time.timeScale = 1;
    }

    public void btnQuit_Clicked()
    {
        Time.timeScale = 1;
        GameisPause = false;
        Debug.Log("Quiting...");
        Application.Quit();
    }
}

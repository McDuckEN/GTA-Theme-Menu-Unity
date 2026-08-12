using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerUI : MonoBehaviour
{
    public bool GameisPause = false;
    public GameObject PauseUI;

    public Text lblTime,lblHealf,lblArmor,lblMoney,lblAmmmo;

    public RawImage picMap,picGunItem;

    public RawImage[] picStars;
	
    void Start ()
    {
        PauseUI.SetActive(false);
	}

	void Update ()
    {
        ShowTime();
    }

    public void ShowTime()
    {
        lblTime.text = System.DateTime.Now.ToString("hh:mm:ss tt");
    }

    public void btnPause_Clicked()
    {
        PauseGame();
    }

    public void PauseGame()
    {
        if (GameisPause)
        {
            Time.timeScale = 0;
            GameisPause = true;
            PauseUI.SetActive(true);
        }
        else
        {
            Time.timeScale = 1;
            GameisPause = false;
            PauseUI.SetActive(false);
        }
    }
}

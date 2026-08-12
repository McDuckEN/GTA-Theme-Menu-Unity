using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class Cerators : MonoBehaviour
{
    public TextMeshProUGUI lblCerators;

    public float scorllSpeed = 20f;

    private RectTransform rect;

    void Update()
    {
        lblCerators.rectTransform.anchoredPosition += Vector2.up * scorllSpeed * Time.deltaTime;

        float screenHeight = lblCerators.canvas.GetComponent<RectTransform>().rect.height + 400;

        Debug.Log(lblCerators.rectTransform.anchoredPosition.y);

        if (lblCerators.rectTransform.anchoredPosition.y >= screenHeight)
        {
            SceneManager.LoadScene("Level_00");
        }
    }

    public void btnClose_Clicked()
    {
        SceneManager.LoadScene("Level_00");
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class LoadingUI : MonoBehaviour
{
    public Slider ProgressBar;

    public Image LoadingImage;

    public TMP_Text  lblLoading;

    public Texture2D[] Images;

    public float LoadingTime = 5f;

    public float ChangeImageSpeed = 1.5f;

    public float FadeDuration = 0.5f;

    public static string NextLevelName = "";

    void Start()
    {
        ProgressBar.maxValue = Images.Length;
        StartCoroutine(ShowLoadScreen());
    }

    void Update()
    {

        lblLoading.color = new Color
        (
            Random.Range(0f, 1f),
            Random.Range(0f, 1f),
            Random.Range(0f, 1f)
        );

      ColorBlock cb = ProgressBar.colors;

      cb.normalColor = new Color
      (
        Random.Range(0f, 1f),
        Random.Range(0f, 1f),
        Random.Range(0f, 1f)
      );

      ProgressBar.colors = cb;
      //ProgressBar.value = Random.Range(0f,1f);
    }

    IEnumerator ShowLoadScreen()
    {
        int index = 0;
        float timeCounter = 0;

        LoadingImage.sprite = Sprite.Create
        (
            Images[index],
            new Rect(0, 0, Images[index].width, Images[index].height),
            new Vector2(0.5f, 0.5f)
        );

        while (timeCounter <= LoadingTime)
        {
            int nextIndex = Random.Range(0, Images.Length);

            while (nextIndex == index && Images.Length > 1)
            {
              nextIndex = Random.Range(0, Images.Length);
            }

            Sprite nextSprite = Sprite.Create
            (
                Images[nextIndex],
                new Rect(0, 0, Images[nextIndex].width, Images[nextIndex].height),
                new Vector2(0.5f, 0.5f)
            );

            yield return StartCoroutine(SlidEffect(nextSprite));

            index = nextIndex;
            timeCounter += ChangeImageSpeed;
            ProgressBar.value += 1;
            yield return new WaitForSeconds(ChangeImageSpeed);
        }

        //Debug.Log("Open Level...");
        SceneManager.LoadScene(NextLevelName);
    }

   IEnumerator SlidEffect(Sprite nextSprite)
    {
        // fade out
        for (float t = 0; t < FadeDuration; t += Time.deltaTime)
        {
            float alpha = Mathf.Lerp(1f, 0f, t / FadeDuration);
            LoadingImage.color = new Color(1f, 1f, 1f, alpha);
            yield return null;
        }

        // تغییر عکس
        LoadingImage.sprite = nextSprite;

        // fade in
        for (float t = 0; t < FadeDuration; t += Time.deltaTime)
        {
            float alpha = Mathf.Lerp(0f, 1f, t / FadeDuration);
            LoadingImage.color = new Color(1f, 1f, 1f, alpha);
            yield return null;
        }
    }    
}
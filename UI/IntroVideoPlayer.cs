using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;

public class IntroVideoPlayer : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public VideoClip[] videoClips;

    private int index = 0;

    void Start()
    {
        if(videoClips.Length == 0)
        {
            Debug.LogWarning("Not Found Video !");
            return;
        }

        videoPlayer.clip = videoClips[index];
        videoPlayer.loopPointReached += OnVideoEnd;
        videoPlayer.Play();
    }

    void Update() 
    {
        if(Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Escape))
        {
            Application.LoadLevel("Level_00");
        }
    }

    private void OnVideoEnd(VideoPlayer vp)
    {
        index++;

        if (index < videoClips.Length)
        {
            vp.clip = videoClips[index];
            vp.Play();
        }
        else
        {
            //End
            Application.LoadLevel("Level_00");
        }
    }
}


using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;
using System.Collections;

public class Opening : MonoBehaviour
{
    public VideoPlayer videoPlayer;

    void Start()
    {
        PlayerPrefs.DeleteKey("CutscenePlayed");
        
        if (PlayerPrefs.GetInt("CutscenePlayed", 0) == 1)
        {
            LoadGame();
            return;
        }

        
        videoPlayer.prepareCompleted += OnVideoPrepared;
        videoPlayer.Prepare();
    }

    void OnVideoPrepared(VideoPlayer vp)
    {
        
        vp.Play();

        
        StartCoroutine(WaitAndLoadScene());
    }

    IEnumerator WaitAndLoadScene()
    {
        
        yield return new WaitForSecondsRealtime(63f);

        
        PlayerPrefs.SetInt("CutscenePlayed", 1);
        PlayerPrefs.Save();

        
        LoadGame();
    }

    void LoadGame()
    {
        SceneManager.LoadScene("Spawn");
    }

    void OnDestroy()
    {
        
        if (videoPlayer != null)
        {
            videoPlayer.prepareCompleted -= OnVideoPrepared;
        }
    }
}

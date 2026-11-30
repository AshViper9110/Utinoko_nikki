
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class GameManeager : MonoBehaviour
{
    [SerializeField] public VideoPlayer videoPlayer;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    public void RewindVideo()
    {
        videoPlayer.time -= 5;
    }

    public void AdvanceVideo()
    {
        videoPlayer.time += 5;
    }
}

using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class MediaObject : MonoBehaviour
{
    [SerializeField] GameObject mediaObject;
    [SerializeField] Image imageComponent;
    [SerializeField] VideoPlayer videoPlayerComponent;
    public void SetMedia(Sprite sprite = null, VideoClip video = null)
    {
        if (sprite != null)
        {
            mediaObject.SetActive(true);
            imageComponent.sprite = sprite;
        }
        else if (video != null)
        {
            mediaObject.SetActive(true);
            videoPlayerComponent.clip = video;
            videoPlayerComponent.Play();
        }
        else
        {
            mediaObject.SetActive(false);
        }
    }
}

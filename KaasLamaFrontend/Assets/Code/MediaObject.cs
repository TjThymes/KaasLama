using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class MediaObject : MonoBehaviour
{
    [SerializeField] Image imageComponent;
    [SerializeField] VideoPlayer videoPlayerComponent;
    [SerializeField] GameObject parentContainer;
    public void SetMedia(Sprite sprite = null, VideoClip video = null)
    {

        if (sprite != null)
        {
            parentContainer.SetActive(true);
            imageComponent.sprite = sprite;
        }
        else if (video != null)
        {
            parentContainer.SetActive(true);
            videoPlayerComponent.clip = video;
            videoPlayerComponent.Play();
        }
        else
        {
            parentContainer.SetActive(false);
        }
    }
}

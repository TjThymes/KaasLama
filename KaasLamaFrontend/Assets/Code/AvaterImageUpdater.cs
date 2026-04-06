using UnityEngine;
using UnityEngine.UI;

public class AvaterImageUpdater : MonoBehaviour
{
    public AvatarSpriteManager AvatarSpriteManager;

    void Start()
    {
        GetComponent<Image>().sprite = AvatarSpriteManager.GetAvatarSprite();
    }
}

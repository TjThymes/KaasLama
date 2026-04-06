using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
public class AvatarSpriteManager : MonoBehaviour
{
    [SerializeField] Sprite H0B0, H0B1, H0B2, H0B3, H0B4, H0B5; //no hat
    [SerializeField] Sprite H1B0, H1B1, H1B2, H1B3, H1B4, H1B5; //top hat
    [SerializeField] Sprite H2B0, H2B1, H2B2, H2B3, H2B4, H2B5; //cap
    [SerializeField] Sprite H3B0, H3B1, H3B2, H3B3, H3B4, H3B5; //hardhat
    [SerializeField] Sprite H4B0, H4B1, H4B2, H4B3, H4B4, H4B5; //Beanie
    [SerializeField] Sprite H5B0, H5B1, H5B2, H5B3, H5B4, H5B5; //fedora
    private int hatId = 0;
    private int bodyId = 0;
    public void SetAvatar(int hat, int body)
    {
        GameObject[] gameObjects = GameObject.FindGameObjectsWithTag("Avatar");
        Sprite sprite = FindSprite(hat, body);
        hatId = hat;
        bodyId = body;
        foreach (var gameObject in gameObjects)
        {
            SpriteRenderer? spriteRenderer;
            if(gameObject.TryGetComponent<SpriteRenderer>(out spriteRenderer))
            {
                spriteRenderer.sprite = sprite;
                continue;
            }

            Image? image;
            if(gameObject.TryGetComponent<Image>(out image))
            {
                image.sprite = sprite;
            }
        }
    }

    public Sprite GetAvatarSprite()
    {
        return FindSprite(hatId, bodyId);
    }
    public Sprite FindSprite(int hat, int body)
    {
        switch ((hat, body))
        {
            case (0, 0): return H0B0;
            case (0, 1): return H0B1;
            case (0, 2): return H0B2;
            case (0, 3): return H0B3;
            case (0, 4): return H0B4;
            case (0, 5): return H0B5;

            case (1, 0): return H1B0;
            case (1, 1): return H1B1;
            case (1, 2): return H1B2;
            case (1, 3): return H1B3;
            case (1, 4): return H1B4;
            case (1, 5): return H1B5;

            case (2, 0): return H2B0;
            case (2, 1): return H2B1;
            case (2, 2): return H2B2;
            case (2, 3): return H2B3;
            case (2, 4): return H2B4;
            case (2, 5): return H2B5;

            case (3, 0): return H3B0;
            case (3, 1): return H3B1;
            case (3, 2): return H3B2;
            case (3, 3): return H3B3;
            case (3, 4): return H3B4;
            case (3, 5): return H3B5;

            case (4, 0): return H4B0;
            case (4, 1): return H4B1;
            case (4, 2): return H4B2;
            case (4, 3): return H4B3;
            case (4, 4): return H4B4;
            case (4, 5): return H4B5;

            case (5, 0): return H5B0;
            case (5, 1): return H5B1;
            case (5, 2): return H5B2;
            case (5, 3): return H5B3;
            case (5, 4): return H5B4;
            case (5, 5): return H5B5;

            default: return null;
        }
    }
}

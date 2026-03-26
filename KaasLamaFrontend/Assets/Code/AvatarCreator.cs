using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class AvatarCreator : MonoBehaviour
{
    [SerializeField] TMP_Text HatText, BodyText;
    [SerializeField] AvatarSpriteManager SprManager;
    [SerializeField] int currentHat = 0, currentBody = 0; //[Serialize field] is voor debug
    private int totalHat = 5, totalBody = 5;
    

    public void Update()
    {
        switch (currentHat)
        {
            case 0: HatText.text = "Geen"; break;
            case 1: HatText.text = "Hoge hoed"; break;
            case 2: HatText.text = "Pet"; break;
            case 3: HatText.text = "Bouwhelm"; break;
            case 4: HatText.text = "Muts"; break;
            case 5: HatText.text = "Fedora"; break;
            default: break;
        }
        //show body name
        switch (currentBody)
        {
            case 0: BodyText.text = "TODO"; break;
            case 1: BodyText.text = "TODO"; break;
            case 2: BodyText.text = "TODO"; break;
            case 3: BodyText.text = "TODO"; break;
            case 4: BodyText.text = "TODO"; break;
            case 5: BodyText.text = "TODO"; break;
            default: break;
        }
        SprManager.SetAvatar(currentHat, currentBody);
    }
    public void NextHat()
    {
        if (currentHat == totalHat)
        {
            currentHat = 0;
        }
        else
        {
            currentHat++;
        }
        
    }
    public void PreviousHat()
    {
        if (currentHat == 0)
        {
            currentHat = totalHat;
        }
        else
        {
            currentHat--;
        }
    }
    public void NextBody()
    {
        if (currentBody == totalBody)
        {
            currentBody = 0; 
        }
        else
        {
            currentBody++;
        }
    }
    public void PreviousBody()
    {
        if (currentBody == 0)
        {
            currentBody = totalBody;
        }
        else
        {
            currentBody--;
        }
    }
}

using UnityEngine;
using TMPro;
using System.Text.RegularExpressions;
public class Display : MonoBehaviour
{
    TMP_Text Title;

    public void ToMainMenu()
    {
        Title.text = "[TODO]";
    }
    public void ShowAppInfo()
    {

    }
    public void HideAppInfo()
    {

    }
    public void ToLogin()
    {
        Title.text = "Inloggen";
    }
    public void ToRegister()
    {
        Title.text = "Nieuw account";
    }
    public void ToRegisterChild()
    {
        Title.text = "Kind gegevens";
    }
    public void ToAccount()
    {
        Title.text = "Account";
    }
    public void ToParentControl()
    {
        Title.text = "Ouderlijk toezicht";
    }
    public void ToAvatar()
    {
        Title.text = "Avatar aanmaken";
    }
}

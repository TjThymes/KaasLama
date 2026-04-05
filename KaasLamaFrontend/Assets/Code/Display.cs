using UnityEngine;
using TMPro;
using System.Text.RegularExpressions;
public class Display : MonoBehaviour
{
    [SerializeField] TMP_Text Title;

    [SerializeField] GameObject MainMenu, Login, Register, RegisterChild, Account, ParentControl, AvatarCreation, Steps, MiniGame;

    public void Unload()
    {
        MainMenu.SetActive(false);
        Login.SetActive(false);
        Register.SetActive(false);
        RegisterChild.SetActive(false);
        Account.SetActive(false);
        ParentControl.SetActive(false);
        AvatarCreation.SetActive(false);
        Steps.SetActive(false);
        MiniGame.SetActive(false);
        MiniGame.GetComponent<MiniganeManager>().SetGameState(GameState.NotInGame);


    }
    public void ToMainMenu()
    {
        Title.text = "Ademina";
        Unload();
        MainMenu.SetActive(true);
    }
    public void ToLogin()
    {
        Title.text = "Inloggen";
        Unload();
        Login.SetActive(true);
    }
    public void ToRegister()
    {
        Title.text = "Nieuw account";
        Unload();
        Register.SetActive(true);
    }
    public void ToRegisterChild()
    {
        Title.text = "Kind gegevens";
        Unload();
        RegisterChild.SetActive(true);
    }
    public void ToAccount()
    {
        Title.text = "Account";
        Unload();
        Account.SetActive(true);
    }
    public void ToParentControl()
    {
        Title.text = "Ouderlijk toezicht";
        Unload();
        ParentControl.SetActive(true);
    }
    public void ToAvatarCreation()
    {
        Title.text = "Avatar aanmaken";
        Unload();
        AvatarCreation.SetActive(true);
    }
    public void ToSteps()
    {
        Unload();
        Steps.SetActive(true);
    }
    public void ToMiniGame()
    {
        Title.text = "Minigame";
        Unload();
        MiniGame.SetActive(true);
        MiniGame.GetComponent<MiniganeManager>().SetGameState(GameState.InBlowingGame);
    }
}

using UnityEngine;
using TMPro;
using System.Text.RegularExpressions;
public class Display : MonoBehaviour
{
    [SerializeField] TMP_Text Title;
    [SerializeField] TitleBar TitleBar;

    [SerializeField] GameObject MainMenu, Login, Register, RegisterChild, Account, ParentControl, AvatarCreation, Steps, MiniGame;

    public void Start()
    {
        //ToMainMenu();
        //ToAccount();
        ToLogin();
    }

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
        TitleBar.SwitchTitleText("Hoofdmenu");
        Unload();
        MainMenu.SetActive(true);
    }
    public void ToLogin()
    {
        TitleBar.SwitchTitleText("Inloggen");
        Unload();
        Login.SetActive(true);
    }
    public void ToRegister()
    {
        TitleBar.SwitchTitleText("Account maken");
        Unload();
        Register.SetActive(true);
    }
    public void ToRegisterChild()
    {
        TitleBar.SwitchTitleText("Kind gegevens");
        Unload();
        RegisterChild.SetActive(true);
    }
    public void ToAccount()
    {
        TitleBar.SwitchTitleText("Gebruikers profiel");
        Unload();
        Account.SetActive(true);
    }
    public void ToParentControl()
    {
        TitleBar.SwitchTitleText("Ouderlijk toezicht");
        Unload();
        ParentControl.SetActive(true);
    }
    public void ToAvatarCreation()
    {
        TitleBar.SwitchTitleText("Avatar maken");
        Unload();
        AvatarCreation.SetActive(true);
    }
    public void ToSteps()
    {
        Unload();
        Steps.SetActive(true);
    }
    public void ToMiniGame(bool inBehandelstap = false)
    {
        TitleBar.SwitchTitleText("Minigame");
        Unload();
        MiniGame.SetActive(true);
        MiniGame.GetComponent<MiniganeManager>().SetGameState(GameState.InBlowingGame);
        MiniGame.GetComponent<MiniganeManager>().SetInBehandelStapMode(inBehandelstap);
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}

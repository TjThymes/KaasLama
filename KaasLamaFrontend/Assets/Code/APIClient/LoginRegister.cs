using JetBrains.Annotations;
using Newtonsoft.Json;
using APIClient.Models;
using System.Net;
using TMPro;
using UnityEngine;
using static UnityEngine.UIElements.UxmlAttributeDescription;
using System.Threading.Tasks;
using System;

public class LoginRegister : MonoBehaviour
{

    [SerializeField] TMP_InputField LoginUsername, LoginPassword;

    [SerializeField] TMP_InputField RegisterUsernameField, RegisterPasswordField, ChildNameField, ChildAgeField, StartDateField;
    [SerializeField] AvatarCreator avatarCreator;

    [SerializeField] WebClient client;
    [SerializeField] Display display;
    [SerializeField] UserData UserData;
    [SerializeField] DateFieldFormatter DateField;


    public async void Login()
    {
        LoginRequestDto LR = new()
        {
            Email = LoginUsername.text,
            Password = LoginPassword.text
        };
        IWebRequestReponse response = await client.SendWebRequest("Post", "Auth/LoginAccount", JsonConvert.SerializeObject(LR, JsonHelper.CamelCaseSettings));
        switch (response)
        {
            case WebRequestData<string> data:
                AuthResponseDto authResponse = JsonConvert.DeserializeObject<AuthResponseDto>(data.Data, JsonHelper.CamelCaseSettings);
                client.SetToken(authResponse.Token);
                UserData.UserId = authResponse.UserId;
                UserData.UserName = authResponse.Username;
                Debug.Log($"Logged in as {authResponse.Username}");
                display.ToAccount();
                break;
            default:
                Debug.Log(response);
                break;
        }
    }
    public async void Register()
    {
        RegisterRequestDto RR = new()
        {
            Email = RegisterUsernameField.text,
            Password = RegisterPasswordField.text,
            ChildName = ChildNameField.text,
            ChildAge = Convert.ToInt32(ChildAgeField.text),
            CareProviderId = Guid.Empty,
            AvatarHead = avatarCreator.currentHat,
            AvatarBody = avatarCreator.currentBody,
            ChildTreatmentId = Guid.Empty,
            StartDate = DateField.ToString()
        };
        IWebRequestReponse response = await client.SendWebRequest("Post", "Auth/RegisterAccount", JsonConvert.SerializeObject(RR, JsonHelper.CamelCaseSettings));
        switch (response)
        {
            case WebRequestData<string>:
                Debug.Log("Register succes!");
                display.ToLogin();
                break;
            case WebRequestError errorResponse:
                string errorMessage = errorResponse.ErrorMessage;
                Debug.Log("Register error: " + errorMessage);
                display.ToRegister();
                break;
        }
    }
}
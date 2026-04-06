using JetBrains.Annotations;
using Newtonsoft.Json;
using System.Net;
using TMPro;
using UnityEngine;
using static UnityEngine.UIElements.UxmlAttributeDescription;
using System.Threading.Tasks;
using System;

public class LoginRegister : MonoBehaviour
{

    [SerializeField] TMP_InputField LoginEmailField, LoginPasswordField;

    [SerializeField] TMP_InputField RegisterEmailField, RegisterPasswordField, ChildNameField, ChildAgeField, StartDateField;
    [SerializeField] AvatarCreator avatarCreator;

    [SerializeField] WebClient client;
    [SerializeField] Display display;
    [SerializeField] UserData UserData;
    [SerializeField] DateFieldFormatter DateField;

    // reference to the provider/treatment selector so we can read the current selections
    [SerializeField] ProviderAndTreatmentData PnTData;


    public async void Login()
    {
        LoginRequestDto LR = new()
        {
            Email = LoginEmailField.text,
            Password = LoginPasswordField.text
        };
        IWebRequestReponse response = await client.SendWebRequest("POST", "Auth/LoginAccount", JsonConvert.SerializeObject(LR));
        switch (response)
        {
            case WebRequestData<string> data:
                AuthResponseDto authResponse = JsonConvert.DeserializeObject<ApiResponseRegisterDto>(data.Data, JsonHelper.CamelCaseSettings).Data;
                client.SetToken(authResponse.Token);
                UserData.UserId = authResponse.UserId;
                display.ToAccount();
                UserData.SetUserData();
                break;
            default:
                Debug.Log("Authresponse Error: " + response);
                break;
        }
    }
    public async void Register()
    {
        RegisterRequestDto RR = new()
        {
            Email = RegisterEmailField.text,
            Password = RegisterPasswordField.text,
            ChildName = ChildNameField.text,
            ChildAge = Convert.ToInt32(ChildAgeField.text),
            CareProviderId = PnTData.currentProvider.CareProvider_ID,
            AvatarHead = avatarCreator.currentHat,
            AvatarBody = avatarCreator.currentBody,
            ChildTreatmentId = PnTData.currentTreatment.ChildTreatment_ID,
            StartDate = DateField.GetDate().ToString("yyyy-MM-dd")
        };
        IWebRequestReponse response = await client.SendWebRequest("POST", "Auth/RegisterAccount", JsonConvert.SerializeObject(RR));
        switch (response)
        {
            case WebRequestData<string>:
                Debug.Log("Register succes!");
                LoginEmailField.text = RR.Email;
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
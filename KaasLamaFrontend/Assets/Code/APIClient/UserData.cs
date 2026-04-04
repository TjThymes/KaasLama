using APIClient.Models;
using Newtonsoft.Json;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.LightTransport;

public class UserData : MonoBehaviour
{
    public string UserId, UserName;

    private TMP_Text[] allTMPTexts;

    [SerializeField] WebClient client;
    [SerializeField] AvatarSpriteManager avatarSprite;
    [SerializeField] ProviderAndTreatmentData providerAndTreatmentData;

    private void Awake()
    {
        allTMPTexts = FindObjectsByType<TMP_Text>(FindObjectsSortMode.None);
    }
    public async void SetUserData()
    {
        UserInfoDto info = await GetUserData(UserId);
        ReplaceNames(info.ChildName);
        avatarSprite.SetAvatar(info.AvatarHead, info.AvatarBody);
        providerAndTreatmentData.SetProviderAndTreatmentById(info.CareProviderId, info.ChildTreatmentId);

    }
    private async Awaitable<UserInfoDto> GetUserData(string UserId)
    {
        IWebRequestReponse response = await client.SendWebRequest("GET", "UserInfo", JsonConvert.SerializeObject(UserId, JsonHelper.CamelCaseSettings));
        switch (response)
        {
            case WebRequestData<string> data:
                Debug.Log("Response data raw: " + data.Data);
                UserInfoDto userInfo = JsonConvert.DeserializeObject<UserInfoDto>(data.Data);
                return userInfo;
            case WebRequestError error:
                Debug.Log("Error: " + error.ErrorMessage);
                return null;
                default:
                Debug.Log("Unexpected response type: " + response.GetType());
                return null;
        }
    }
    public void ResetUserData()
    {
        ReplaceNames("[name]");
    }
    public void ReplaceNames(string newName)
    {
        foreach (TMP_Text tmp in allTMPTexts)
        {
            if (tmp.text.Contains("[name]"))
            {
                tmp.text = tmp.text.Replace("[name]", newName);
            }
        }
    }
}
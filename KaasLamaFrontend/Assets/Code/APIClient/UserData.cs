using Newtonsoft.Json;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.LightTransport;
using UnityEngine.SceneManagement;

public class UserData : MonoBehaviour
{
    public string UserId, UserName;

    private TMP_Text[] allTMPTexts;

    [SerializeField] WebClient client;
    [SerializeField] AvatarSpriteManager avatarSprite;
    [SerializeField] ProviderAndTreatmentData providerAndTreatmentData;
    public string childName { get; private set; }

    private void Start()
    {
        RefreshAllTMPTexts();
    }

    private void RefreshAllTMPTexts()
    {
        var found = new List<TMP_Text>();

        for (int i = 0; i < SceneManager.sceneCount; i++)
        {
            Scene scene = SceneManager.GetSceneAt(i);
            if (!scene.isLoaded) continue;

            foreach (GameObject root in scene.GetRootGameObjects())
            {
                found.AddRange(root.GetComponentsInChildren<TMP_Text>(true));
            }
        }

        found.AddRange(Resources.FindObjectsOfTypeAll<TMP_Text>());

        var unique = new Dictionary<int, TMP_Text>();
        foreach (var t in found)
        {
            if (t == null) continue;
            unique[t.GetInstanceID()] = t;
        }

        allTMPTexts = new TMP_Text[unique.Count];
        unique.Values.CopyTo(allTMPTexts, 0);
    }

    public async void SetUserData()
    {
        UserInfoDto info = await GetUserData(UserId);
        childName = info.ChildName;
        ReplaceNames("[name]", childName);
        avatarSprite.SetAvatar(info.AvatarHead, info.AvatarBody);
        providerAndTreatmentData.SetProviderAndTreatmentById(info.CareProviderId, info.ChildTreatmentId);
    }

    private async Awaitable<UserInfoDto> GetUserData(string UserId)
    {
        IWebRequestReponse response = await client.SendWebRequest("GET", "UserInfo", JsonConvert.SerializeObject(UserId, JsonHelper.CamelCaseSettings));
        switch (response)
        {
            case WebRequestData<string> data:
                UserInfoDto userInfo = JsonConvert.DeserializeObject<ApiResponseRegisterDto>(data.Data).UserInfoData;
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
        ReplaceNames(childName, "[name]");
    }

    public void ReplaceNames(string oldname, string newName)
    {
        RefreshAllTMPTexts();
        int scanned = 0;
        int replaced = 0;
        foreach (TMP_Text tmp in allTMPTexts)
        {
            if (tmp == null) continue;
            scanned++;
            string text = tmp.text;
            if (string.IsNullOrEmpty(text)) continue;
            if (text.Contains(oldname))
            {
                tmp.text = text.Replace(oldname, newName);
                replaced++;
            }
        }

        Debug.Log($"Replaced {oldname} with '{newName}' in {replaced} TMP_Text components (scanned {scanned}).");
    }
}
using System;
using System.Text;
using Unity.VisualScripting;
using UnityEditor.Compilation;
using UnityEngine;
using UnityEngine.Networking;

public class WebClient : MonoBehaviour
{    
    //string baseUrl = "https://localhost:7007/";
    string baseUrl = "https://kaaslama-a5bbereab4f5dzes.polandcentral-01.azurewebsites.net/";
    private string token;
    public void SetToken(string token)
    {
        this.token = token;
    }
    public async Awaitable<IWebRequestReponse> SendWebRequest(string type, string route, string data = "")
    {
        UnityWebRequest webRequest = CreateWebRequest(type, route, data);
        await webRequest.SendWebRequest();
        Debug.Log($"Received response for {type} request to {route}: {webRequest.downloadHandler.text}");
        switch (webRequest.result)
        {
            case UnityWebRequest.Result.Success:
                string responseData = webRequest.downloadHandler.text;
                return new WebRequestData<string>(responseData);
            default:
                return new WebRequestError(webRequest.error);
        }
    }
    private UnityWebRequest CreateWebRequest(string type, string route, string data)
    {
        string url = baseUrl + route;
        Debug.Log($"Creating {type} request to {url} with data: {data}");

        data = RemoveIdFromJson(data); // Backend throws error if it receiving empty strings as a GUID value.
        var webRequest = new UnityWebRequest(url, type);
        webRequest.downloadHandler = new DownloadHandlerBuffer();

        // Do not attach an upload handler or a request body for GET/DELETE requests
        // because many servers (including some ASP.NET configurations) reject
        // GET requests that contain a body and respond with 405 Method Not Allowed.
        if (!string.IsNullOrEmpty(data) && (type == "POST" || type == "PUT"))
        {
            byte[] dataInBytes = new UTF8Encoding().GetBytes(data);
            webRequest.uploadHandler = new UploadHandlerRaw(dataInBytes);
            webRequest.SetRequestHeader("Content-Type", "application/json");
        }

        AddToken(webRequest);
        return webRequest;
    }
    
    private void AddToken(UnityWebRequest webRequest)
    {
        webRequest.SetRequestHeader("Authorization", "Bearer " + token);
    }

    private string RemoveIdFromJson(string json)
    {
        return json.Replace("\"id\":\"\",", "").Replace("\"Id\":\"\",", "");
    }
}
[Serializable]
public class Token
{
    public string tokenType;
    public string accessToken;
}

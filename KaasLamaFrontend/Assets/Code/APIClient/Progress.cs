using Assets.Code.APIClient.Models;
using Newtonsoft.Json;
using System.Collections.Generic;
using UnityEngine;

public class Progress : MonoBehaviour
{
    [SerializeField] WebClient client;
    [SerializeField] ProviderAndTreatmentData PnDData;
    public async void GetProgress()
    {
        IWebRequestReponse response = await client.SendWebRequest("GET", "Treament/Progress");
        switch (response)
        {
            case WebRequestData<string> data:
                SetProgress(JsonConvert.DeserializeObject<List<TreatmentProgressDto>>(data.Data));
                break;
            case WebRequestError errorResponse:
                Debug.Log("Provider error: " + errorResponse.ErrorMessage);
                break;
        }
    }
    public void SetProgress(List<TreatmentProgressDto> progress)
    {
        foreach (TreatmentProgressDto step in progress)
        {
            
        }
    }
    public void UpdateProgress()
    {

    }
}

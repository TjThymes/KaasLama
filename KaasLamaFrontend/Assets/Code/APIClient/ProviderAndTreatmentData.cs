using Newtonsoft.Json;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ProviderData : MonoBehaviour
{
    [SerializeField] WebClient client;

    [SerializeField] TMP_Dropdown ProviderDD, TreatmentDD;
    public void OnEnable()
    {
        LoadProvider();
        LoadTreatments();

    }
    public async void LoadProvider()
    {
        IWebRequestReponse response = await client.SendWebRequest("Get", "Provider/GetProvidersList");
        switch (response)
        {
            case WebRequestData<string>data:
                List<CareProvider> providerData = JsonConvert.DeserializeObject<List<CareProvider>>(data.Data, JsonHelper.CamelCaseSettings);

                break;
            case WebRequestError errorResponse:
                string errorMessage = errorResponse.ErrorMessage;
                Debug.Log("Provider error: " + errorMessage);
                break;
        }

    }
    public async void LoadTreatments()
    {
        IWebRequestReponse response = await client.SendWebRequest("Get", "Provider/");
        switch (response)
        {
            case WebRequestData<string> data:
                List<CareProvider> providerData = JsonConvert.DeserializeObject<List<CareProvider>>(data.Data, JsonHelper.CamelCaseSettings);

                break;
            case WebRequestError errorResponse:
                string errorMessage = errorResponse.ErrorMessage;
                Debug.Log("Provider error: " + errorMessage);
                break;
        }
    }
    public void SetProvider(List<CareProvider> data)
    {
        ProviderDD.ClearOptions();
        ProviderDD.AddOptions(data.ConvertAll(p => p.Name));
    }
    public void SetTreatment(List<ChildTreatment> data)
    {
        TreatmentDD.ClearOptions();
        TreatmentDD.AddOptions(data.ConvertAll(t => t.ChildTreatmentName));
    }
}

using APIClient.Models;
using KaasLamaBackend.Models;
using Newtonsoft.Json;
using NUnit.Framework;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class ProviderData : MonoBehaviour
{
    [SerializeField] WebClient client;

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
    public void LoadTreatments()
    {

    }
}

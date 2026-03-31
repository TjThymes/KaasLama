using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class ProviderAndTreatmentData : MonoBehaviour
{
    [SerializeField] WebClient client;

    [SerializeField] TMP_Dropdown ProviderDD, TreatmentDD;
    List<CareProvider> providers = new List<CareProvider>();
    public void OnEnable()
    {
        LoadProvider();
    }
    public void OnDisable()
    {
        if (ProviderDD != null)
            ProviderDD.onValueChanged.RemoveAllListeners();
    }
    public async void LoadProvider()
    {
        IWebRequestReponse response = await client.SendWebRequest("Get", "/Provider/ListProviders");
        switch (response)
        {
            case WebRequestData<string>data:
                List<CareProvider> providerData = JsonConvert.DeserializeObject<List<CareProvider>>(data.Data, JsonHelper.CamelCaseSettings);
                SetProvider(providerData);
                break;
            case WebRequestError errorResponse:
                string errorMessage = errorResponse.ErrorMessage;
                Debug.Log("Provider error: " + errorMessage);
                break;
        }
    }
    public void SetProvider(List<CareProvider> data)
    {
        providers = data ?? new List<CareProvider>();
        ProviderDD.ClearOptions();
        ProviderDD.AddOptions(providers.ConvertAll(p => p.Name));

        // ensure we update treatments when the selected provider changes
        ProviderDD.onValueChanged.RemoveAllListeners();
        ProviderDD.onValueChanged.AddListener(index =>
        {
            if (index >= 0 && index < providers.Count)
                SetTreatment(providers[index]);
            else
                SetTreatment(null);
        });

        // set treatments for the currently selected provider (if any)
        if (providers.Count > 0)
            SetTreatment(providers[Mathf.Clamp(ProviderDD.value, 0, providers.Count - 1)]);
        else
            SetTreatment(null);
    }
    public void SetTreatment(CareProvider selectedProvider)
    {
        TreatmentDD.ClearOptions();
        if (selectedProvider == null || selectedProvider.ChildTreatments == null)
            return;

        List<ChildTreatment> data = selectedProvider.ChildTreatments.ToList();
        TreatmentDD.AddOptions(data.ConvertAll(t => t.ChildTreatmentName));
    }
}
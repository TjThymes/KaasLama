using Newtonsoft.Json;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ProviderAndTreatmentData : MonoBehaviour
{
    [SerializeField] WebClient client;
    [SerializeField] TMP_Dropdown ProviderDD, TreatmentDD;

    List<CareProvider>  providers;
    List<ChildTreatment> treatments;
    public CareProvider currentProvider;
    public ChildTreatment currentTreatment;


    void OnEnable() => LoadData();
    public async void LoadData()
    {
        IWebRequestReponse response = await client.SendWebRequest("GET", "Provider/ListProviders");
        switch (response)
        {
            case WebRequestData<string> data:
                SetProviders(JsonConvert.DeserializeObject<ApiResponseRegisterDto>(data.Data).ListDataProviders);
                break;
            case WebRequestError errorResponse:
                Debug.Log("Provider error: " + errorResponse.ErrorMessage);
                break;
        }
    }
    public void SetProviders(List<CareProvider> providers)
    {
        this.providers = providers?.ToList() ?? new List<CareProvider>();

        ProviderDD.onValueChanged.RemoveAllListeners();
        ProviderDD.ClearOptions();

        if (this.providers.Count > 0)
        {
            ProviderDD.AddOptions(this.providers.Select(p => p.Name).ToList());
            ProviderDD.onValueChanged.AddListener(OnProviderDropdownChanged);
            currentProvider = this.providers[0];
            SetTreatments(currentProvider);
        }
        else
        {
            currentProvider = null;
            treatments = new List<ChildTreatment>();
            TreatmentDD.onValueChanged.RemoveAllListeners();
            TreatmentDD.ClearOptions();
            currentTreatment = null;
        }
    }
    void SetTreatments(CareProvider selectedProvider)
    {
        TreatmentDD.onValueChanged.RemoveAllListeners();

        if (selectedProvider == null || selectedProvider.ChildTreatments == null)
        {
            treatments = new List<ChildTreatment>();
            TreatmentDD.ClearOptions();
            currentTreatment = null;
            return;
        }

        treatments = selectedProvider.ChildTreatments.ToList();

        TreatmentDD.ClearOptions();
        TreatmentDD.AddOptions(treatments.Select(p => p.ChildTreatmentName).ToList());
        TreatmentDD.onValueChanged.AddListener(OnTreatmentDropdownChanged);

        currentTreatment = treatments.Count > 0 ? treatments[0] : null;
    }
    public void OnProviderDropdownChanged(int index)
    {
        if (providers == null || index < 0 || index >= providers.Count) return;

        currentProvider = providers[index];
        SetTreatments(currentProvider);
    }
    public void OnTreatmentDropdownChanged(int index)
    {
        if (treatments == null || index < 0 || index >= treatments.Count) return;

        currentTreatment = treatments[index];
    }
    public void SetProviderAndTreatmentById(Guid ProviderId, Guid TreatmentId)
    {
        if (providers == null || providers.Count == 0)
        {
            Debug.LogWarning("Providers not loaded yet. Cannot set provider/treatment by id.");
            return;
        }

        int providerIndex = providers.FindIndex(p => p.CareProvider_ID == ProviderId);
        if (providerIndex == -1)
        {
            Debug.LogWarning($"Provider with id {ProviderId} not found.");
            return;
        }

        ProviderDD.onValueChanged.RemoveAllListeners();
        ProviderDD.value = providerIndex;
        ProviderDD.onValueChanged.AddListener(OnProviderDropdownChanged);

        currentProvider = providers[providerIndex];

        SetTreatments(currentProvider);

        if (treatments == null || treatments.Count == 0)
        {
            Debug.LogWarning("Selected provider has no treatments.");
            return;
        }

        int treatmentIndex = treatments.FindIndex(t => t.ChildTreatment_ID == TreatmentId);
        if (treatmentIndex == -1)
        {
            Debug.LogWarning($"Treatment with id {TreatmentId} not found for provider {currentProvider?.Name}.");
            return;
        }

        TreatmentDD.onValueChanged.RemoveAllListeners();
        TreatmentDD.value = treatmentIndex;
        TreatmentDD.onValueChanged.AddListener(OnTreatmentDropdownChanged);

        currentTreatment = treatments[treatmentIndex];
    }
}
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

    List<CareProvider> providers = new();
    List<ChildTreatment> treatments = new();
    public CareProvider currentProvider;
    public ChildTreatment currentTreatment;


    void OnEnable() => LoadData();
    public async void LoadData()
    {
        IWebRequestReponse response = await client.SendWebRequest("GET", "Provider/ListProviders");
        switch (response)
        {
            case WebRequestData<string> data:
                var result = JsonConvert.DeserializeObject<ProviderListResponse>(data.Data);
                SetProviders(result.listDataProviders);
                break;
            case WebRequestError errorResponse:
                Debug.Log("Provider error: " + errorResponse.ErrorMessage);
                break;
        }
    }
    public void SetProviders(List<CareProvider> data)
    {
        ProviderDD.onValueChanged.RemoveAllListeners();
        ProviderDD.ClearOptions();
        ProviderDD.AddOptions(data.Select(p => p.Name).ToList());
        ProviderDD.onValueChanged.AddListener(OnProviderDropdownChanged);
        currentProvider = data[0];
        SetTreatments(currentProvider);
    }
    void SetTreatments(CareProvider selectedProvider)
    {
        TreatmentDD.onValueChanged.RemoveAllListeners();
        List<ChildTreatment> data = selectedProvider.ChildTreatments.ToList();  
        TreatmentDD.ClearOptions();
        TreatmentDD.AddOptions(data.Select(p => p.ChildTreatmentName).ToList());
        TreatmentDD.onValueChanged.AddListener(OnProviderDropdownChanged);
        currentTreatment = data[0];
    }
    public void OnProviderDropdownChanged(int index)
    {
        currentProvider = providers[index];
        SetTreatments(currentProvider);
    }
    public void OnTreatmentDropdownChanged(int index)
    {
        currentTreatment = treatments[index];
    }
    public void SetProviderAndTreatmentById(Guid ProviderId, Guid TreatmentId)
    {
        foreach (CareProvider provider in providers)
        {
            if (provider.CareProvider_ID == ProviderId)
            {
                currentProvider = provider;
                break;
            }
        }
        foreach (ChildTreatment treatment in treatments)
        {
            if (treatment.ChildTreatment_ID == TreatmentId)
            {
                currentTreatment = treatment;
                break;
            }
        }
    }
}   
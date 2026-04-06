using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

public class StepsAndProgress : MonoBehaviour
{

    [SerializeField] WebClient client;
    [SerializeField] ProviderAndTreatmentData providerAndTreatmentData;
    List<ProgressStep> steps;
    int currentStepIndex;

    //step screen element
    [SerializeField] TitleBar titleBar;
    [SerializeField] ProgressBar progressBar;
    [SerializeField] TMP_Text stepDescription;
    [SerializeField] MediaObject mediaObject;
    [SerializeField] GameObject gameButton;
    [SerializeField] GameObject NextButton;
    [SerializeField] GameObject PreviousButton;
    public void Next()
    {
        if (currentStepIndex == steps.Count - 1)
        {
            return;
        }
        currentStepIndex++;
        LoadStep(steps[currentStepIndex]);
        UpdateProgress(steps[currentStepIndex].TreatmentStep_Id, true);
    }
    public void Previous()
    {
        if (currentStepIndex == 0)
        {
            return;
        }
        currentStepIndex--;
        LoadStep(steps[currentStepIndex]);
        UpdateProgress(steps[currentStepIndex].TreatmentStep_Id, false);
    }
    public async void GoToRightStep(List<ProgressStep> steps)
    {
        Guid ID;
        IWebRequestReponse response = await client.SendWebRequest("Get", "Treatment/GetLastTreatmentStepCompleted");
        switch (response)
        {
            case WebRequestData<string> data:
                List<TreatmentProgress> temp = JsonConvert.DeserializeObject<ApiResponseRegisterDto>(data.Data).ListTreatmentProgressData.ToList();
                if (temp.Count != 0)
                {
                    ID = temp.FirstOrDefault().TreatmentSteps_ID;
                    Debug.Log(ID);
                }
                else
                {
                    ID = steps.FirstOrDefault().TreatmentStep_Id;
                    Debug.Log(ID);
                }

                for (int i = 0; i < steps.Count; i++)
                {
                    if (steps[i].TreatmentStep_Id == ID)
                    {
                        currentStepIndex = i;
                        LoadStep(steps[i]);
                        break;
                    }
                }

                break;
            case WebRequestError errorResponse:
                Debug.Log("Provider error: " + errorResponse.ErrorMessage);
                break;
            default: break;
        }
    }
    public async void GetSteps()
    {
        IWebRequestReponse response = await client.SendWebRequest("GET", $"Treatment/childtreatment/{providerAndTreatmentData.currentTreatment.ChildTreatment_ID}/steps");
        switch (response)
        {
            case WebRequestData<string> data:
                GetProgress(JsonConvert.DeserializeObject<ApiResponseRegisterDto>(data.Data).ListTreatmentStepsData); 
                break;  
            case WebRequestError errorResponse:
                Debug.Log("Provider error: " + errorResponse.ErrorMessage);
                break;
            default: break;
        }
    }
    void LoadStep(ProgressStep step)
    {
        Debug.Log("Loading step");
        NextButton.SetActive(currentStepIndex < steps.Count - 1);
        PreviousButton.SetActive(currentStepIndex > 0);

        // todo find where to init the progress bar
        // set progress bar value here

        progressBar.SetValue(currentStepIndex);

        titleBar.SwitchTitleText(step.Title);
        stepDescription.text = step.Description;

        if (step.Has_Game)
        {
            gameButton.SetActive(true);
        }
        else
        {
            gameButton.SetActive(false);
        }

        mediaObject.SetMedia();
    }
    public async void GetProgress(List<TreatmentSteps> steps)
    {
        IWebRequestReponse response = await client.SendWebRequest("GET", "Treatment/progress");
        switch (response)
        {
            case WebRequestData<string> data:
                SetProgress(JsonConvert.DeserializeObject<ApiResponseRegisterDto>(data.Data).ListTreatmentProgressDtoData, steps);
                break;
            case WebRequestError errorResponse:
                Debug.Log("Provider error: " + errorResponse.ErrorMessage);
                break;
        }
    }
    public async void UpdateProgress(Guid treatmentStepId, bool trueOrFalse)
    {
        await client.SendWebRequest("PUT", "Treatment/SetTreatmentCompleted", JsonConvert.SerializeObject(new StepUpdate { TreatmentStepId = treatmentStepId, State = trueOrFalse }));
    }
    public void SetProgress(List<TreatmentProgressDto> progress, List<TreatmentSteps> treatmentsteps)
    {
        steps = new List<ProgressStep>();

        foreach (var treatmentStep in treatmentsteps)
        {
            var matchingProgress = progress?.Find(p => p.TreatmentStepId == treatmentStep.TreatmentSteps_ID);

            var progressStep = new ProgressStep
            {
                TreatmentStep_Id = treatmentStep.TreatmentSteps_ID,
                isCompleted = matchingProgress?.IsCompleted ?? false,
                Title = treatmentStep.Title,
                Description = treatmentStep.Description,
                Media_Type = treatmentStep.Media_Type,
                Media_URL = treatmentStep.Media_URL,
                Has_Game = treatmentStep.Has_Game
            };

            if (!steps.Exists(s => s.TreatmentStep_Id == progressStep.TreatmentStep_Id))
            {
                steps.Add(progressStep);
            }
        }
        GoToRightStep(steps);
    }
}

class StepUpdate
{
    public Guid TreatmentStepId { get; set; }
    public bool State { get; set; }
}
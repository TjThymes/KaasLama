    using NUnit.Framework;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Steps : MonoBehaviour
{
    [SerializeField] ProviderAndTreatmentData providerAndTreatmentData;
    List<TreatmentSteps> steps;
    TreatmentSteps currentStep;

    //step screen elements
    [SerializeField] TMP_Text stepTitle;
    [SerializeField] TMP_Text stepDescription;
    [SerializeField] MediaObject mediaObject;
    [SerializeField] GameObject gameButton;


    public void GetTreatmentSteps()
    {
        steps = (List<TreatmentSteps>)providerAndTreatmentData.currentTreatment.TreatmentSteps;
    }
    public void GoTostep(int index = 0, string NextOrPrevious = "")
    {
        if (NextOrPrevious == "Next")
        {
            currentStep = steps[index + 1];
        }
        else if (NextOrPrevious == "Previous")
        {
            currentStep = steps[index - 1];
        }
        else
        {
            currentStep = steps[index];
        }
        Loadstep(currentStep);
    }
    void Loadstep(TreatmentSteps step)
    {
        stepTitle.text = step.Title;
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
}

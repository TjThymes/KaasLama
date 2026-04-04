    using NUnit.Framework;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Steps : MonoBehaviour
{
    [SerializeField] ProviderAndTreatmentData providerAndTreatmentData;
    List<TreatmentSteps> steps;
    TreatmentSteps currentStep;

    //step screen elements
    [SerializeField] TMP_Text stepTitle;
    [SerializeField] TMP_Text stepDescription;
    [SerializeField] MediaObject mediaObject;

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
        mediaObject.SetMedia();

    }
}

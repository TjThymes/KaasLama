using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;

public class Steps : MonoBehaviour
{
    [SerializeField] ProviderAndTreatmentData providerAndTreatmentData;
    List<TreatmentSteps> steps;
    TreatmentSteps currentStep;
    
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
        //Load the step's media, title, and description into the UI TODO
    }
}

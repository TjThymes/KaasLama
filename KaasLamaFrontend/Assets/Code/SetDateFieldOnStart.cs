using UnityEngine;
using TMPro;
using System;

public class SetDateFieldOnStart : MonoBehaviour
{
    [SerializeField] private bool SetToCurrentDateOnStart = true;

    void Start()
    {
        GetComponent<TMP_InputField>().text = DateTime.Now.ToString("yyyy-MM-dd");
    }

}

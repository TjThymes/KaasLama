using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ParentControlProgress : MonoBehaviour
{
    public GameObject buttonPrefab;
    public Transform container;

    public int totalStages = 6;
    public int currentStage = 3;

    private List<Button> buttons = new List<Button>();

    void Start()
    {
        GenerateButtons();
        UpdateUI();
    }

    void GenerateButtons()
    {
        // Clear old buttons
        foreach (Transform child in container)
        {
            Destroy(child.gameObject);
        }

        buttons.Clear();

        for (int i = 0; i < totalStages; i++)
        {
            int index = i;

            GameObject obj = Instantiate(buttonPrefab, container);
            Button btn = obj.GetComponent<Button>();

            TMP_Text txt = obj.GetComponentInChildren<TMP_Text>();
            txt.text = (i + 1).ToString();

            btn.onClick.AddListener(() => SetStage(index));
            
            buttons.Add(btn);
        }
    }

    public void SetStage(int index)
    {
        currentStage = index;
        UpdateUI();
    }

    void UpdateUI()
    {
        for (int i = 0; i < buttons.Count; i++)
        {
            ColorBlock colors = buttons[i].colors;

            if (i > currentStage)
            {
                colors.normalColor = Color.gray;
            }
            else if (i < currentStage)
            {
                colors.normalColor = Color.green;
            }
            buttons[i].colors = colors;
        }
    }
}

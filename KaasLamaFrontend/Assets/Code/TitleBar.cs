using UnityEngine;
using TMPro;

public class TitleBar : MonoBehaviour
{
    [SerializeField] private TMP_Text _text;
    private TriggerAnimation _triggerAnimation;
    private string _title;

    void Start()
    {
        _triggerAnimation = GetComponent<TriggerAnimation>();
        _triggerAnimation.OnFinishedCallback.AddListener(OnFinishedCallback);
    }

    public void SwitchTitleText(string title)
    {
        _triggerAnimation.Hide();
        _title = title;
    }

    public void OnFinishedCallback(bool hidden)
    {
        Debug.Log("Callback triggered: " + hidden);
        if (hidden && _title != "")
        {
            _text.text = _title;
            _triggerAnimation.Show();
        }
    }
}

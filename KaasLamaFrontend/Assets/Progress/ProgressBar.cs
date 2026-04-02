using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ProgressBar : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private List<string> _stages = new List<string>();
    [SerializeField] private int maxValue;
    [SerializeField] private int currentValue;
    [SerializeField] private int unlockedValue;
    [SerializeField] private float scrollSpeed;
    private bool _valueChanged = false;

    [Header("Visuals")]
    [SerializeField] private List<Sprite> _notchSprites = new List<Sprite>();

    [Header("UI references")]
    [SerializeField] private TitleBar _titleBar;
    [SerializeField] private RectTransform _fullBar;
    [SerializeField] private RectTransform _indicator;
    [SerializeField] private GameObject _barPrefab;
    [SerializeField] private GameObject _notchPrefab;
    private RectTransform _rectTransform;
    private float _targetPosition;
    private List<RectTransform> _bars = new List<RectTransform>();

    private void Start()
    {
        _rectTransform = GetComponent<RectTransform>();

        maxValue = _stages.Count - 1;
        GenerateProgressBar();
        _valueChanged = true;
        UpdateProgressBarVisuals(true);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            currentValue++;

            if (currentValue > maxValue)
                currentValue = 0;

            SetValue(currentValue);
        }

        UpdateProgressBarVisuals();
    }

    private void GenerateProgressBar()
    {
        float BarLength = _rectTransform.rect.height;
        float SegmentSize = BarLength / maxValue;

        for (int i = 0; i <= maxValue; i++)
        {
            RectTransform notch = Instantiate(_notchPrefab).GetComponent<RectTransform>();
            notch.anchoredPosition = new Vector2(0, -SegmentSize * i);
            notch.gameObject.transform.SetParent(gameObject.transform, false);
            notch.gameObject.transform.SetSiblingIndex(i);

            notch.GetComponent<Image>().sprite = _notchSprites[Random.Range(0, _notchSprites.Count)];
            notch.rotation = Quaternion.Euler(0, 0, Random.Range(0.0f, 360.0f));

            float size = Random.Range(2.5f, 3.5f);
            notch.localScale = new Vector3(size, size, size);

            RectTransform barRect = Instantiate(_barPrefab).GetComponent<RectTransform>();
            barRect.gameObject.transform.SetParent(notch.gameObject.transform, false);
            barRect.anchoredPosition = new Vector3(0, SegmentSize * i);
            _bars.Add(barRect);
        }
    }

    private void UpdateProgressBarVisuals(bool instant = false)
    {
        if(_valueChanged)
        {
            float BarLength = _rectTransform.rect.height;
            float SegmentSize = BarLength / maxValue;
            _targetPosition = -SegmentSize * currentValue;
        }

        if(instant)
        {
            _indicator.anchoredPosition = new Vector2(0, _targetPosition);
            _fullBar.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, -_targetPosition);

            foreach(RectTransform rect in _bars)
            {
                rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, -_targetPosition + 100);
            }
        }
        else
        {
            float positionLerped = Mathf.Lerp(_indicator.anchoredPosition.y, _targetPosition, Time.deltaTime * scrollSpeed);
            _indicator.anchoredPosition = new Vector2(0, positionLerped);
            _fullBar.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, -positionLerped);
            foreach (RectTransform rect in _bars)
            {
                rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, -positionLerped + 100);
            }
        }
    }

    public void SetValue(int value)
    {
        currentValue = Mathf.Clamp(value, 0, maxValue);
        _valueChanged = true;
        UpdateProgressBarVisuals();
        _titleBar.SwitchTitleText(_stages[currentValue]);
    }

    public void AddValue(int amount)
    {
        SetValue(currentValue + amount);
    }
}

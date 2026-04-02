using UnityEngine;
using UnityEngine.Events;

public enum EasingFunctionType
{
    None,
    easeInCubic,
    easeInCirc,
    easeInOutCubic
}

public class TriggerAnimation : MonoBehaviour
{
    [SerializeField] private bool startHidden = true;
    [SerializeField] private Vector2 offset;
    [SerializeField] private float duration;
    [SerializeField] private EasingFunctionType easingFunction;
    private bool _shown = false;
    private Vector2 _hidePosition;
    private Vector2 _showPosition;
    private RectTransform _transform;
    private float _time;
    private bool _finished = true;

    public UnityEvent<bool> OnFinishedCallback;

    public void Awake()
    {
        _transform = GetComponent<RectTransform>();
        _showPosition = _transform.anchoredPosition;
        _hidePosition = _transform.anchoredPosition + offset;

        if(startHidden)
        {
            _transform.anchoredPosition = _hidePosition;
            _shown = false;
        }
        else
        {
            _shown = true;
        }
    }

    void Update()
    {
        if (_finished)
            return;

        _time += Time.deltaTime * duration;
        float EasedTime = _time;

        switch(easingFunction)
        {
            case EasingFunctionType.easeInCubic:
                EasedTime = _time * _time * _time;
                break;

            case EasingFunctionType.easeInCirc:
                EasedTime = 1 - Mathf.Sqrt(1 - Mathf.Pow(_time, 2));
                break;

            case EasingFunctionType.easeInOutCubic:
                EasedTime = _time < 0.5f ? 4.0f * _time * _time * _time : 1.0f - Mathf.Pow(-2.0f * _time + 2.0f, 3.0f) / 2.0f;
                break;

            case EasingFunctionType.None:
            default:
                break;
        }

        const float EPSILON = 1.0f;
        if (_shown)
        {
            Vector2 LerpedPosition = Vector2.Lerp(_hidePosition, _showPosition, EasedTime);
            _transform.anchoredPosition = LerpedPosition;

            if(Mathf.Abs(Vector2.Distance(LerpedPosition, _showPosition)) <= EPSILON)
            {
                _finished = true;
                _transform.anchoredPosition = _showPosition;
                OnFinishedCallback.Invoke(false);
            }
        }
        else
        {
            Vector2 LerpedPosition = Vector2.Lerp(_showPosition, _hidePosition, EasedTime);
            _transform.anchoredPosition = LerpedPosition;

            if (Mathf.Abs(Vector2.Distance(LerpedPosition, _hidePosition)) <= EPSILON)
            {
                _finished = true;
                _transform.anchoredPosition = _hidePosition;
                OnFinishedCallback.Invoke(true);
            }
        }     
    }

    public void Toggle()
    {
        _shown = !_shown;
        _finished = false;
        _time = 0;
    }

    public void Show(bool ignorestate = true)
    {
        if (_shown == true && !ignorestate)
            return;
        _shown = true;
        _finished = false;
        _time = 0;
    }

    public void Hide(bool ignorestate = true)
    {
        if (_shown == false && !ignorestate)
            return;
        _shown = false;
        _finished = false;
        _time = 0;
    }
}

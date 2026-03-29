using UnityEngine;

public class ScrollingBackground : MonoBehaviour
{
    [SerializeField] private bool IsScrolling = false;
    [SerializeField] private float ScrollSpeed;
    [SerializeField] private GameObject Background_01;
    [SerializeField] private GameObject Background_02;
    private float _height;
    private bool _background_01_isLowest = true;

    void Start()
    {
        _height = Background_02.transform.position.y;
    }

    // Update is called once per frame
    void Update()
    {
        Background_01.transform.position += Vector3.down * ScrollSpeed * Time.deltaTime;
        Background_02.transform.position += Vector3.down * ScrollSpeed * Time.deltaTime;

        if (_background_01_isLowest && Background_01.transform.position.y <= -_height)
        {
            Background_01.transform.position = new Vector3(0,_height,0);
            _background_01_isLowest=false;
        }

        if (!_background_01_isLowest && Background_02.transform.position.y <= -_height)
        {
            Background_02.transform.position = new Vector3(0, _height, 0);
            _background_01_isLowest = true;
        }
    }

    public void SetSpeed(float speed)
    {
        ScrollSpeed = speed;
    }
}

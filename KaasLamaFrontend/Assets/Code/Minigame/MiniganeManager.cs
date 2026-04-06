using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using Unity.VisualScripting;

public enum GameState
{
    NotInGame,
    InBlowingGame,
    InScrollerGame,
    GameOver
}


public class MiniganeManager : MonoBehaviour, IDragHandler
{
    [SerializeField] private Player Player;
    [SerializeField] private GameObject ControlsInfoGraphic;
    [SerializeField] private UserData userData;
    private bool _showInfoGraphic = true;
    private GameState _gameState;

    [Header("Audio")]
    [SerializeField] private AudioSource WindSFX;
    [SerializeField] private AudioSource SuccesSFX;
    [SerializeField] private AudioSource GameoverSFX;

    [Header("BlowingGame GUI references")]
    [SerializeField] private RectTransform ChargeMaskTransform;
    [SerializeField] private RectTransform ChargeFillTransform;
    [SerializeField] private ParticleSystem WindEffectBlowing_01;
    [SerializeField] private ParticleSystem WindEffectBlowing_02;
    [SerializeField] private Image MascotGraphic;
    [SerializeField] private GameObject MascotTextBox;
    [SerializeField] private TMP_Text MascotText;
    [SerializeField] private GameObject BlowingGameHomeButton;
    [SerializeField] private GameObject BlowingGameBackButton;

    [Header("BlowingGame GameSettings")]
    [SerializeField] private float BlowingDuration = 6;
    [SerializeField] private float BlowingFoxLeap = 0.3f;
    [SerializeField] private float TransitionDelay = 1f;
    private float _blowingTimer = 0;
    private bool _startedBlowing = false;
    private bool _applyingInput = false;

    [Header("Scroller Game controls")]
    [SerializeField] ScrollingBackground ScrollingBackground;
    [SerializeField] List<GameObject> ObstaclePrefabs;
    [SerializeField] float PlayerMovementSpeed;
    [SerializeField] float PlayerMaxMovementWidth;
    [SerializeField] float StartScrollSpeed;
    [SerializeField] float ScrollSpeedIncrease;
    [SerializeField] Vector2 ObstacleSpawnIntervalRange;
    [SerializeField] TMP_Text ScoreText;

    [Header("Gameover GUI references")]
    [SerializeField] GameObject GameOverPanel;
    [SerializeField] TMP_Text GameOverText;
    [SerializeField] GameObject GameOverHomeButton;
    [SerializeField] GameObject GameOverContinueButton;
    private List<GameObject> m_obstacles = new List<GameObject>();
    private float m_spawnTimer = 0;
    private float m_scrollSpeed;

    private float m_score;

    // touch swipe controls
    private float _horizontalInput;

    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        switch(_gameState)
        {
            case GameState.NotInGame: // not in game
                break;
            case GameState.InBlowingGame:
                BlowingGameUpdate();
                break;
            case GameState.InScrollerGame:
                ScrollerGameUpdate();
                break;
            case GameState.GameOver: // game over
                break;
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        // Only calculate input when in scrolling game state
        if(_gameState == GameState.InScrollerGame)
        {
            _horizontalInput = (eventData.position - eventData.pressPosition).normalized.x;

            if (Mathf.Abs(eventData.position.x - eventData.pressPosition.x) > 150f)
            {
                _showInfoGraphic = false;
                ControlsInfoGraphic.SetActive(false);
            }
        }
    }

    public void SetGameState(GameState state)
    {
        _gameState = state;
        switch(_gameState)
        {
            case GameState.NotInGame: // not in game
                Player.gameObject.SetActive(false);
                break;
            case GameState.InBlowingGame:
                StartBlowingGame();
                break;
            case GameState.InScrollerGame:
                StartScrollerGame();
                break;
            case GameState.GameOver: // game over
                break;
        }
    }

    private void StartBlowingGame()
    {
        ChargeMaskTransform.GetComponent<TriggerAnimation>().Show();
        MascotGraphic.GetComponent<TriggerAnimation>().Show();
        ScoreText.GetComponent<TriggerAnimation>().Hide(false);
        MascotText.text = $"Je moet {BlowingDuration} seconden blazen to het balke vol is";
        _startedBlowing = false;
        WindEffectBlowing_01.Stop();
        WindEffectBlowing_02.Stop();
        WindSFX.Stop();
        ScrollingBackground.SetSpeed(0);
        Player.gameObject.SetActive(true);
        ChargeFillTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 0);
    }
    private void BlowingGameUpdate()
    {
        // Check for inputting blowing or test button
        _applyingInput = Input.GetKey(KeyCode.Space);

        // wait for input
        if(!_startedBlowing && _applyingInput)
        {
            _blowingTimer = BlowingDuration;
            _startedBlowing = true;
            WindEffectBlowing_01.Play();
            WindEffectBlowing_02.Play();
            WindSFX.Play();
        }

        if(_startedBlowing)
        {
            _blowingTimer -= Time.deltaTime;

            if(_blowingTimer < 6 && _blowingTimer > 5.9)
                MascotText.text = $"Je moet {BlowingDuration} seconden blazen to het balke vol is";

            // start timer van 6 seconden
            if (_blowingTimer < 5 && _blowingTimer > 4.9)
                MascotText.text = "Goedzo! nu dit volhouden";

            // if timer is at half time
            if (_blowingTimer < 3 && _blowingTimer > 2.9)
                MascotText.text = "Je bent op de helft";

            if (_blowingTimer < BlowingFoxLeap && _blowingTimer > BlowingFoxLeap - 0.1f)
            {
                MascotText.text = "Je bent er bijna!";
                SuccesSFX.Play();
            }

            if (_blowingTimer <= -TransitionDelay)
            {
                // switch to next fase
                SetGameState(GameState.InScrollerGame);
            }

            if(!_applyingInput && _blowingTimer > BlowingFoxLeap)
            {
                _startedBlowing = false;
                _blowingTimer = BlowingDuration;
                WindEffectBlowing_01.Stop();
                WindEffectBlowing_02.Stop();
                WindSFX.Stop();
            }

            // Update charge meter graphics
            float maxHeight = ChargeMaskTransform.rect.height;
            float height = (maxHeight / BlowingDuration) * _blowingTimer;
            ChargeFillTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, maxHeight - height);
        }
    }


    private void StartScrollerGame()
    {
        if(_showInfoGraphic)
            ControlsInfoGraphic.GetComponent<TriggerAnimation>().Show();
        ChargeMaskTransform.GetComponent<TriggerAnimation>().Hide();
        MascotGraphic.GetComponent<TriggerAnimation>().Hide();
        ScoreText.GetComponent<TriggerAnimation>().Show();
        WindEffectBlowing_01.Stop();
        WindEffectBlowing_02.Stop();
        WindSFX.Play();
        m_scrollSpeed = StartScrollSpeed;
        m_spawnTimer = Random.Range(ObstacleSpawnIntervalRange.x, ObstacleSpawnIntervalRange.y);
        m_score = 0;
    }

    private void ScrollerGameUpdate()
    {
        // Increase scroll speed
        m_scrollSpeed += ScrollSpeedIncrease * Time.deltaTime;

        // Set background scrolling speed slower for paralexx affect that ground is further
        ScrollingBackground.SetSpeed(m_scrollSpeed * 0.8f);

        // Spawn random obstacle prefab at set intervals
        m_spawnTimer -= Time.deltaTime;
        if(m_spawnTimer <= 0)
        {
            int randomPrefabIndex = Random.Range(0, ObstaclePrefabs.Count);
            GameObject obstacle = Instantiate(ObstaclePrefabs[randomPrefabIndex]);

            // Random select side and flip sprite
            float xPos = obstacle.transform.position.x * (Random.Range(0, 2) == 0 ? -1 : 1);
            obstacle.transform.localScale = Vector3.Scale(obstacle.transform.localScale, new Vector3(xPos < 0 ? -1 : 1, 1, 1));

            // Set obstacle postion with added buffer based on scroll speed
            obstacle.transform.position = new Vector3(xPos, 5 + (m_scrollSpeed / 10), 0);
            
            m_obstacles.Add(obstacle);

            // Reset timer
            m_spawnTimer = Random.Range(ObstacleSpawnIntervalRange.x, ObstacleSpawnIntervalRange.y);
        }

        // Move all obstacles downwards
        m_obstacles.ForEach((m) => m.transform.position += Vector3.down * m_scrollSpeed * Time.deltaTime);

        // destroy out of screen prefabs and remove from list
        m_obstacles.RemoveAll(obstacle => {
            if (obstacle.transform.position.y < -8.0f)
            {
                Destroy(obstacle);
                return true; // Removes it from the list
            }
            return false; // Keeps it in the list
        });

        // Move player left and right based on horizontal swipe delta
        Vector3 newPlayerPosition = Player.transform.position + Vector3.right * _horizontalInput * PlayerMovementSpeed * Time.deltaTime;

        // Clamp position so its stays within the screen
        newPlayerPosition.x = Mathf.Clamp(newPlayerPosition.x, -PlayerMaxMovementWidth, PlayerMaxMovementWidth);
        Player.transform.position = newPlayerPosition;

        // Apply drag to player input so it returns to 0 so the player stops moving
        _horizontalInput *= 0.97f;

        // Update score over time
        m_score += Time.deltaTime;

        // Update score text
        string scoreText = "SCORE\n" + Mathf.FloorToInt(m_score); ;
        ScoreText.text = scoreText;
        ScoreText.transform.GetChild(0).GetComponent<TMP_Text>().text = scoreText;
    }

    public void GameOver()
    {
        SetGameState(GameState.GameOver);
        GameoverSFX.Play();

        // Show gameover panel
        string gameoverText = "Goed gedaan ";
        if (userData.UserName != null)
            gameoverText += $"{userData.childName} ";
        gameoverText += $"je bent {Mathf.FloorToInt(m_score)} meter ver gekomen!";
        GameOverText.text = gameoverText;
        GameOverPanel.GetComponent<TriggerAnimation>().Show();

        // Hide ingame score text
        ScoreText.GetComponent<TriggerAnimation>().Hide();

        // Reset player position
        Player.transform.position = new Vector3(0, Player.transform.position.y, 0);

        // kill all obstacles
        m_obstacles.RemoveAll(obstacle => {
                Destroy(obstacle);
                return true; // Removes it from the list
        });

        // stop background scroll
        ScrollingBackground.SetSpeed(0);
    }

    public void Restart()
    {
        GameOverPanel.GetComponent<TriggerAnimation>().Hide();
        SetGameState(GameState.InBlowingGame);
    }

    public void SetInBehandelStapMode(bool inBehandelStap)
    {
        GameOverHomeButton.SetActive(!inBehandelStap);
        GameOverContinueButton.SetActive(inBehandelStap);
        BlowingGameHomeButton.SetActive(!inBehandelStap);
        BlowingGameBackButton.SetActive(inBehandelStap);
    }
}


using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Events;

[DefaultExecutionOrder(-100)]
public class GameManager : MonoBehaviour
{
    #region Singleton Pattern
    private static GameManager instance;
    public static GameManager Instance => instance;
    #endregion

    #region Lives and Score

    public UnityEvent<int> OnLivesChanged = new UnityEvent<int>();

    public int maxLives = 9;
    private int _lives = 3;

    public int lives
    {
        get { return _lives; }
        set
        {
            int previousLives = _lives;

            _lives = Mathf.Clamp(value, 0, maxLives);

            if (_lives == previousLives)
                return;

            Debug.Log($"Lives have changed to {_lives}");

            OnLivesChanged?.Invoke(_lives);

            if (_lives <= 0)
            {
                GameOver();
            }
            else if (_lives < previousLives)
            {
                Respawn();
            }
        }
    }

    private int _score = 0;

    public int score
    {
        get { return _score; }
        set
        {
            _score = Mathf.Max(0, value);
        }
    }

    #endregion

    #region Player References

    [SerializeField] private PlayerController playerPrefab;

    private PlayerController playerInstance;
    public PlayerController PlayerInstance => playerInstance;

    private Vector3 currentCheckpoint;

    #endregion

    #region Events

    public delegate void PlayerStateDelegate(PlayerController player);

    public event PlayerStateDelegate OnPlayerSpawned;
    public event PlayerStateDelegate OnPlayerRespawned;

    #endregion

    #region Unity Methods

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            return;
        }

        Destroy(gameObject);
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "Game")
        {
            ResetLevel();
        }
    }

    void Update()
    {
        // Testing lives
        if (Input.GetKeyDown(KeyCode.J))
        {
            lives++;
        }

        if (Input.GetKeyDown(KeyCode.K))
        {
            lives--;
        }
    }

    #endregion

    #region Level Management

    private void ResetLevel()
    {
        // Reset lives
        _lives = 3;

        // Reset score
        score = 0;

        // Clear previous player and checkpoint
        playerInstance = null;
        currentCheckpoint = Vector3.zero;

        // Resume game if previously paused
        Time.timeScale = 1f;

        // Notify UI
        OnLivesChanged?.Invoke(_lives);

        Debug.Log("Level Reset!");
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    #endregion

    #region Player Management

    public void RegisterPlayer(PlayerController player)
    {
        if (player == null)
            return;

        playerInstance = player;

        UpdateCheckpoint(player.transform.position);

        OnPlayerSpawned?.Invoke(playerInstance);

        Debug.Log("Player registered successfully!");
    }

    public void SpawnPlayer(Vector3 pos)
    {
        playerInstance = Instantiate(playerPrefab, pos, Quaternion.identity);

        UpdateCheckpoint(pos);

        OnPlayerSpawned?.Invoke(playerInstance);
    }

    public void UpdateCheckpoint(Vector3 newPos)
    {
        currentCheckpoint = newPos;
    }

    private void Respawn()
    {
        if (playerInstance == null)
        {
            Debug.LogWarning("Cannot respawn: Player does not exist!");
            return;
        }

        Rigidbody2D rb = playerInstance.GetComponent<Rigidbody2D>();

        playerInstance.transform.position = currentCheckpoint;

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }

        OnPlayerRespawned?.Invoke(playerInstance);

        Debug.Log("Player respawned!");
    }

    #endregion

    #region Game Over

    private void GameOver()
    {
        Debug.Log("Game Over! Returning to Main Menu.");

        Time.timeScale = 1f;
        SceneManager.LoadScene("Title");
    }

    #endregion
}

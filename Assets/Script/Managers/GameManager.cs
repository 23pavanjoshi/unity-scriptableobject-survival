using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    // Singleton instance
    public static GameManager Instance { get; private set; }

    // Explicit state machine
    public enum GameState
    {
        Menu,
        Playing,
        Paused,
        GameOver
    }

    // Current state
    public GameState CurrentState { get; set; }

    // Event broadcast for state changes
    public event Action<GameState> OnStateChanged;

    private void Awake()
    {
        // Enforce singleton pattern
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Initialize state
        ChangeState(GameState.Menu);
    }

    /// <summary>
    /// Explicitly change the game state and broadcast event.
    /// </summary>
    public void ChangeState(GameState newState)
    {
        if (CurrentState == newState) return;

        CurrentState = newState;
        OnStateChanged?.Invoke(CurrentState);
    }

    // Example triggers
    public void StartGame() => ChangeState(GameState.Playing);
    public void PauseGame() => ChangeState(GameState.Paused);
    public void ResumeGame() => ChangeState(GameState.Playing);
    public void EndGame() => ChangeState(GameState.GameOver);
    public void ReturnToMenu() => ChangeState(GameState.Menu);
}
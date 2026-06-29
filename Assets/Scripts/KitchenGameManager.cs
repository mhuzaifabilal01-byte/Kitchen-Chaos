using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Policy;
using UnityEngine;

public class KitchenGameManager : MonoBehaviour
{
    public static KitchenGameManager instance { get; private set; }
    public event EventHandler OnStateChanged;
    public event EventHandler OnGamePaused;
    public event EventHandler OnGameUnPaused;
     private enum State
    {
        WaitingtoStart,
        CountDowntoStart,
        GamePlaying,
        GameOver,
    }
    private State state;
    private void Start()
    {
        GameInput.instance.OnPauseAction += GameInput_OnPauseAction;
        GameInput.instance.OnInteractAction += GameInput_OnInteractAction;
    }

    private void GameInput_OnInteractAction(object sender, EventArgs e)
    {
       if(state==State.WaitingtoStart)
        {
            state = State.CountDowntoStart;
            OnStateChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    private void GameInput_OnPauseAction(object sender, EventArgs e)
    {
        TooglePauseGame();
    }

    private void Awake()
    {
        instance = this;
        state = State.WaitingtoStart;
    }
    private float countDownToStartTimer = 3f;
    private float gamePlayTimer ;
    private float gamePlayTimerMax = 60f;
    private bool gamePaused = false;
    private void Update()
    {
        switch(state)
        {
            case State.WaitingtoStart:
                break;
                case State.CountDowntoStart:
                countDownToStartTimer -= Time.deltaTime;
                if(countDownToStartTimer <= 0 )
                {
                    state= State.GamePlaying;
                    gamePlayTimer = gamePlayTimerMax;
                    OnStateChanged?.Invoke(this, EventArgs.Empty);
                }
                break;
                case State.GamePlaying:
                gamePlayTimer -= Time.deltaTime;
                if( gamePlayTimer <= 0 )
                {
                    state = State.GameOver;
                    OnStateChanged?.Invoke(this, EventArgs.Empty);
                }

                break;
                case State.GameOver: 
                
                break;
        }
    }
    public bool IsGamePlaying()
    {
        return state==State.GamePlaying;
    }
    public bool IsCountDownToStartActive()
    {
        return state == State.CountDowntoStart;
    }
    public float GetCountDownToStartTimer()
    {
        return countDownToStartTimer;
    }
    public bool IsGameOver()
    {
        return state == State.GameOver;
    }
    public float GetGamePlayTimerNormalized()
    {
        return 1 - (gamePlayTimer/gamePlayTimerMax);
    }
    public void TooglePauseGame()
    {
        gamePaused = !gamePaused;
        if( gamePaused )
        {
            Time.timeScale = 0f;
            OnGamePaused?.Invoke(this,EventArgs.Empty);
        }
        else
        {
            Time.timeScale = 1f;
            OnGameUnPaused?.Invoke(this,EventArgs.Empty);
        }
    }
}

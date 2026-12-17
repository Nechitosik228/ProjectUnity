using UnityEngine;

public class UIManager : MonoBehaviour
{
    public EventBus _eventBus { get; private set; }
    public UIState _currentUIState { get; private set; } = UIState.SYSTEM;
    public UISubState _currentUISubState { get; private set; } = UISubState.GAMEPLAY;

    private ButtonType _type;

    public void Initialize(EventBus eventBus)
    {
        _eventBus = eventBus;
        _eventBus.OnGameStateChanged += OnGameStateChanged;
        _eventBus.OnButtonType += GetButtonType;
        _eventBus.OnInventoryButtonPressed += OnInventoryRequest;
        _eventBus.OnPausePressed += OnPauseRequest;
    }

    private void UISubStateChangeRequest(UISubState newState)
    {
        Debug.Log(_currentUIState);
        if (_currentUIState != UIState.GAME) return;

        // switch (newState)
        // {
        //     case UIState.GAME:
        //         break;
        //     case UIState.MENU:
        //         break;
        //     case UIState.LOADING:
        //         break;
        // }

        _currentUISubState = newState;
        _eventBus.OnUISubStateChangeTrigger(newState);
    }

    private void OnInventoryRequest()
    {
        if (_currentUISubState == UISubState.GAMEPLAY)
        {
            UISubStateChangeRequest(UISubState.INVENTORY);
        }
        else if (_currentUISubState == UISubState.INVENTORY)
        {
            UISubStateChangeRequest(UISubState.GAMEPLAY);
        }
    }

    private void OnPauseRequest()
    {
        if (_currentUISubState == UISubState.GAMEPLAY)
        {
            UISubStateChangeRequest(UISubState.PAUSE);
        }
        else if (_currentUISubState == UISubState.PAUSE)
        {
            UISubStateChangeRequest(UISubState.GAMEPLAY);
        }
    }

    private void UIChangeRequest(UIState newState)
    {
        if (_currentUIState == newState) return;
        switch (newState)
        {
            case UIState.SYSTEM:
                break;
            case UIState.GAME:
                _currentUIState = UIState.GAME;
                break;
            case UIState.MENU:
                break;
            case UIState.LOADING:
                break;
        }

        _currentUIState = newState;
        _eventBus.OnUIStateChangeTrigger(newState);
    }

    private void OnGameStateChanged(GameState newState)
    {
        switch (newState)
        {
            case GameState.GAME:
                UIChangeRequest(UIState.GAME);
                break;
            case GameState.MENU:
                UIChangeRequest(UIState.MENU);
                break;
            case GameState.LOADING:
                UIChangeRequest(UIState.LOADING);
                break;
        }
    }

    private void GetButtonType(ButtonType type)
    {
        GameState state = GameManager.Instance._currentGameState;
        switch (type)
        {
            case ButtonType.GAME:
                if (state == GameState.MENU)
                {
                    _eventBus.OnGameChangeRequestTrigger(GameState.GAME);
                }
                break;
            case ButtonType.MENU:
                break;
            case ButtonType.SETTINGS:
                UIChangeRequest(UIState.SETTINGS);
                break;
        }
    }
}


public enum UIState
{
    SYSTEM = 0,
    GAME = 1,
    MENU = 2,
    LOADING = 3,
    SETTINGS = 4,
}

public enum UISubState
{
    GAMEPLAY = 0,
    INVENTORY = 1,
    PAUSE = 2,
}
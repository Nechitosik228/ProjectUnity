using TMPro;
using UnityEngine;
using UnityEngine.UI;

public abstract class UIButton : MonoBehaviour
{
    [SerializeField] protected Button _button;
    [SerializeField] protected TMP_Text _textField;

    protected EventBus _eventBus;

    private void Awake()
    {
        Initialize();
    }
    protected virtual void Initialize()
    {
        _eventBus = GameManager.Instance._eventBus;
        _button.onClick.AddListener(SendPayLoad);
    }
    protected virtual void DeInitialize()
    {
        _button.onClick.RemoveListener(SendPayLoad);
    }
    private void OnDestroy()
    {
        DeInitialize();
    }

    protected virtual void SendPayLoad()
    {

    }
}


public enum ButtonType
{
    DEFAULT = 0,
    MENU = 1,
    GAME = 2,
    SETTINGS = 3,
}
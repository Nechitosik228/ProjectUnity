using UnityEngine;

public class InventoryController : MonoBehaviour
{
    [SerializeField] private GameObject _panel;

    private EventBus _eventBus;

    private void OnEnable()
    {
        _eventBus = GameManager.Instance._eventBus;

        _eventBus.OnUISubStateChanged += UISubStateChanged;
    }

    private void OnDisable()
    {
        _eventBus.OnUISubStateChanged -= UISubStateChanged;
    }

    private void TurnOnPanel(bool t)
    {
        _panel.SetActive(t);
    }

    private void UISubStateChanged(UISubState state)
    {
        Debug.Log("ds;josdiojksd");
        TurnOnPanel(state == UISubState.GAMEPLAY);
    }
}


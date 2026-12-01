using UnityEngine;
using UnityEngine.UI;

public class UndoButton : MonoBehaviour
{
    public Button button;

    private void Awake()
    {
        if (button == null)
            button = GetComponent<Button>();
    }

    public bool CanUndo => HexWalker.CanUndo && TurnManager.IsTurn(GameManager.Player);

    private void Update()
    {
        if (!button) return;

        button.interactable = CanUndo;
    }

    public void Undo()
    {
        if (CanUndo) HexWalker.UndoMovement();
    }
}

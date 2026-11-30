using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class MainMenuContinue : MonoBehaviour
{
    private Button button;

    private void Awake()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(ContinueGame);
    }

    private void OnEnable()
    {
        button.interactable = GameManager.HasSave;
    }

    public void ContinueGame()
    {
        GameManager.LoadGame();
    }

    private void OnDestroy()
    {
        button.onClick.RemoveListener(ContinueGame);
    }
}
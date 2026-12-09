using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class UI_ShowAvailableMoves : MonoBehaviour
{
    [SerializeField] private UI_MoveDisplay prefab;
    [SerializeField] private TextMeshProUGUI tooltip;

    private List<UI_MoveDisplay> buttons;

    private void Awake()
    {
        buttons = new List<UI_MoveDisplay>(GetComponentsInChildren<UI_MoveDisplay>(true));

        foreach (var item in buttons)
            item.hoverAction = PrintTooltip;
    }

    private void OnEnable()
    {
        LoadCurrentMoves();
    }

    public void LoadCurrentMoves()
    {
        CloseButtons();

        if (UI_FullArmyDisplay.CurrentHero == null) return;

        var list = UI_FullArmyDisplay.CurrentHero.KnownSkills();

        while (buttons.Count < list.Count)
        {
            var item = Instantiate(prefab, transform);
            item.hoverAction = PrintTooltip;
            buttons.Add(item);
        }

        for (int i = 0; i < list.Count; i++)
        {
            buttons[i].PassObject(list[i]);
            buttons[i].SetActive(true);
        }
    }

    public void CloseButtons()
    {
        foreach (var item in buttons)
            item.gameObject.SetActive(false);
    }

    public void PrintTooltip(Skill skill)
    {
        tooltip.text = skill != null ? skill.PrintTooltip() : "";
    }
}
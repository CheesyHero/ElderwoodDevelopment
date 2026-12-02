using UnityEngine;
using TMPro;

public class ResultsPlayerStatsPrinter : MonoBehaviour
{
    public TextMeshProUGUI text;

    private void Start()
    {
        LoadStats();
    }

    public void LoadStats()
    {
        text.text = "<size=32><color=#FFD700><b><u>Campaign Results</u></b></color></size>\n";

        PrintStat("Highest World Reached", PlayerStats.RunHighestWorld);
        PrintStat("Encounters Completed", PlayerStats.RunEncountersCompleted);
        PrintStat("Total Gold Earned", PlayerStats.RunMoney, "g");
    }

    private void PrintStat(string title, int value, string suffix = "")
    {
        text.text += $"<size=24><color=#D4C5A3>{title}: </color><color=#FFD700><b>{value:N0}{suffix}</b></color></size>\n";
    }
}
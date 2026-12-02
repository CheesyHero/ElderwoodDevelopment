using UnityEngine;

public class UI_EndGame : MonoBehaviour
{
    public GameObject victoryHandle;
    public GameObject defeatHandle;

    private void OnEnable()
    {
        LoadResult();
    }

    public void LoadResult()
    {
        ResultsEndCardManager.victory = GameManager.Player == HexCrawlManager.Winner;

        victoryHandle.SetActive(ResultsEndCardManager.victory);
        defeatHandle.SetActive(!ResultsEndCardManager.victory);

        if (ResultsEndCardManager.victory == false)
            PlayerStats.FailRun();

        else PlayerStats.CompleteEncounter();
    }
}
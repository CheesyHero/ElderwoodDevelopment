using UnityEngine;

public class DeckManager : CardHandler
{
    [Header("Manager Data")]
    public Army parent;
    public int maxHandSize = 5;
    public int handOverflow { get { return hand.Size() - maxHandSize; } }

    private int requiredDiscards;

    public int RequiredDiscards => requiredDiscards;
    public bool IsDiscarding => requiredDiscards > 0;

    public void RequireDiscards(int amount)
    {
        requiredDiscards = Mathf.Max(0, amount);
        BannerArray.PrintReport($"Please discard <color=red>{requiredDiscards}</color> cards..."); 
        PlayerSelection.Cancel();
    }
    public bool DiscardRequiredCard(Card card)
    {
        if (!IsDiscarding || !hand.Move(card, discard))
            return false;

        requiredDiscards = Mathf.Max(0, requiredDiscards - 1);

        if (IsDiscarding)
            BannerArray.PrintReport($"Please discard <color=red>{requiredDiscards}</color> cards...");

        OnDeckUpdated?.Invoke(this);
        return true;
    }

    public override string ToString()
    {
        return parent ? parent.team.ToString() : base.ToString();
    }

    public void LoadDeck(Army source)
    {
        if(source != null && source.generationList)

        parent = source;
        deck.SetOwnership(parent);

        var p = parent ? parent.generationList : null;

        if (p == null) return;
        else Initialize(p.commands);
    }

    public Zone GetZone(E_PickCardFromZone zone)
    {
        return zone switch
        {
            E_PickCardFromZone.Hand => hand,
            E_PickCardFromZone.Discard => discard,
            E_PickCardFromZone.Exile => exile,
            E_PickCardFromZone.None => null,
            _ => hand,
        };
    }

    public void ResetDeck()
    {
        hand.MoveAllTo(deck);
        discard.MoveAllTo(deck);
        exile.MoveAllTo(deck);

        deck.Sort(0);
    }
    public override void LoadSaveData(DeckSaveData data, Army owner)
    {
        parent = owner;
        deck.SetOwnership(parent);

        base.LoadSaveData(data, owner);
    }
}

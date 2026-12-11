
using System.Collections.Generic;
using UnityEngine;

public class ZoneViewer : MonoBehaviour
{
    public Zone LastZone { get; private set; }
    public CardViewer prefab;
    public Transform handle;

    [SerializeField] protected List<CardViewer> children = new();

    protected virtual void Awake()
    {
        if (handle == null) handle = transform;

        AssignLoadedChildren();

        PlayerHandZone.OnCardPlayed += ReloadLastZone;
        CardHandler.OnDeckUpdated += ReloadLastZone;
        TurnManager.OnEventTrigger += ReloadLastZone;
    }

    protected virtual void OnDestroy()
    {
        PlayerHandZone.OnCardPlayed -= ReloadLastZone;
        CardHandler.OnDeckUpdated -= ReloadLastZone;
        TurnManager.OnEventTrigger -= ReloadLastZone;
    }

    public void AssignLoadedChildren()
    {
        children = new(GetComponentsInChildren<CardViewer>(true));

        foreach (var viewer in children)
        {
            viewer.parent = this;
            OnViewerCreated(viewer);
        }
    }

    protected virtual void OnViewerCreated(CardViewer viewer) { }

    public void ReloadLastZone() => LoadZone(LastZone);
    public void ReloadLastZone(string _) => ReloadLastZone();
    public void ReloadLastZone(Card _) => ReloadLastZone();
    public void ReloadLastZone(CardViewer _) => ReloadLastZone();
    public void ReloadLastZone(CardHandler _) => ReloadLastZone();

    public virtual void LoadZone(Zone zone)
    {
        if (zone == null) return;

        Card[] cards = zone.Copy();

        while (children.Count < cards.Length)
        {
            CardViewer viewer = Instantiate(prefab, handle);
            viewer.parent = this;
            children.Add(viewer);
            OnViewerCreated(viewer);
        }

        for (int i = 0; i < children.Count; i++)
        {
            CardViewer viewer = children[i];

            if (i >= cards.Length)
            {
                viewer.Hide();
                continue;
            }

            if (viewer.lastInput != cards[i])
                viewer.LoadCard(cards[i]);

            else if (!viewer.gameObject.activeSelf)
                viewer.Display();
        }

        LastZone = zone;
    }

    public void LoadButtonAtIndex(int index, Card card)
    {
        if (index < 0 || index >= children.Count) return;

        children[index].LoadCard(card);
    }

    public void HideAllChildren()
    {
        foreach (var viewer in children)
            viewer.Hide();
    }
}

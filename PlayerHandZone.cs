
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class PlayerHandZone : ZoneViewer
{
    public DeckManager Player => GameManager.Player.deck;

    public static UnityAction<CardViewer> OnCardPlayed;
    public static UnityAction<CardViewer> OnSelectionChanged;

    private static CardViewer nextCard;
    public static CardViewer NextCard
    {
        get => nextCard;
        private set
        {
            if (nextCard == value) return;
            nextCard = value;
            OnSelectionChanged?.Invoke(value);
        }
    }

    [Header("Hand Layout")]
    public float cardSpacing = 150f;
    public float maxHandWidth = 1000f;
    public float layoutHeight = 0f;

    [Header("Hover Animation")]
    public float handLift = 80f;
    public float cardLift = 30f;
    public float selectedLift = 60f;
    public float raiseThreshold = 300f;
    public float lowerThreshold = 450f;  
    private bool handRaised; 
    public float handLiftSpeed = 5f;
    private float currentHandLift;

    private readonly List<PlayerHandCardViewer> orderedCards = new();
    private PlayerHandCardViewer draggedCard; 

    private void OnEnable()
    {
        GlobalInputManager.OnButtonEnter += HandleInput;
        TurnManager.OnEventTrigger += Cancel;

        if (Player)
            LoadZone(Player.hand);
    } 
    private void OnDisable()
    {
        GlobalInputManager.OnButtonEnter -= HandleInput;
        TurnManager.OnEventTrigger -= Cancel;
        ClearSelectedCard();
    } 
    private void HandleInput(string input)
    {
        if (input != "cancel" || NextCard == null) return;

        ClearSelectedCard();
        AssignDesiredPositions();
    }

    private void Update()
    {
        Cancel();

        float mouseY = Input.mousePosition.y;

        handRaised = handRaised
            ? mouseY < lowerThreshold
            : mouseY < raiseThreshold;

        float targetLift = handRaised ? handLift : 0f;

        currentHandLift = Mathf.Lerp(
            currentHandLift,
            targetLift,
            Time.unscaledDeltaTime * handLiftSpeed
        );

        AssignDesiredPositions();

        if (draggedCard != null)
            SortCardsByPosition();
    } 
    public void Cancel(object _ = null)
    {
        if (nextCard && TurnManager.IsTurn(GameManager.Player) == false)
            ClearSelectedCard();
    }

    protected override void OnViewerCreated(CardViewer viewer)
    {
        viewer.onButtonPressed = PreparCardTargets;
    }

    public override void LoadZone(Zone zone)
    {
        base.LoadZone(zone);

        if (zone == null) return;

        orderedCards.Clear();

        foreach (var viewer in children)
        {
            if (viewer.gameObject.activeSelf)
                orderedCards.Add((PlayerHandCardViewer)viewer);
        }

        draggedCard = null;
        AssignDesiredPositions();
    }

    public void BeginDragging(PlayerHandCardViewer card)
    {
        draggedCard = card;
    }

    public void EndDragging(PlayerHandCardViewer card)
    {
        if (draggedCard != card) return;

        SortCardsByPosition();
        draggedCard = null;
        AssignDesiredPositions();
    }

    public void SortCardsByPosition()
    {
        if (draggedCard == null) return;

        orderedCards.Remove(draggedCard);

        float x = draggedCard.desiredPosition.x;
        int index = 0;

        while (index < orderedCards.Count &&
               orderedCards[index].desiredPosition.x < x)
            index++;

        orderedCards.Insert(index, draggedCard);
    }

    public void AssignDesiredPositions()
    {
        int count = orderedCards.Count;
        if (count == 0) return;

        float spacing = count > 1
            ? Mathf.Min(cardSpacing, maxHandWidth / (count - 1))
            : 0f;

        float startX = -spacing * (count - 1) * 0.5f;

        for (int i = 0; i < count; i++)
        {
            var card = orderedCards[i];

            if (card == draggedCard) continue;

            float x = startX + i * spacing; 
            float y = layoutHeight + (handRaised ? handLift : 0f);

            if (card.isHovered) y += cardLift;
            if (PlayerHandZone.NextCard == card) y += selectedLift;

            card.desiredPosition = handle.TransformPoint(new Vector3(x, y, 0));

        }
    }

    public void ClearSelectedCard()
    {
        NextCard = null;
    }

    private bool Resolve(object target)
    {
        return NextCard.lastCommand.Resolve(target, GameManager.Player);
    }

    public void PreparCardTargets(CardViewer next)
    {
        if (next == null || !TurnManager.IsTurn(GameManager.Player))
            return;

        PlayerSelection.Cancel();

        if (Player.IsDiscarding)
        {
            if (Player.DiscardRequiredCard(next.lastInput))
            {
                ClearSelectedCard();
                ReloadLastZone();
            }
            return;
        }

        if (GameManager.Player.commandPoints < next.lastCommand.cost)
        {
            BannerArray.PrintReport(
                $"<color=red>Not enough Command Points</color> for card: {next.lastCommand}"
            );
            return;
        }

        NextCard = next;
        AwaitNextSelection();
    }

    public void AwaitNextSelection()
    {
        if (NextCard == null) return;

        CommandCard command = NextCard.lastCommand;

        switch (command.targetType)
        {
            case E_CommandTargetType.TargetActiveUnit:
                PlayerSelection.selectionOverride = SelectHexWalker;
                break;

            case E_CommandTargetType.targetTile:
                PlayerSelection.selectionOverride = SelectHexTile;
                break;

            case E_CommandTargetType.targetBase:
                PlayerSelection.selectionOverride = SelectTeamBase;
                break;

            case E_CommandTargetType.cardInZone:
                ZoneViewerSelector.LoadWindow(Player.GetZone(command.fromZone));
                break;

            case E_CommandTargetType.Owner:
                // immediately commit the action with GameManager.Player as the argument
                if (Resolve(GameManager.Player))
                    UseCard();

                else Cancel();
                    break;
        }
    }

    public void UseCard()
    {
        if (NextCard == null) return;

        CardViewer played = NextCard;

        GameManager.Player.UseCommandPoints(played.lastCommand.cost);
        Player.DiscardCard(played.lastInput);

        ClearSelectedCard();
        PlayerSelection.Cancel();

        ReloadLastZone();
        OnCardPlayed?.Invoke(played);
    }

    private void SelectHexWalker(Selectable selection)
    {
        if (NextCard == null) return;

        if (selection is HexWalker walker && Resolve(walker))
            UseCard();
    }

    private void SelectHexTile(Selectable selection)
    {
        if (NextCard == null) return;

        if (selection is HexTile tile && Resolve(tile))
            UseCard();
    }

    private void SelectTeamBase(Selectable selection)
    {
        if (NextCard == null) return;

        if (selection is TeamBase stronghold && Resolve(stronghold))
            UseCard();
    }
}

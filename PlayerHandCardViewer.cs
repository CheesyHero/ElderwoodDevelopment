using UnityEngine;
using UnityEngine.UI; 
using UnityEngine.EventSystems;

public class PlayerHandCardViewer : CardViewer
{
    [Header("Movement")]
    public Vector3 desiredPosition;
    public float moveSpeed = 12f;
    public float dragThreshold = 20f;
    public float clickTimeLimit = 0.5f;

    [Header("Selection")]
    public Image highlight;

    public bool isDragging { get; private set; }
    public bool isPressed { get; private set; }

    private Vector2 clickStart;
    private float clickStartTime;
    private Vector3 pointerOffset;       

    private PlayerHandZone Hand => (PlayerHandZone)parent;

    public bool isHovered { get; private set; }

    public override void OnPointerEnter(PointerEventData eventData)
    {
        base.OnPointerEnter(eventData);
        isHovered = true;
        Hand.AssignDesiredPositions();
    }

    public override void OnPointerExit(PointerEventData eventData)
    {
        base.OnPointerExit(eventData);
        isHovered = false;
        Hand.AssignDesiredPositions();
    }


    private void OnEnable()
    {
        PlayerHandZone.OnSelectionChanged += UpdateHighlight;
        UpdateHighlight(PlayerHandZone.NextCard);
        desiredPosition = transform.position;
    }

    private void OnDisable()
    {
        PlayerHandZone.OnSelectionChanged -= UpdateHighlight;

        highlight.enabled = false;
        isPressed = false;
        isDragging = false;
    }

    private void Update()
    {
        if (isPressed)
        {
            Vector2 mouse = Input.mousePosition;

            if (!isDragging &&
                Vector2.Distance(clickStart, mouse) >= dragThreshold)
            {
                isDragging = true;
                Hand.BeginDragging(this);
                TooltipManager.CloseTooltip();
            }

            if (isDragging)
                desiredPosition = (Vector3)mouse + pointerOffset;
        }

        transform.position = Vector3.Lerp(
            transform.position,
            desiredPosition,
            Mathf.Clamp01(Time.unscaledDeltaTime * moveSpeed)
        );
    }

    public void OnPointerDown()
    {
        clickStart = Input.mousePosition;
        clickStartTime = Time.unscaledTime;

        pointerOffset = transform.position - Input.mousePosition;

        isPressed = true;
        isDragging = false;
    }

    public void OnPointerUp()
    {
        if (!isPressed) return;

        float heldTime = Time.unscaledTime - clickStartTime;
        float distance = Vector2.Distance(clickStart, Input.mousePosition);

        bool isClick = heldTime <= clickTimeLimit &&
                       distance < dragThreshold;

        bool attemptingPlay = isDragging &&
            Input.mousePosition.y > Screen.height / 3f;

        isPressed = false;

        if (isDragging)
        {
            isDragging = false;
            Hand.EndDragging(this);
        }

        if (isClick || attemptingPlay)
            BUTTON_Press();
    }  
    private void UpdateHighlight(CardViewer selected)
    {
        highlight.enabled = selected == this;

        if (selected == this)
            transform.SetAsLastSibling();

        if(Hand) Hand.AssignDesiredPositions();
    }

}

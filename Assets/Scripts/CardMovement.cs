using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CardMovement : MonoBehaviour, IDragHandler, IPointerDownHandler, IPointerEnterHandler, IPointerExitHandler
{
    private RectTransform rectTransform;
    private Canvas canvas;
    private RectTransform canvasRectTransform;
    private Vector3 originalScale;
    private Vector3 restingScale;
    private int currentState = 0;
    private Quaternion originalRotation;
    private Vector3 originalPosition;
    private GridManager gridManager;


    [SerializeField] private float selectScale = 1.1f;
    [SerializeField] private Vector2 cardPlay;
    [SerializeField] private Vector3 playPosition;
    [SerializeField] private GameObject glowEffect;
    [SerializeField] private float lerpFactor = 0.1f;
    [SerializeField] private GameObject playArrow;
    [SerializeField] private int cardPlayDivider = 4;
    [SerializeField] private float cardPlayMultiplier = 1f;
    [SerializeField] private bool needUpdateCardPlayPosition = false;
    [SerializeField] private int playPositionYDivider = 2;
    [SerializeField] private float playPositionYMultiplier = 1f;
    [SerializeField] private int playPositionXDivider = 4;
    [SerializeField] private float playPositionXMultiplier = 1f;
    [SerializeField] private bool needUpdatePlayPosition = false;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();

        if(canvas !=null)
        {
            canvasRectTransform = canvas.GetComponent<RectTransform>();
        }
        originalScale = rectTransform.localScale;
        restingScale = originalScale;
        originalPosition = rectTransform.localPosition;
        originalRotation = rectTransform.localRotation;

        UpdateCardPlayPosition();
        UpdatePlayPosition();
        gridManager = FindAnyObjectByType<GridManager>();
    }

    void Update()
    {
        if(needUpdateCardPlayPosition)
        {
            UpdateCardPlayPosition();
        }
        if(needUpdatePlayPosition)
        {
            UpdatePlayPosition();
        }

        switch (currentState)
        {
            case 1:
                HandleHoverState();
                break;
            case 2:
                HandleDragState();
                if (!Input.GetMouseButton(0)) //Check if mouse button is released
                {
                    TransitionToState0();
                }
                
                break;
            case 3:
                HandlePlayState();
                break;
        }
    }

    private void TransitionToState0()
    {
        currentState = 0;
        rectTransform.localScale = originalScale; //Reset scale
        rectTransform.localPosition = originalPosition; //Reset position
        rectTransform.localRotation = originalRotation; //Reset rotation
        if (glowEffect != null)
            glowEffect.SetActive(false); //Disable glow effect
        if (playArrow != null)
            playArrow.SetActive(false); //Disable playArrow
    }

    public void SetRestingScale(Vector3 scale)
    {
        restingScale = scale;
        if (currentState == 0)
            originalScale = scale;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if(currentState == 0)
        {
            originalScale = restingScale;
            originalPosition = rectTransform.localPosition;
            originalRotation = rectTransform.localRotation;

            currentState = 1;
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (currentState == 1)
        {
            TransitionToState0();
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if(currentState == 1)
        {
            currentState = 2;
        }
    }
    //rectTransform.localPosition = Vector3.Lerp(rectTransform.position, playPosition, lerpFactor);
    public void OnDrag(PointerEventData eventData)
    {
        if (currentState == 2)
        {
           if(Input.mousePosition.y > cardPlay.y)
            {
                currentState = 3;
                if (playArrow != null)
                    playArrow.SetActive(true);
                rectTransform.localPosition = Vector3.Lerp(rectTransform.position, playPosition, lerpFactor);
            }
        }
    }

    private void HandleHoverState()
    {
        if (glowEffect != null)
            glowEffect.SetActive(true);
        rectTransform.localScale = originalScale * selectScale;
    }

    private void HandleDragState()
    {
        //Set the card's rotation to zero
        rectTransform.localRotation = Quaternion.identity;
        rectTransform.position = Vector3.Lerp(rectTransform.position, Input.mousePosition, lerpFactor);
    }

    private void HandlePlayState()
    {
        rectTransform.localPosition = playPosition;
        rectTransform.localRotation = Quaternion.identity;

        if (!Input.GetMouseButton(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit2D hit = Physics2D.Raycast(ray.origin, ray.direction);

            if(hit.collider != null && hit.collider.GetComponent<GridCell>())
            {
                GridCell cell = hit.collider.GetComponent<GridCell>();
                Vector2 targetPos = cell.gridIndex;
                Debug.Log($"Target Pos is" + targetPos);
                if (gridManager.AddObjectToGrid(GetComponent<CardDisplay>().cardData.spellPrefab, targetPos,GetComponent<CardDisplay>().cardData))
                {
                    TutorialManager tutorialManager = FindAnyObjectByType<TutorialManager>();

                    if (tutorialManager != null)
                    {
                        tutorialManager.NotifyCardDropped();
                    }
                    else
                    {
                        Debug.LogWarning("CardMovement could not find TutorialManager.");
                    }
                    DrawPileManager drawPileManager = FindAnyObjectByType<DrawPileManager>();
                    HandManager handManager = FindAnyObjectByType<HandManager>();
                    DiscardManager discardManager = FindAnyObjectByType<DiscardManager>();
                    BattleManager battleManager = FindAnyObjectByType<BattleManager>();
                    discardManager.AddToDiscard(GetComponent<CardDisplay>().cardData);
                    handManager.cardsInHand.Remove(gameObject);
                    foreach (GameObject card in handManager.cardsInHand)
                    {
                        card.GetComponent<CardDisplay>().UpdateCardDisplay();
                    }
                    handManager.UpdateHandVisuals();
                    //Draw a new card when old card is drawn, and lock the hand so no cards can be played until the cooldown is over
                    drawPileManager.DrawCard(handManager);
                    handManager.LockHand();
                    Debug.Log("Spawned spell");
                    Destroy(gameObject);
                   
                }
                else
                {
                    Debug.Log($"Couldn't spawn item");
                }
            }
            TransitionToState0();
        }


        if (Input.mousePosition.y < cardPlay.y)
        {
            currentState = 2;
                if (playArrow != null)
                    playArrow.SetActive(false);
        }
    }

    private void UpdateCardPlayPosition()
    {
        if(cardPlayDivider!=0 && canvasRectTransform!=null)
        {
            float segment = cardPlayMultiplier / cardPlayDivider;
            cardPlay.y = canvasRectTransform.rect.height * segment;
        }
    }

    private void UpdatePlayPosition()
    {
        if(canvasRectTransform!=null && playPositionYDivider!=0 && playPositionXDivider!=0)
        {
            float segmentX = playPositionXMultiplier / playPositionXDivider;
            float segmentY = playPositionYMultiplier / playPositionYDivider;

            playPosition.x = canvasRectTransform.rect.width * segmentX;
            playPosition.y = canvasRectTransform.rect.height * segmentY;
        }
    }

}

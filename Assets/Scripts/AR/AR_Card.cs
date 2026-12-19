using UnityEngine;

public class AR_Card : MonoBehaviour
{
    /// <summary>
    /// Assigned in Inspector - Must match up with index of HandManager.cardsOnTable
    /// </summary>
    public int cardNumber;
    int spriteIndex;

    [Header("References")]
    Card cardReference;
    SpriteRenderer spriteRenderer;
    CardImages images;


    private void Awake()
    {
        SetUpComponents();
    }
    private void OnEnable()
    {
        SetUpComponents();

    }
    // TO DO: Remove logic from Update and do on event
    private void Update()
    {
        // Skip if card is not active in scene
        /*if (cardReference == null || !cardReference.enabled)
            return;*/

        // If face down assign sprite and skip calculation
        if (cardReference == null || !cardReference.enabled || cardReference.faceDown)
        {
            spriteRenderer.sprite = images.faceDownSprite;
            return;
        }

        // Update what card it should display
        spriteIndex = (cardReference.Value - 2) + (13 * cardReference.Suit);

        // Assign correct sprite
        if (spriteRenderer.sprite != images.cardSprites[spriteIndex])
            spriteRenderer.sprite = images.cardSprites[spriteIndex];
    }
    public void SetUpComponents()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        images = FindFirstObjectByType<CardImages>();
        cardReference = HandManager.Instance.cardsOnTable[cardNumber];
    }
}

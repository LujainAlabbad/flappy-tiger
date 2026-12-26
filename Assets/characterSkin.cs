using UnityEngine;

// PHASE 2: put this on the tiger (player) in the game scene.
// It swaps the sprite to whichever character was picked in the shop.
public class characterSkin : MonoBehaviour
{
    // Same order as characterNames in MainMenu: 0 = Tiger, 1 = Cat, 2 = Elephant
    public Sprite[] characterSprites;
    public SpriteRenderer spriteRenderer;

    void Awake()
    {
        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
        if (characterSprites == null || characterSprites.Length == 0) return;

        int sel = Mathf.Clamp(GameSettings.selectedCharacter, 0, characterSprites.Length - 1);
        spriteRenderer.sprite = characterSprites[sel];
    }
}
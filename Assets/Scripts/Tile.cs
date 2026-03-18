using UnityEngine;

public class Tile : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    public BrushType currentColor = BrushType.None;

    [Header("Sprites")]
    public Sprite blueSprite;
    public Sprite greenSprite;
    public Sprite pinkSprite;
    public Sprite yellowSprite;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        // Nếu prefab template có set sẵn currentColor thì tự hiển thị
        if (currentColor != BrushType.None)
        {
            // Chỉ hiển thị sprite thôi, KHÔNG gọi CheckWin ở giai đoạn Awake
            SetSprite(currentColor);
        }
    }

    private void SetSprite(BrushType type)
    {
        switch (type)
        {
            case BrushType.Blue: spriteRenderer.sprite = blueSprite; break;
            case BrushType.Green: spriteRenderer.sprite = greenSprite; break;
            case BrushType.Pink: spriteRenderer.sprite = pinkSprite; break;
            case BrushType.Yellow: spriteRenderer.sprite = yellowSprite; break;
            case BrushType.None: spriteRenderer.sprite = null; break;
        }
    }

    public void Paint(BrushType type)
    {
        currentColor = type;
        SetSprite(type);
    }
}

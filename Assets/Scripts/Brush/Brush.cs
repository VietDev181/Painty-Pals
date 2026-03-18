using UnityEngine;

public enum BrushType { None, Blue, Green, Pink, Yellow }

public class Brush : MonoBehaviour
{
    public BrushType brushType;
    [Header("VFX Settings")]
    public GameObject brushVFX;   // Prefab hiệu ứng khi tô

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Tile tile = collision.GetComponent<Tile>();
        if (tile != null)
        {
            // Play âm thanh
            AudioManager.instance.PlayBrushSFX();

            // Gọi Paint
            tile.Paint(brushType);

            // Spawn VFX tại vị trí tile
            if (brushVFX != null)
            {
                GameObject vfx = Instantiate(brushVFX, tile.transform.position, Quaternion.identity);
                Destroy(vfx, 1.5f); // xóa sau 1.5s để tránh rác
            }
        }
    }
}

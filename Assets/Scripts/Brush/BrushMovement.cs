using UnityEngine;

public class BrushMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public Vector3 direction = Vector3.right;
    public float maxDistance = 10f; // khoảng cách tối đa brush có thể di chuyển
    
    private bool isMoving = false;
    private Vector3 startPosition; // vị trí ban đầu
    private float distanceTraveled = 0f; // quãng đường đã đi

    void Start()
    {
        startPosition = transform.position; // lưu vị trí ban đầu
    }

    void Update()
    {
        if (isMoving)
        {
            // Di chuyển brush
            float moveDistance = moveSpeed * Time.deltaTime;
            transform.position += direction * moveDistance;
            distanceTraveled += moveDistance;

            // Kiểm tra nếu đã đi hết quãng đường
            if (distanceTraveled >= maxDistance)
            {
                ResetBrush();
            }
        }
    }

    private void OnMouseDown()
    {
        if (!isMoving) // chỉ cho phép click khi brush không di chuyển
        {
            isMoving = true;
            distanceTraveled = 0f;
        }
    }

    private void ResetBrush()
    {
        isMoving = false;
        transform.position = startPosition; // quay về vị trí ban đầu
        distanceTraveled = 0f;

        // ✅ Kiểm tra win khi brush đã quay về
        TilemapComparer comparer = FindObjectOfType<TilemapComparer>();
        if (comparer != null)
        {
            comparer.CheckWin();
        }

        GameManager.instance.UseRoll();
    }


    // Hàm này để reset thủ công nếu cần
    public void ManualReset()
    {
        ResetBrush();
    }
}
using UnityEngine;

public class TilemapComparer : MonoBehaviour
{
    public Transform templateParent;
    public Transform playerParent;

    private Tile[] templateTiles;
    private Tile[] playerTiles;

    public void Init()
    {
        if (templateParent == null)
            templateParent = transform.Find("Template");

        if (playerParent == null)
            playerParent = transform.Find("Player");

        Debug.Log($"TemplateParent: {templateParent}, PlayerParent: {playerParent}");

        templateTiles = templateParent?.GetComponentsInChildren<Tile>();
        playerTiles = playerParent?.GetComponentsInChildren<Tile>();

        Debug.Log($"Template Tiles: {templateTiles?.Length}, Player Tiles: {playerTiles?.Length}");
    }




    public void CheckWin()
    {
        if (templateTiles == null || playerTiles == null) return;

        if (templateTiles.Length != playerTiles.Length)
        {
            Debug.Log("Sai cấu trúc map!");
            return;
        }

        for (int i = 0; i < templateTiles.Length; i++)
        {
            if (templateTiles[i].currentColor != playerTiles[i].currentColor)
            {
                Debug.Log($"Sai màu tại ô {i}");
                return;
            }
        }

        Debug.Log("Thắng rồi!");
        GameManager.instance.WinGame();
    }
}

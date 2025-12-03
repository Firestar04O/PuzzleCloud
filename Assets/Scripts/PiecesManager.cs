using UnityEngine;

public class PiecesManager : MonoBehaviour
{
    [Header("Spawner Area")]
    public Vector2 minSpawnPos;
    public Vector2 maxSpawnPos;

    [Header("Piezas")]
    public GameObject piecePrefab;
    public Sprite[] pieceSprites;
    public Transform[] correctSlots;
    public int totalPieces;

    void Start()
    {
        SpawnPieces();
    }

    public void SpawnPieces()
    {
        for (int i = 0; i < totalPieces; i++)
        {
            Vector2 randomPos = new Vector2(
                Random.Range(minSpawnPos.x, maxSpawnPos.x),
                Random.Range(minSpawnPos.y, maxSpawnPos.y)
            );

            GameObject piece = Instantiate(piecePrefab, randomPos, Quaternion.identity);

            piece.transform.localScale = Vector3.one * 0.6f;

            PuzzlePiece puzzlePiece = piece.GetComponent<PuzzlePiece>();
            puzzlePiece.pieceID = i;
            puzzlePiece.correctPosition = correctSlots[i].position;

            SpriteRenderer sr = piece.GetComponent<SpriteRenderer>();
            sr.sprite = pieceSprites[i];

            piece.transform.Rotate(Vector3.forward * Random.Range(0, 4) * 90f);
        }
    }
}

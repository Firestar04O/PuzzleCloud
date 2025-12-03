using UnityEngine;

public class PuzzlePiece : MonoBehaviour
{
    [HideInInspector] public int pieceID;
    [HideInInspector] public Vector3 correctPosition;

    private Vector3 startPosition;
    private bool isDragging = false;
    private Camera cam;

    [Header("Snapping")]
    public float snapDistance = 0.5f;
    public float rotationTolerance = 10f;

    void Start()
    {
        cam = Camera.main;
        startPosition = transform.position;
    }

    void Update()
    {
        if (isDragging)
        {
            Vector2 mousePos = cam.ScreenToWorldPoint(Input.mousePosition);
            transform.position = mousePos;

            if (Input.GetKeyDown(KeyCode.R))
            {
                transform.Rotate(Vector3.forward * 90f);
            }
        }
    }

    private void OnMouseDown()
    {
        isDragging = true;
    }

    private void OnMouseUp()
    {
        isDragging = false;
        bool positionOK = Vector3.Distance(transform.position, correctPosition) <= snapDistance;

        float zRotation = Mathf.Abs(transform.eulerAngles.z % 360f);
        bool rotationOK = Mathf.Abs(zRotation - 0f) <= rotationTolerance;

        if (positionOK && rotationOK)
        {
            transform.position = correctPosition;
            transform.rotation = Quaternion.identity;
            GetComponent<Collider2D>().enabled = false;

            GameManager.Instance.PiecePlaced();
        }
        else
        {
            transform.position = startPosition;
        }
    }
}
using UnityEngine;
using UnityEngine.SceneManagement;

public class Tetromino : MonoBehaviour
{
    [SerializeField] private float baseFallTime = 1f; // базова€ скорость падени€
    private float previousTime;
    private Vector3 rotationPoint;
    public Spawner spawner;

    private bool isPlaced = false;

    void Start()
    {
        Debug.Log($"“етрамино {name} сознано на {transform.position}");

        if (spawner == null)
            spawner = FindObjectOfType<Spawner>();
    }

    void Update()
    {
        if (isPlaced) return;

        HandleInput();
        HandleFalling();
    }

    void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.LeftArrow))
            TryMove(Vector3.left);
        else if (Input.GetKeyDown(KeyCode.RightArrow))
            TryMove(Vector3.right);
        else if (Input.GetKeyDown(KeyCode.UpArrow))
            Rotate();
        else if (Input.GetKeyDown(KeyCode.DownArrow))
            TryMove(Vector3.down);
    }

    void TryMove(Vector3 direction)
    {
        transform.position += direction;
        if (!IsValidPosition())
            transform.position -= direction;
    }

    void Rotate()
    {
        transform.RotateAround(transform.TransformPoint(rotationPoint), Vector3.forward, 90);
        if (!IsValidPosition())
            transform.RotateAround(transform.TransformPoint(rotationPoint), Vector3.forward, -90);
    }

    void HandleFalling()
    {
        float levelMultiplier = 1f;

        if (Score.Instance != null)
        {
            // ”скорение от уровн€
            levelMultiplier = Mathf.Clamp(
                1f - (Score.Instance.CurrentLevel - 1) * 0.1f,
                0.1f,
                1f
            );
        }

        float currentFallTime = baseFallTime * levelMultiplier;

        if (Time.time - previousTime >
            (Input.GetKey(KeyCode.DownArrow) ? currentFallTime / 10f : currentFallTime))
        {
            transform.position += Vector3.down;

            if (!IsValidPosition())
            {
                transform.position -= Vector3.down;
                PlaceTetromino();
            }

            previousTime = Time.time;
        }
    }

    void PlaceTetromino()
    {
        if (isPlaced) return;
        isPlaced = true;

        foreach (Transform child in transform)
        {
            Vector2Int cell = GameField.WorldToCell(child.position);

            // если хот€ бы один блок быше игрового пол€ то game over
            if (cell.y >= GameField.height)
            {
                GameManager.Instance.GameOver();
                return;
            }

            if (cell.y < GameField.height)
            {
                GameField.grid[cell.x, cell.y] = child;
            }
        }

        int linesCleared = GameField.CheckAndDeleteFullLines();
        Score.Instance?.AddScore(linesCleared);

        // не спавним если game over
        if (!GameManager.Instance.IsGameOver && spawner != null)
        {
            spawner.SpawnNext();
        }
    }

    public bool IsValidPosition()
    {
        foreach (Transform child in transform)
        {
            Vector2Int cell = GameField.WorldToCell(child.position);

            //„ек границ
            if (!GameField.InsideBorder(cell))
            {
                return false;
            }

            //ѕроверка зан€тости клетки (игнорируем блоки этого же тетромино)
            if (cell.y < GameField.height)
            {
                if (GameField.grid[cell.x, cell.y] != null &&
                    GameField.grid[cell.x, cell.y].parent != transform)
                {
                    return false;
                }
            }
        }
        return true;
    }
}
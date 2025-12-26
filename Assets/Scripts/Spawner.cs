using UnityEngine;
using System.Collections;

public class Spawner : MonoBehaviour
{
    public GameObject[] tetrominoes;
    private GameObject[] validPrefabs;

    //Спавним в центе на верхней границе
    private Vector2Int spawnCell = new Vector2Int(4, 20); //Центр: x=4, y=20 (выше чем игровое поле)

    void Start()
    {

        //Тут проверка, что префабы назначил(пусть будет)
        if (tetrominoes == null || tetrominoes.Length == 0)
        {
            Debug.LogError("Префабы не назначены");
            return;
        }

        validPrefabs = System.Array.FindAll(tetrominoes, t => t != null && t.GetComponent<Tetromino>() != null);

        if (validPrefabs == null || validPrefabs.Length == 0)
        {
            Debug.LogError("Нет валидных префабов");
            HandleGameOver();
            return;
        }

    }

    public void SpawnNext()
    {
        int idx = Random.Range(0, validPrefabs.Length);
        Vector2 spawnPos = GameField.CellToWorld(spawnCell);

        Debug.Log($"Позиция спавна: {spawnPos} (клетка: {spawnCell})");

        GameObject newTetromino = Instantiate(validPrefabs[idx], spawnPos, Quaternion.identity);
        Tetromino tetromino = newTetromino.GetComponent<Tetromino>();
        tetromino.spawner = this;

        //Немедленная проверка позиции
        StartCoroutine(CheckSpawnValidity(tetromino, newTetromino));
    }

    IEnumerator CheckSpawnValidity(Tetromino tetromino, GameObject tetrominoObject)
    {
        yield return new WaitForEndOfFrame(); //Ожидание один кадр для инициализации

        bool isValid = tetromino.IsValidPosition();
        Debug.Log($"Проверка спавн позиции: {isValid}");

        if (!isValid)
        {
            Debug.LogError($"Нельзя заспавнить на {spawnCell}!");

            Destroy(tetrominoObject);
            HandleGameOver();
        }
        else
        {
            Debug.Log("Успешный спавн");
        }
    }

    private void HandleGameOver()
    {
        GameManager.Instance.GameOver();
    }
}
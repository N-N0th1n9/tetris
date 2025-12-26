using System;
using UnityEngine;

public class GameField : MonoBehaviour
{
    public static int width = 10;
    public static int height = 20;
    //Сместил сетку, потому что координаты считаются от центра экрана, а сетка от левого нижнего угла.
    //Тем самым я перенес этот угол вниз. В то время как вернхний правый угол встал на 5 10
    public static Vector2 gridOffset = new Vector2(-5f, -10f);

    // Основная сетка поля
    // grid[x, y] хранит Transform блока, который уже улегся
    public static Transform[,] grid = new Transform[width, height];

    //Статический метод, потому что этот метд вызывается из другого класса(Spawner) и ему нужен конкретный экзампляр GameField
    public static void ClearGrid()
    {
        grid = new Transform[width, height]; //Перезатираем сетку

        //Ресетаем территорию
        Tetromino[] tetrominoes = GameObject.FindObjectsOfType<Tetromino>();
        foreach (Tetromino tetromino in tetrominoes)
        {
            DestroyImmediate(tetromino.gameObject);
            //DestroyImmediate тут для неменделенной очистки
            //Destroy удаляет в конце фрейма, после Update(), но перед рендерингом
        }
             
        Debug.Log("Поле очищено");
    }

    // Проверка находится ли клетка внутри поля
    // y сверху не ограничиваем это важно для спавна
    public static bool InsideBorder(Vector2Int cell)
    {
        return cell.x >= 0 &&
               cell.x < width &&
               cell.y >= 0; // ограничение сверху убрано
    }

    //Тут переводится мировая позиция в номер клетки
    public static Vector2Int WorldToCell(Vector2 worldPos)
    {
        Vector2 localPos = worldPos - gridOffset;
        int x = Mathf.RoundToInt(localPos.x - 0.5f); //вычитаем 0.5 чтобы быть ровно в центре клетки (она ведь x+0.5 y+0.5)
        int y = Mathf.RoundToInt(localPos.y - 0.5f);
        return new Vector2Int(x, y);
    }

    //Обратная верхней
    public static Vector2 CellToWorld(Vector2Int cell)
    {
        return gridOffset + new Vector2(cell.x + 0.5f, cell.y + 0.5f);
    }

    public static bool IsLineFull(int y)
    {
        for (int x = 0; x < width; x++)
        {
            if (grid[x, y] == null)
                return false;
        }
        return true;
    }

    public static void DeleteLine(int y)
    {
        for (int x = 0; x < width; x++)
        {
            if (grid[x, y] != null)
            {
                Destroy(grid[x, y].gameObject);
                grid[x, y] = null;
            }
        }
    }

    // Сдвигаю все линии выше вниз  
    public static void MoveAllLinesDownAbove(int fromY)
    {
        for (int y = fromY; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                if (grid[x, y] != null)
                {
                    grid[x, y - 1] = grid[x, y];
                    grid[x, y] = null;
                    grid[x, y - 1].position += Vector3.down;
                }
            }
        }
    }

    // Проверяю всё поле и чистим заполненные линии
    public static int CheckAndDeleteFullLines()
    {
        int linesDeleted = 0;
        for (int y = 0; y < height; y++)
        {
            if (IsLineFull(y))
            {
                DeleteLine(y);
                MoveAllLinesDownAbove(y + 1);
                y--; // проверяю эту же линию снова
                linesDeleted++;
            }
        }
        return linesDeleted;
    }

    // отрисовка сетки
    void OnDrawGizmos()
    {
        Gizmos.color = Color.gray;

        for (int x = 0; x <= width; x++)
            Gizmos.DrawLine(new Vector2(x, 0) + gridOffset, new Vector2(x, height) + gridOffset);

        for (int y = 0; y <= height; y++)
            Gizmos.DrawLine(new Vector2(0, y) + gridOffset, new Vector2(width, y) + gridOffset);
    }
}


//MonoBehaviour позволяет подключать скрипт к обьекту(GameObject) 

//Vector2 - статическая тотчка на плоскости

//Transform хранит позицию, поворот и масштраб

//IEnumerator — это интерфейс в C# для перебора элементов коллекции с помощью методов MoveNext() и Current().
//Он позволяет последовательно получать доступ к элементам коллекции и является основой для работы цикла foreach

//Awake() — это метод, используемый в движке для инициализации скрипта до первого вызова метода Start()
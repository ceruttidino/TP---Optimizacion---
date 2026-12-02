using System.Collections.Generic;
using UnityEngine;

public class SeparationSystem : IUpdatable
{
    private const float PushStrength = 8f;
    private const float CellSize = 1f;                

    private IReadOnlyList<Enemy> enemies;

    private Rect area;                                 
    private int columns;
    private int rows;
    private List<Enemy>[] cells;                        
    private float biggestRadius;                       

    public SeparationSystem(IReadOnlyList<Enemy> enemies, Rect visibleArea, float margin)
    {
        this.enemies = enemies;

        area = new Rect(visibleArea.xMin - margin, visibleArea.yMin - margin,
                        visibleArea.width + margin * 2f, visibleArea.height + margin * 2f);

        columns = Mathf.CeilToInt(area.width / CellSize);
        rows = Mathf.CeilToInt(area.height / CellSize);

        cells = new List<Enemy>[columns * rows];
        for (int i = 0; i < cells.Length; i++)
            cells[i] = new List<Enemy>(8);
    }

    public void Tick(float deltaTime)
    {
        FillGrid();                                    

        for (int i = 0; i < enemies.Count; i++)         
        {
            Enemy enemy = enemies[i];
            if (!enemy.IsAlive) continue;
            PushAwayFromNeighbours(enemy, deltaTime);
        }
    }

    private void FillGrid()
    {
        for (int i = 0; i < cells.Length; i++)
            cells[i].Clear();

        biggestRadius = 0f;
        for (int i = 0; i < enemies.Count; i++)
        {
            Enemy enemy = enemies[i];
            if (!enemy.IsAlive) continue;

            cells[CellIndex(Column(enemy.Position.x), Row(enemy.Position.y))].Add(enemy);

            if (enemy.Radius > biggestRadius)
                biggestRadius = enemy.Radius;
        }
    }

    private void PushAwayFromNeighbours(Enemy enemy, float deltaTime)
    {
        int range = Mathf.CeilToInt((enemy.Radius + biggestRadius) / CellSize);
        int column = Column(enemy.Position.x);
        int row = Row(enemy.Position.y);
        bool moved = false;

        for (int y = row - range; y <= row + range; y++)
        {
            if (y < 0 || y >= rows) continue;

            for (int x = column - range; x <= column + range; x++)
            {
                if (x < 0 || x >= columns) continue;

                List<Enemy> cell = cells[CellIndex(x, y)];
                for (int j = 0; j < cell.Count; j++)
                {
                    Enemy other = cell[j];
                    if (other == enemy) continue;

                    Vector2 offset = enemy.Position - other.Position;
                    float minDistance = enemy.Radius + other.Radius;
                    float sqrDistance = offset.sqrMagnitude;

                    if (sqrDistance >= minDistance * minDistance) continue;

                    float distance = Mathf.Sqrt(sqrDistance);
                    Vector2 direction;
                    if (distance > 0.0001f)
                        direction = offset / distance;
                    else
                        direction = enemy.GetHashCode() > other.GetHashCode() ? Vector2.up : Vector2.down;

                    float overlap = minDistance - distance;

                    enemy.Position += direction * (overlap * 0.5f * PushStrength * deltaTime);
                    moved = true;
                }
            }
        }

        if (moved)
            enemy.View.transform.position = enemy.Position;
    }

    private int Column(float worldX)
    {
        return Mathf.Clamp((int)((worldX - area.xMin) / CellSize), 0, columns - 1);
    }

    private int Row(float worldY)
    {
        return Mathf.Clamp((int)((worldY - area.yMin) / CellSize), 0, rows - 1);
    }

    private int CellIndex(int x, int y)
    {
        return y * columns + x;
    }
}
using System;
using UnityEngine;

// The board holds candy numbers. It knows nothing about buttons or animation.
internal sealed class SweetSwapBoard
{
    public const int Size = 8;
    public const int CandyKinds = 6;
    public const int Empty = -1;

    private readonly int[,] candies = new int[Size, Size];
    private readonly System.Random random;

    public SweetSwapBoard(System.Random random)
    {
        this.random = random;
    }

    public int CandyAt(int x, int y) => candies[x, y];

    public static bool Contains(Vector2Int cell)
    {
        return cell.x >= 0 && cell.x < Size && cell.y >= 0 && cell.y < Size;
    }

    public static bool AreNeighbors(Vector2Int a, Vector2Int b)
    {
        return Mathf.Abs(a.x - b.x) + Mathf.Abs(a.y - b.y) == 1;
    }

    public void FillPlayableBoard()
    {
        do
        {
            // Build from left to right, starting at the bottom row (y = 0).
            for (int y = 0; y < Size; y++)
            {
                for (int x = 0; x < Size; x++)
                {
                    int candy;
                    do
                    {
                        candy = random.Next(CandyKinds);
                    }
                    while ((x >= 2 && candies[x - 1, y] == candy && candies[x - 2, y] == candy)
                        || (y >= 2 && candies[x, y - 1] == candy && candies[x, y - 2] == candy));

                    candies[x, y] = candy;
                }
            }
        }
        while (!HasLegalMove());
    }

    public void Swap(Vector2Int a, Vector2Int b)
    {
        int first = candies[a.x, a.y];
        candies[a.x, a.y] = candies[b.x, b.y];
        candies[b.x, b.y] = first;
    }

    public int FindMatches(bool[,] matched)
    {
        Array.Clear(matched, 0, matched.Length);

        // Each line of 3 or more contains one or more overlapping triples.
        // Marking cells first makes a cross or T score each candy only once.
        for (int y = 0; y < Size; y++)
        {
            for (int x = 0; x < Size; x++)
            {
                int candy = candies[x, y];
                if (candy == Empty)
                    continue;

                if (x + 2 < Size && candies[x + 1, y] == candy && candies[x + 2, y] == candy)
                    matched[x, y] = matched[x + 1, y] = matched[x + 2, y] = true;

                if (y + 2 < Size && candies[x, y + 1] == candy && candies[x, y + 2] == candy)
                    matched[x, y] = matched[x, y + 1] = matched[x, y + 2] = true;
            }
        }

        int count = 0;
        foreach (bool isMatched in matched)
        {
            if (isMatched)
                count++;
        }

        return count;
    }

    public void ClearMatches(bool[,] matched)
    {
        for (int y = 0; y < Size; y++)
        {
            for (int x = 0; x < Size; x++)
            {
                if (matched[x, y])
                    candies[x, y] = Empty;
            }
        }
    }

    public void DropAndRefill(int[,] sourceRows)
    {
        for (int x = 0; x < Size; x++)
        {
            int nextFreeRow = 0;
            for (int y = 0; y < Size; y++)
            {
                if (candies[x, y] == Empty)
                    continue;

                candies[x, nextFreeRow] = candies[x, y];
                sourceRows[x, nextFreeRow] = y;
                nextFreeRow++;
            }

            // Remaining spaces get new candies. Their animation starts above the board.
            int spawnRow = Size;
            for (int y = nextFreeRow; y < Size; y++)
            {
                candies[x, y] = random.Next(CandyKinds);
                sourceRows[x, y] = spawnRow++;
            }
        }
    }

    public bool HasLegalMove()
    {
        // Check right and up only. That visits every neighboring pair once.
        for (int y = 0; y < Size; y++)
        {
            for (int x = 0; x < Size; x++)
            {
                var cell = new Vector2Int(x, y);
                if (x + 1 < Size && SwapWouldMatch(cell, cell + Vector2Int.right))
                    return true;

                if (y + 1 < Size && SwapWouldMatch(cell, cell + Vector2Int.up))
                    return true;
            }
        }

        return false;
    }

    private bool SwapWouldMatch(Vector2Int a, Vector2Int b)
    {
        if (CandyAt(a.x, a.y) == CandyAt(b.x, b.y))
            return false;

        // On a settled board, any new match must include one of the swapped cells.
        Swap(a, b);
        bool makesMatch = IsInMatch(a) || IsInMatch(b);
        Swap(a, b);
        return makesMatch;
    }

    private bool IsInMatch(Vector2Int cell)
    {
        return CountAlong(cell, Vector2Int.left) + CountAlong(cell, Vector2Int.right) >= 2
            || CountAlong(cell, Vector2Int.down) + CountAlong(cell, Vector2Int.up) >= 2;
    }

    private int CountAlong(Vector2Int cell, Vector2Int direction)
    {
        int candy = CandyAt(cell.x, cell.y);
        int count = 0;
        Vector2Int next = cell + direction;
        while (count < 2 && Contains(next) && CandyAt(next.x, next.y) == candy)
        {
            count++;
            next += direction;
        }

        return count;
    }
}

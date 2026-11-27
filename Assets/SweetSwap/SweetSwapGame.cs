using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;

// Attach this component to one empty GameObject to play.
[DisallowMultipleComponent]
public sealed class SweetSwapGame : MonoBehaviour
{
    private const string Controls = "Click neighbors or swipe to swap";
    private const float SwapSeconds = 0.14f;
    private const float ClearSeconds = 0.14f;
    private const float FallSeconds = 0.25f;

    [SerializeField, Min(1)] private int startingMoves = 15;
    [SerializeField, Min(1)] private int targetScore = 650;
    [SerializeField, Min(1)] private int pointsPerCandy = 10;

    private readonly SweetSwapBoard board = new SweetSwapBoard(new System.Random());
    private readonly bool[,] matched = new bool[SweetSwapBoard.Size, SweetSwapBoard.Size];
    private readonly int[,] sourceRows = new int[SweetSwapBoard.Size, SweetSwapBoard.Size];
    private SweetSwapView view;
    private Vector2Int? selectedCell;
    private int score;
    private int movesLeft;
    private bool resolvingTurn;
    private bool gameOver;

    public bool CanUseBoard => isActiveAndEnabled && view != null && !resolvingTurn && !gameOver;

    private void Start()
    {
        var artwork = Resources.Load<Texture2D>("SweetSwapCandyAtlas");
        if (artwork == null)
        {
            Debug.LogError("Sweet Swap needs SweetSwapCandyAtlas.png in a Resources folder.", this);
            return;
        }

        if (FindFirstObjectByType<EventSystem>() == null)
        {
            new GameObject("Sweet Swap EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule))
                .transform.SetParent(transform, false);
        }

        view = new SweetSwapView(this, artwork);
        Restart();
    }

    private void OnEnable()
    {
        if (view != null)
            Restart();
    }

    private void LateUpdate()
    {
        view?.FitToScreen();
    }

    private void OnDestroy()
    {
        view?.ReleaseSprites();
    }

    public void Restart()
    {
        if (!isActiveAndEnabled || view == null)
            return;

        StopAllCoroutines();
        view.Pointer.CancelGesture();
        resolvingTurn = false;
        gameOver = false;
        score = 0;
        movesLeft = startingMoves;
        SetSelection(null);
        board.FillPlayableBoard();
        view.ShowBoard(board);
        view.ShowHud(score, movesLeft, targetScore);
        view.ShowMessage(Controls);
    }

    public void SelectCell(Vector2Int cell)
    {
        if (!CanUseBoard || !SweetSwapBoard.Contains(cell))
            return;

        if (selectedCell == cell)
            SetSelection(null);
        else if (selectedCell.HasValue && SweetSwapBoard.AreNeighbors(selectedCell.Value, cell))
            TrySwap(selectedCell.Value, cell);
        else
            SetSelection(cell);
    }

    public void TrySwap(Vector2Int first, Vector2Int second)
    {
        if (!CanUseBoard || !SweetSwapBoard.Contains(first) || !SweetSwapBoard.Contains(second)
            || !SweetSwapBoard.AreNeighbors(first, second))
            return;

        StartCoroutine(ResolveTurn(first, second));
    }

    private IEnumerator ResolveTurn(Vector2Int first, Vector2Int second)
    {
        resolvingTurn = true;
        SetSelection(null);
        bool sameCandy = board.CandyAt(first.x, first.y) == board.CandyAt(second.x, second.y);
        yield return Animate(SwapSeconds, progress => view.DrawSwap(first, second, progress));
        board.Swap(first, second);
        view.ShowBoard(board);

        int matchCount = board.FindMatches(matched);
        if (sameCandy || matchCount == 0)
        {
            // Take the swap back. Only a successful swap spends a move.
            view.ShowMessage("That swap needs a match of 3 or more");
            yield return Animate(SwapSeconds, progress => view.DrawSwap(first, second, progress));
            board.Swap(first, second);
            view.ShowBoard(board);
            resolvingTurn = false;
            yield break;
        }

        movesLeft--;
        int chain = 1;
        while (matchCount > 0)
        {
            int earned = matchCount * pointsPerCandy;
            score += earned;
            view.ShowHud(score, movesLeft, targetScore);
            view.ShowMessage(chain == 1 ? $"Match!  +{earned}" : $"Cascade {chain}!  +{earned}");

            yield return Animate(ClearSeconds, progress => view.DrawClear(matched, progress));
            board.ClearMatches(matched);
            board.DropAndRefill(sourceRows);
            view.ShowBoard(board);
            yield return Animate(FallSeconds, progress => view.DrawFall(sourceRows, progress));

            // Falling candies can make another match for free. Repeat until the board settles.
            matchCount = board.FindMatches(matched);
            chain++;
        }

        if (score >= targetScore)
        {
            gameOver = true;
            view.ShowMessage("You win! Goal reached.", true);
        }
        else if (movesLeft == 0)
        {
            gameOver = true;
            view.ShowMessage("Out of moves! Give it another try.", true);
        }
        else if (!board.HasLegalMove())
        {
            view.ShowMessage("No moves available. Refreshing the board...");
            yield return new WaitForSecondsRealtime(0.7f);
            board.FillPlayableBoard();
            view.ShowBoard(board);
            view.ShowMessage("Fresh board. Score and moves kept.");
        }

        resolvingTurn = false;
    }

    private void SetSelection(Vector2Int? cell)
    {
        selectedCell = cell;
        view.ShowSelection(cell);
    }

    private static IEnumerator Animate(float seconds, Action<float> draw)
    {
        for (float elapsed = 0; elapsed < seconds; elapsed += Time.unscaledDeltaTime)
        {
            float progress = elapsed / seconds;
            draw(Mathf.SmoothStep(0f, 1f, progress));
            yield return null;
        }

        draw(1f);
    }
}

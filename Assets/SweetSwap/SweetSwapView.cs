using UnityEngine;
using UnityEngine.UI;

// Builds the interface once. During play we reuse the same 64 candy images.
internal sealed class SweetSwapView
{
    public const float CellSize = 64f;
    private const float BoardSize = CellSize * SweetSwapBoard.Size;
    private const float LayoutWidth = 544f;
    private const float LayoutHeight = 768f;

    private static readonly Color32 Background = new Color32(19, 14, 31, 255);
    private static readonly Color32 Panel = new Color32(43, 31, 61, 255);
    private static readonly Color32 Ink = new Color32(34, 24, 51, 255);
    private static readonly Color32 Paper = new Color32(251, 236, 230, 255);
    private static readonly Color32 Peach = new Color32(255, 181, 152, 255);
    private static readonly Color32 Lilac = new Color32(221, 204, 244, 255);
    private static readonly Color32 Mint = new Color32(170, 243, 203, 255);

    private readonly Image[,] pieces = new Image[SweetSwapBoard.Size, SweetSwapBoard.Size];
    private readonly Sprite[] candySprites = new Sprite[SweetSwapBoard.CandyKinds];
    private readonly Sprite roundedSprite;
    private readonly Font font;
    private readonly RectTransform safeArea;
    private readonly RectTransform layout;
    private readonly Image selection;
    private readonly Text scoreLabel;
    private readonly Text movesLabel;
    private readonly Text goalLabel;
    private readonly Text messageLabel;
    private readonly Text restartLabel;
    private Rect lastSafeArea;
    private Vector2Int lastScreenSize;

    public SweetSwapPointer Pointer { get; }

    public SweetSwapView(SweetSwapGame game, Texture2D artwork)
    {
        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        for (int kind = 0; kind < candySprites.Length; kind++)
        {
            int x = kind % 4 * 128;
            int y = 128 - kind / 4 * 128;
            candySprites[kind] = Sprite.Create(artwork, new Rect(x, y, 128, 128),
                new Vector2(0.5f, 0.5f), 100, 0, SpriteMeshType.FullRect);
        }

        // The white tile in the atlas is a reusable 9-sliced rounded rectangle.
        roundedSprite = Sprite.Create(artwork, new Rect(256, 64, 64, 64),
            new Vector2(0.5f, 0.5f), 100, 0, SpriteMeshType.FullRect, new Vector4(16, 16, 16, 16));

        RectTransform canvasRect = MakeRect("Sweet Swap Canvas", game.transform, Vector2.zero, Vector2.zero);
        Canvas canvas = canvasRect.gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasRect.gameObject.AddComponent<GraphicRaycaster>();

        Image backdrop = MakeImage("Background", canvasRect, Vector2.zero, Vector2.zero, Background);
        Stretch(backdrop.rectTransform);
        safeArea = MakeRect("Safe Area", canvasRect, Vector2.zero, Vector2.zero);
        layout = MakeRect("Game Layout", safeArea, Vector2.zero, new Vector2(LayoutWidth, LayoutHeight));

        MakeText("Title", layout, new Vector2(0, 338), new Vector2(BoardSize, 66),
            "Sweet Swap", 52, Paper, FontStyle.Bold);

        scoreLabel = MakeCounter("Score", -175, Panel, Paper);
        goalLabel = MakeCounter("Goal", 0, Panel, Paper);
        movesLabel = MakeCounter("Moves Left", 175, Peach, Ink);

        MakePanel("Board Frame", layout, new Vector2(0, -40), new Vector2(532, 532), Panel);
        Image board = MakePanel("Board", layout, new Vector2(0, -40),
            Vector2.one * BoardSize, Background);
        board.raycastTarget = true;
        Pointer = board.gameObject.AddComponent<SweetSwapPointer>();
        Pointer.Setup(game, board.rectTransform);

        for (int y = 0; y < SweetSwapBoard.Size; y++)
        {
            for (int x = 0; x < SweetSwapBoard.Size; x++)
            {
                Color32 tileColor = (x + y) % 2 == 0
                    ? new Color32(53, 39, 72, 255) : new Color32(45, 33, 65, 255);
                MakePanel("Tile", board.rectTransform, CellPosition(x, y), Vector2.one * 61, tileColor);
            }
        }

        selection = MakePanel("Selection", board.rectTransform, Vector2.zero, Vector2.one * 61, Mint);
        ShowSelection(null);

        RectTransform candyLayer = MakeRect("Candies", board.rectTransform, Vector2.zero, Vector2.one * BoardSize);
        candyLayer.gameObject.AddComponent<RectMask2D>();
        for (int y = 0; y < SweetSwapBoard.Size; y++)
        {
            for (int x = 0; x < SweetSwapBoard.Size; x++)
            {
                pieces[x, y] = MakeImage("Candy", candyLayer, CellPosition(x, y),
                    Vector2.one * 65, Color.white);
            }
        }

        messageLabel = MakeText("Status", layout, new Vector2(0, -322), new Vector2(530, 41),
            "", 22, Lilac);

        Image restart = MakePanel("Restart Button", layout, new Vector2(0, -362), new Vector2(188, 38), Lilac);
        restart.raycastTarget = true;
        Button restartButton = restart.gameObject.AddComponent<Button>();
        restartButton.targetGraphic = restart;
        restartButton.onClick.AddListener(game.Restart);
        restartLabel = MakeText("Button Label", restart.rectTransform, Vector2.zero,
            new Vector2(188, 38), "Restart", 21, Ink, FontStyle.Bold);

        FitToScreen();
    }

    public void FitToScreen()
    {
        var screen = new Vector2Int(Screen.width, Screen.height);
        Rect area = Screen.safeArea;
        if (screen.x <= 0 || screen.y <= 0 || area.width <= 0 || area.height <= 0
            || (screen == lastScreenSize && area == lastSafeArea))
            return;

        lastScreenSize = screen;
        lastSafeArea = area;
        Pointer.CancelGesture();
        safeArea.anchorMin = new Vector2(area.xMin / screen.x, area.yMin / screen.y);
        safeArea.anchorMax = new Vector2(area.xMax / screen.x, area.yMax / screen.y);
        safeArea.offsetMin = safeArea.offsetMax = Vector2.zero;

        float scale = Mathf.Min(area.width / LayoutWidth, area.height / LayoutHeight, 1.75f);
        layout.localScale = new Vector3(scale, scale, 1f);
    }

    public void ShowBoard(SweetSwapBoard board)
    {
        for (int y = 0; y < SweetSwapBoard.Size; y++)
        {
            for (int x = 0; x < SweetSwapBoard.Size; x++)
            {
                int kind = board.CandyAt(x, y);
                Image piece = pieces[x, y];
                piece.enabled = kind != SweetSwapBoard.Empty;
                piece.sprite = piece.enabled ? candySprites[kind] : null;
                piece.rectTransform.anchoredPosition = CellPosition(x, y);
                piece.rectTransform.localScale = Vector3.one;
            }
        }
    }

    public void ShowSelection(Vector2Int? cell)
    {
        selection.enabled = cell.HasValue;
        if (cell.HasValue)
            selection.rectTransform.anchoredPosition = CellPosition(cell.Value.x, cell.Value.y);
    }

    public void ShowHud(int score, int moves, int goal)
    {
        scoreLabel.text = score.ToString();
        movesLabel.text = moves.ToString();
        goalLabel.text = goal.ToString();
    }

    public void ShowMessage(string message, bool finished = false)
    {
        messageLabel.text = message;
        messageLabel.color = finished ? Peach : Lilac;
        messageLabel.fontStyle = finished ? FontStyle.Bold : FontStyle.Normal;
        restartLabel.text = finished ? "Play again" : "Restart";
    }

    public void DrawSwap(Vector2Int a, Vector2Int b, float progress)
    {
        Vector2 first = CellPosition(a.x, a.y);
        Vector2 second = CellPosition(b.x, b.y);
        pieces[a.x, a.y].rectTransform.anchoredPosition = Vector2.Lerp(first, second, progress);
        pieces[b.x, b.y].rectTransform.anchoredPosition = Vector2.Lerp(second, first, progress);
    }

    public void DrawClear(bool[,] matched, float progress)
    {
        for (int y = 0; y < SweetSwapBoard.Size; y++)
        {
            for (int x = 0; x < SweetSwapBoard.Size; x++)
            {
                if (matched[x, y])
                    pieces[x, y].rectTransform.localScale = Vector3.one * (1f - progress);
            }
        }
    }

    public void DrawFall(int[,] sourceRows, float progress)
    {
        for (int y = 0; y < SweetSwapBoard.Size; y++)
        {
            for (int x = 0; x < SweetSwapBoard.Size; x++)
            {
                if (sourceRows[x, y] == y)
                    continue;

                Vector2 start = CellPosition(x, sourceRows[x, y]);
                Vector2 end = CellPosition(x, y);
                pieces[x, y].rectTransform.anchoredPosition = Vector2.Lerp(start, end, progress);
            }
        }
    }

    public void ReleaseSprites()
    {
        foreach (Sprite sprite in candySprites)
            Object.Destroy(sprite);
        Object.Destroy(roundedSprite);
    }

    private Text MakeCounter(string title, float x, Color background, Color foreground)
    {
        RectTransform card = MakePanel(title, layout, new Vector2(x, 267),
            new Vector2(162, 65), background).rectTransform;
        MakeText("Label", card, new Vector2(0, 16), new Vector2(150, 22), title, 17, foreground);
        return MakeText("Value", card, new Vector2(0, -12), new Vector2(150, 37),
            "", 31, foreground, FontStyle.Bold);
    }

    private Image MakePanel(string name, Transform parent, Vector2 position, Vector2 size, Color color)
    {
        Image panel = MakeImage(name, parent, position, size, color);
        panel.sprite = roundedSprite;
        panel.type = Image.Type.Sliced;
        return panel;
    }

    private Text MakeText(string name, Transform parent, Vector2 position, Vector2 size,
        string value, int fontSize, Color color, FontStyle style = FontStyle.Normal)
    {
        Text label = MakeRect(name, parent, position, size).gameObject.AddComponent<Text>();
        label.font = font;
        label.text = value;
        label.fontSize = fontSize;
        label.fontStyle = style;
        label.color = color;
        label.alignment = TextAnchor.MiddleCenter;
        label.raycastTarget = false;
        return label;
    }

    private static Image MakeImage(string name, Transform parent, Vector2 position, Vector2 size, Color color)
    {
        Image image = MakeRect(name, parent, position, size).gameObject.AddComponent<Image>();
        image.color = color;
        image.raycastTarget = false;
        return image;
    }

    private static RectTransform MakeRect(string name, Transform parent, Vector2 position, Vector2 size)
    {
        var rect = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        return rect;
    }

    private static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
    }

    private static Vector2 CellPosition(int x, int y)
    {
        return new Vector2((x + 0.5f) * CellSize - BoardSize / 2,
            (y + 0.5f) * CellSize - BoardSize / 2);
    }
}

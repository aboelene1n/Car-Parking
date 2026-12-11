using UnityEngine;
using UnityEngine.UI;
using static ParkingUi;

[RequireComponent(typeof(GameManager))]
public class ParkingHUD : MonoBehaviour
{
    GameManager game;
    Text timer;
    Text status;
    RectTransform bayLocator;
    Text bayDistance;
    RectTransform bayArrow;
    Image[] impactMarkers;
    RectTransform progress;
    GameObject overlay;
    Text resultTitle;
    Text resultDetail;
    Text primaryLabel;
    GameObject pauseButton;
    ParkingState renderedState;
    int lastSeconds = -1;
    int lastCrashes = -1;
    int lastDistance = -1;

    void Start()
    {
        game = GetComponent<GameManager>();
        RectTransform canvas = CreateCanvas(transform);

        RectTransform levelPanel = Place(canvas, "Current level", TopLeft, 24, -118, 302, 94);
        Paint(levelPanel, Panel);
        Paint(Place(levelPanel, "Accent", TopLeft, 0, -94, 4, 94), Mint);
        LevelManager levels = LevelManager.Instance;
        Label(Place(levelPanel, "Level count", TopLeft, 20, -36, 265, 24),
            "LEVEL " + LevelManager.CurrentLevel + " / " + LevelManager.TotalLevels, 14, Mint, true);
        Label(Place(levelPanel, "Level name", TopLeft, 20, -74, 265, 38), levels.Current.name, 30, TextColor, true);

        RectTransform stats = Place(canvas, "Time and impacts", TopRight, -322, -118, 298, 94);
        Paint(stats, Panel);
        Label(Place(stats, "Time label", TopLeft, 18, -34, 95, 22), "TIME LEFT", 13, Muted, true);
        timer = Label(Place(stats, "Timer", TopLeft, 18, -74, 105, 38), "", 28, TextColor, true);
        Paint(Place(stats, "Divider", TopLeft, 118, -76, 1, 58), Line);
        Label(Place(stats, "Impact label", TopLeft, 138, -34, 142, 22), "IMPACTS LEFT", 13, Muted, true);
        impactMarkers = new Image[game.maxCrashes];
        for (int i = 0; i < impactMarkers.Length; i++)
            impactMarkers[i] = Paint(Place(stats, "Impact allowance", TopLeft, 138 + i * 39, -65, 30, 12), Mint);

        RectTransform pause = Place(canvas, "Pause", TopRight, -114, -170, 90, 40);
        Action(pause, "Pause", game.TogglePause);
        pauseButton = pause.gameObject;

        bayLocator = Place(canvas, "Bay locator", new Vector2(.5f, 1f), -75, -68, 150, 44);
        Paint(bayLocator, Panel);
        bayArrow = Place(bayLocator, "Direction", Vector2.zero, 8, 6, 32, 32);
        Label(bayArrow, "↑", 24, Mint, true, TextAnchor.MiddleCenter);
        bayDistance = Label(Place(bayLocator, "Distance", Vector2.zero, 49, 0, 95, 44), "", 15, TextColor, true);

        RectTransform hint = Place(canvas, "Parking feedback", BottomCenter, -219, 24, 438, 66);
        Paint(hint, Panel);
        status = Label(Place(hint, "Instruction", TopLeft, 14, -49, 410, 36), "", 17, TextColor, true, TextAnchor.MiddleCenter);
        RectTransform track = Place(hint, "Hold meter", Vector2.zero, 14, 10, 410, 4);
        Paint(track, Line);
        progress = Fill(track, "Hold progress");
        Paint(progress, Mint);

        BuildOverlay(canvas);
        RenderState();
    }

    void BuildOverlay(RectTransform canvas)
    {
        RectTransform layer = Fill(canvas, "Level result");
        Paint(layer, new Color32(4, 12, 17, 178)).raycastTarget = true;
        RectTransform card = Place(layer, "Dialog", Center, -232, -125, 464, 250);
        Paint(card, Ink);
        Paint(Place(card, "Accent", TopLeft, 0, -4, 464, 4), Mint);
        resultTitle = Label(Place(card, "Title", TopLeft, 27, -102, 410, 58), "", 40, TextColor, true);
        resultDetail = Label(Place(card, "Detail", TopLeft, 29, -158, 405, 54), "", 17, Muted);
        primaryLabel = Action(Place(card, "Continue", Vector2.zero, 29, 29, 222, 48), "", game.Continue, true);
        Action(Place(card, "Menu", Vector2.zero, 263, 29, 172, 48), "Main menu", game.ShowMenu);
        overlay = layer.gameObject;
    }

    void Update()
    {
        if (renderedState != game.State) RenderState();
        int seconds = Mathf.CeilToInt(game.TimeLeft);
        if (seconds != lastSeconds)
        {
            lastSeconds = seconds;
            timer.text = $"{seconds / 60}:{seconds % 60:00}";
            timer.color = seconds <= 10 ? Amber : TextColor;
        }

        int hits = game.crashes.crashes;
        if (hits != lastCrashes)
        {
            lastCrashes = hits;
            for (int i = 0; i < impactMarkers.Length; i++)
                impactMarkers[i].color = i < impactMarkers.Length - hits ? Mint : Danger;
        }

        float held = game.spot.Progress;
        progress.anchorMax = new Vector2(held, 1f);
        RenderBayLocator();
        string message;
        if (game.spot.parked) message = "Parking confirmed";
        else if (held > 0f) message = "Hold position";
        else if (game.spot.FullyInside) message = "Stop inside the bay";
        else if (game.spot.Overlapping) message = "Fit the whole car inside the lines";
        else if (game.State == ParkingState.Ready) message = "WASD / arrows to drive. Find the marked bay.";
        else message = "Park fully inside the marked bay";
        if (status.text != message) status.text = message;
    }

    void RenderBayLocator()
    {
        bool visible = game.IsActive && !game.spot.Overlapping;
        if (bayLocator.gameObject.activeSelf != visible) bayLocator.gameObject.SetActive(visible);
        if (!visible) return;

        Vector3 toBay = game.spot.transform.position - game.car.transform.position;
        toBay.y = 0f;
        float angle = Vector3.SignedAngle(game.car.transform.forward, toBay, Vector3.up);
        bayArrow.localRotation = Quaternion.Euler(0f, 0f, -angle);
        int metres = Mathf.CeilToInt(toBay.magnitude);
        if (metres == lastDistance) return;
        lastDistance = metres;
        bayDistance.text = $"{metres} m to bay";
    }

    void RenderState()
    {
        renderedState = game.State;
        pauseButton.SetActive(game.IsActive);
        overlay.SetActive(!game.IsActive);
        switch (renderedState)
        {
            case ParkingState.Paused:
                Show("Paused", "Esc to resume   ·   R to retry this level", "Resume", TextColor);
                break;
            case ParkingState.Failed:
                Show("Try again", game.FailureReason, "Retry level", Danger);
                break;
            case ParkingState.Cleared:
                Show("Bay cleared", LevelData.Get(LevelManager.CurrentLevel + 1).name + " is unlocked.", "Next level", Mint);
                break;
            case ParkingState.Finished:
                Show("All bays cleared", "You completed all four parking challenges.", "Drive again", Mint);
                break;
        }
    }

    void Show(string title, string detail, string action, Color color)
    {
        resultTitle.text = title;
        resultTitle.color = color;
        resultDetail.text = detail;
        primaryLabel.text = action;
    }
}

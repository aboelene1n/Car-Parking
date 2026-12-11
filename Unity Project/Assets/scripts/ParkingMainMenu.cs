using UnityEngine;
using UnityEngine.UI;
using static ParkingUi;

public class ParkingMainMenu : MonoBehaviour
{
    [SerializeField] Texture2D lotPhoto;
    [SerializeField] AudioClip backgroundMusic;

    bool loading;
    int nextLevel;
    Text musicLabel;

    void Start()
    {
        GameAudio.StartMusic(backgroundMusic);
        nextLevel = LevelManager.UnlockedLevel;
        RectTransform canvas = CreateCanvas(transform);
        Paint(Fill(canvas, "Backdrop"), Ink);

        RectTransform photoFrame = Region(canvas, "Parking lot", new Vector2(0.4f, 0f), Vector2.one,
            Vector2.zero, Vector2.zero);
        photoFrame.gameObject.AddComponent<RectMask2D>();
        RectTransform photo = Fill(photoFrame, "Lot preview");
        RawImage preview = photo.gameObject.AddComponent<RawImage>();
        preview.texture = lotPhoto;
        preview.raycastTarget = false;
        if (lotPhoto != null)
        {
            AspectRatioFitter aspect = photo.gameObject.AddComponent<AspectRatioFitter>();
            aspect.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            aspect.aspectRatio = (float)lotPhoto.width / lotPhoto.height;
        }
        Paint(Fill(photoFrame, "Photo tint"), new Color32(3, 26, 35, 72));
        RectTransform photoTag = Place(photoFrame, "Photo label", TopRight, -228, -72, 198, 42);
        Paint(photoTag, Ink);
        Label(Place(photoTag, "Label", TopLeft, 14, -42, 177, 42), "WARM-UP  /  THE LOT", 14, Mint, true);

        RectTransform rail = Region(canvas, "Menu panel", Vector2.zero, new Vector2(0.4f, 1f), Vector2.zero, Vector2.zero);
        Paint(Place(rail, "Edge", TopRight, -3, -720, 3, 720), Mint);
        Paint(Place(rail, "Title rule", TopLeft, 46, -66, 52, 4), Mint);
        Label(Place(rail, "Title", TopLeft, 46, -178, 415, 106), "Car Parking", 62, TextColor, true);
        Label(Place(rail, "Objective", TopLeft, 49, -218, 398, 52), "Find the marked bay and park without running out of time or impacts.", 19, Muted);

        Action(Place(rail, "Start", TopLeft, 48, -296, 360, 52),
            nextLevel == 1 ? "Start driving" : "Continue to " + LevelData.Get(nextLevel).name,
            () => OpenLevel(nextLevel), true);
        Label(Place(rail, "Levels heading", TopLeft, 49, -348, 350, 28), "CHOOSE A LEVEL", 14, Mint, true);

        for (int number = 1; number <= LevelManager.TotalLevels; number++)
        {
            int level = number;
            int column = (number - 1) % 2;
            int row = (number - 1) / 2;
            RectTransform card = Place(rail, "Level " + level, TopLeft, 48 + column * 184, -405 - row * 52, 176, 44);
            bool unlocked = level <= nextLevel;
            string title = "0" + level + "  " + LevelData.Get(level).name;
            Text label = Action(card, unlocked ? title : title + "  ·  Locked", () => OpenLevel(level));
            card.GetComponent<Button>().interactable = unlocked;
            label.fontSize = unlocked ? 14 : 12;
            if (!unlocked) label.color = Muted;
        }

        Label(Place(rail, "Controls", Vector2.zero, 49, 97, 410, 48), "WASD / arrow keys to drive\nEsc to pause   ·   R to retry", 15, Muted);
        musicLabel = Action(Place(rail, "Music", Vector2.zero, 48, 42, 135, 40), "", ToggleMusic);
        ToggleMusicLabel();
        Action(Place(rail, "Quit", Vector2.zero, 192, 42, 80, 40), "Quit", Application.Quit);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter)) OpenLevel(nextLevel);
    }

    void OpenLevel(int level)
    {
        if (loading || level > LevelManager.UnlockedLevel) return;
        loading = true;
        LevelManager.LoadLevel(level);
    }

    void ToggleMusic()
    {
        GameAudio.ToggleMusic();
        ToggleMusicLabel();
    }

    void ToggleMusicLabel()
    {
        musicLabel.text = GameAudio.MusicEnabled ? "Music on" : "Music off";
    }
}

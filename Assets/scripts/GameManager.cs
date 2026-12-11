using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public CarMovement car;
    public CrashCounter crashes;
    public ParkingSpot spot;
    public int maxCrashes = 3;
    public float timeLimit = 60f;      // LevelManager overwrites this for every level

    bool failed, won, started;
    string failReason = "";
    float timeLeft, wonAt;
    bool advancing;

    void Start() { timeLeft = timeLimit; }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R)) Restart();

        // the clock starts when the player first touches the controls
        if (!started && (Mathf.Abs(Input.GetAxis("Vertical")) > 0.01f || Mathf.Abs(Input.GetAxis("Horizontal")) > 0.01f))
            started = true;

        if (!failed && !spot.parked)
        {
            if (started) timeLeft -= Time.deltaTime;

            if (crashes.hitPedestrian) Fail("YOU HIT A PEDESTRIAN!");
            else if (crashes.crashes >= maxCrashes) Fail("TOO MANY CRASHES!");
            else if (timeLeft <= 0f) { timeLeft = 0f; Fail("TIME'S UP!"); }
        }

        if (!failed && !won && spot.parked)
        {
            won = true;
            wonAt = Time.time;
            if (GameAudio.Instance != null) GameAudio.Instance.PlayWin();
        }

        if (failed || spot.parked) { car.canDrive = false; crashes.counting = false; }

        // parked: after a short pause go to the next level
        LevelManager lm = LevelManager.Instance;
        if (won && !advancing && lm != null && !lm.IsLastLevel && Time.time - wonAt >= lm.nextLevelDelay)
        {
            advancing = true;
            lm.NextLevel();
        }
    }

    void Fail(string reason)
    {
        failed = true;
        failReason = reason;
        if (GameAudio.Instance != null) GameAudio.Instance.PlayLose();
    }

    void Restart()
    {
        LevelManager lm = LevelManager.Instance;
        if (lm != null && won && lm.IsLastLevel) lm.RestartGame();          // finished everything: start over
        else SceneManager.LoadScene(SceneManager.GetActiveScene().name);    // otherwise retry this level
    }

    void OnGUI()
    {
        GUI.skin.label.fontSize = 28;
        LevelManager lm = LevelManager.Instance;

        float y = 10f;
        if (lm != null && lm.Current != null)
        {
            GUI.Label(new Rect(10, y, 900, 40), "Level " + LevelManager.CurrentLevel + " / " + LevelManager.TotalLevels + ":  " + lm.Current.name);
            y += 35f;
        }

        Color old = GUI.color;
        if (timeLeft <= 10f && !won) GUI.color = Color.red;
        GUI.Label(new Rect(10, y, 600, 40), "Time: " + Mathf.CeilToInt(timeLeft));
        GUI.color = old;
        y += 35f;

        GUI.Label(new Rect(10, y, 600, 40), "Crashes: " + crashes.crashes + " / " + maxCrashes);
        y += 45f;

        if (failed)
        {
            GUI.Label(new Rect(10, y, 900, 40), failReason + " Press R to retry");
        }
        else if (won)
        {
            if (lm == null)
                GUI.Label(new Rect(10, y, 900, 40), "PARKED! Press R to restart");
            else if (lm.IsLastLevel)
                GUI.Label(new Rect(10, y, 1100, 40), "YOU WIN! All levels complete. Press R to play again");
            else
                GUI.Label(new Rect(10, y, 900, 40), "PARKED! Next level...");
        }
    }
}

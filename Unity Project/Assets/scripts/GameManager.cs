using UnityEngine;

public enum ParkingState { Ready, Driving, Paused, Cleared, Failed, Finished }

public class GameManager : MonoBehaviour
{
    public CarMovement car;
    public CrashCounter crashes;
    public ParkingSpot spot;
    public int maxCrashes = 3;
    public float timeLimit = 60f;

    public ParkingState State { get; private set; }
    public float TimeLeft { get; private set; }
    public string FailureReason { get; private set; }
    public bool IsActive => State == ParkingState.Ready || State == ParkingState.Driving;

    ParkingState stateBeforePause;
    bool changingScene;

    void Start()
    {
        TimeLeft = timeLimit;
    }

    void Update()
    {
        if (changingScene) return;

        if (Input.GetKeyDown(KeyCode.Escape)) TogglePause();
        if (Input.GetKeyDown(KeyCode.R))
        {
            Retry();
            return;
        }
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter)) Continue();
        if (!IsActive || changingScene) return;

        if (State == ParkingState.Ready &&
            (Mathf.Abs(Input.GetAxisRaw("Vertical")) > 0.01f || Mathf.Abs(Input.GetAxisRaw("Horizontal")) > 0.01f))
            State = ParkingState.Driving;

        if (crashes.hitPedestrian) Fail("You hit a pedestrian.");
        else if (crashes.crashes >= maxCrashes) Fail("No impacts remaining.");
        else if (spot.parked) ClearLevel();
        else if (State == ParkingState.Driving)
        {
            TimeLeft = Mathf.Max(0f, TimeLeft - Time.deltaTime);
            if (TimeLeft == 0f) Fail("Time ran out.");
        }
    }

    void ClearLevel()
    {
        State = LevelManager.Instance.IsLastLevel ? ParkingState.Finished : ParkingState.Cleared;
        LevelManager.UnlockNext();
        EndDriving();
        spot.PlaySuccess();
        GameAudio.Instance?.PlayWin();
    }

    void Fail(string reason)
    {
        State = ParkingState.Failed;
        FailureReason = reason;
        EndDriving();
        GameAudio.Instance?.PlayLose();
    }

    void EndDriving()
    {
        car.canDrive = false;
        crashes.counting = false;
        spot.enabled = false;
    }

    public void TogglePause()
    {
        if (changingScene) return;
        if (State == ParkingState.Paused)
        {
            State = stateBeforePause;
            Time.timeScale = 1f;
        }
        else if (IsActive)
        {
            stateBeforePause = State;
            State = ParkingState.Paused;
            Time.timeScale = 0f;
        }
    }

    public void Continue()
    {
        if (changingScene) return;
        if (State == ParkingState.Paused) TogglePause();
        else if (State == ParkingState.Cleared) ChangeScene(LevelManager.CurrentLevel + 1);
        else if (State == ParkingState.Finished) ChangeScene(1);
        else if (State == ParkingState.Failed) Retry();
    }

    public void Retry()
    {
        ChangeScene(State == ParkingState.Finished ? 1 : LevelManager.CurrentLevel);
    }

    public void ShowMenu()
    {
        if (changingScene) return;
        changingScene = true;
        LevelManager.LoadMenu();
    }

    void ChangeScene(int level)
    {
        if (changingScene) return;
        changingScene = true;
        LevelManager.LoadLevel(level);
    }

    void OnDestroy()
    {
        if (State == ParkingState.Paused) Time.timeScale = 1f;
    }
}

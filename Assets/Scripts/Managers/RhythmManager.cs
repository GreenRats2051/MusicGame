using UnityEngine;

public class RhythmManager : MonoBehaviour
{
    public static RhythmManager Instance { get; private set; }

    [Header("Music Settings")]
    public AudioSource musicSource;
    public float bpm = 120f;
    public int beatsPerBar = 4;

    [Header("Strong Beats")]
    public bool[] strongBeats = new bool[] { true, false, false, false };

    private float beatInterval;
    private float songPosition;
    private float songPositionInBeats;
    private float nextBeatTime;
    private bool isPlaying = false;
    private int currentBeatNumber = 1;

    public System.Action<int, bool> OnBeat;
    public System.Action OnSongLoopComplete;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        beatInterval = 60f / bpm;

        if (strongBeats == null || strongBeats.Length == 0)
            strongBeats = new bool[] { true, false, false, false };
    }

    void Start()
    {
        if (musicSource != null && musicSource.clip != null)
        {
            musicSource.Play();
            isPlaying = true;
            nextBeatTime = Time.time;
        }
    }

    void Update()
    {
        if (isPlaying)
        {
            songPosition = musicSource.time;
            songPositionInBeats = songPosition / beatInterval;

            if (Time.time >= nextBeatTime)
            {
                currentBeatNumber = (Mathf.FloorToInt(songPositionInBeats) % beatsPerBar) + 1;
                bool isStrong = IsStrongBeat(currentBeatNumber);

                OnBeat?.Invoke(currentBeatNumber, isStrong);
                nextBeatTime += beatInterval;
            }

            if (songPosition >= musicSource.clip.length - 0.1f)
                OnSongLoopComplete?.Invoke();
        }
    }

    private bool IsStrongBeat(int beatNumber)
    {
        int index = (beatNumber - 1) % beatsPerBar;

        if (index < strongBeats.Length)
            return strongBeats[index];

        return beatNumber == 1;
    }

    public float GetTimeToNextBeat()
    {
        return nextBeatTime - Time.time;
    }

    public float GetDistanceToNearestBeat()
    {
        float timeToNext = GetTimeToNextBeat();
        float timeToPrev = timeToNext - beatInterval;
        float distToNext = Mathf.Abs(timeToNext);
        float distToPrev = Mathf.Abs(timeToPrev);

        return Mathf.Min(distToNext, distToPrev);
    }

    public bool IsOnBeat(float window = 0.15f)
    {
        return GetDistanceToNearestBeat() <= window;
    }

    public float GetBeatProgress()
    {
        float timeToBeat = GetTimeToNextBeat();

        return 1f - Mathf.Clamp01(timeToBeat / beatInterval);
    }

    public float GetRhythmAccuracy()
    {
        float distance = GetDistanceToNearestBeat();
        float maxWindow = 0.3f;

        return Mathf.Clamp01(1f - (distance / maxWindow));
    }

    public bool IsStrongBeatNow()
    {
        float timeToBeat = GetTimeToNextBeat();

        if (Mathf.Abs(timeToBeat) < 0.05f)
        {
            int nextBeat = (currentBeatNumber % beatsPerBar) + 1;
            return IsStrongBeat(nextBeat);
        }

        return IsStrongBeat(currentBeatNumber);
    }
}
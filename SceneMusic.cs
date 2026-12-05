using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class SceneMusic : MonoBehaviour
{
    public AudioSource AudioSource { get; private set; }
    public AudioClip[] songs;

    [Header("Pitch Settings")]
    public float transitionSpeed = 2f;
    public float pitchTarget = 1.25f;
    public float pitchDefault = 1f;

    private Coroutine pitchRoutine;

    private static readonly List<int> playedIndexes = new();
    private static int currentIndex = -1;

    private void Awake()
    {
        AudioSource = GetComponent<AudioSource>();
        AudioSource.loop = false;
        AudioSource.pitch = pitchDefault;
    }

    private void OnEnable()
    {
        AutoBattleManager.OnStateChange += OnBattleStateChange;
    }

    private void OnDisable()
    {
        AutoBattleManager.OnStateChange -= OnBattleStateChange;

        if (pitchRoutine != null)
            StopCoroutine(pitchRoutine);

        pitchRoutine = null;
    }

    private void Start()
    {
        PlayNextRandomSong();
    }

    private void Update()
    {
        if (!IsReady()) return;

        if (currentIndex != -1 && !AudioSource.isPlaying && AudioSource.clip != null)
            PlayNextRandomSong();
    }

    private void OnBattleStateChange(string state)
    {
        switch (state)
        {
            case "battle_open":
                TransitionPitch(pitchTarget);
                break;

            case "battle_exit":
                TransitionPitch(pitchDefault);
                break;
        }
    }

    public void TransitionPitch(float target)
    {
        if (pitchRoutine != null)
            StopCoroutine(pitchRoutine);

        pitchRoutine = null;

        if (transitionSpeed <= 0f || AudioSource.pitch == target)
        {
            AudioSource.pitch = target;
            return;
        }

        pitchRoutine = StartCoroutine(PitchTransitionRoutine(target));
    }

    private IEnumerator PitchTransitionRoutine(float target)
    {
        float startingPitch = AudioSource.pitch;
        float duration = transitionSpeed;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            yield return null;

            elapsed += Time.unscaledDeltaTime;
            AudioSource.pitch = Mathf.Lerp(startingPitch, target, elapsed / duration);
        }

        AudioSource.pitch = target;
        pitchRoutine = null;
    }

    public void PlayNextRandomSong()
    {
        if (!IsReady()) return;

        int index = GetNextUnplayedIndex();
        currentIndex = index;

        AudioSource.clip = songs[index];
        AudioSource.Play();
    }

    public void PlayIndexSong(int index)
    {
        if (!IsReady()) return;
        if (index < 0 || index >= songs.Length) return;

        if (!playedIndexes.Contains(index))
            playedIndexes.Add(index);

        currentIndex = index;
        AudioSource.clip = songs[index];
        AudioSource.Play();
    }

    private int GetNextUnplayedIndex()
    {
        if (playedIndexes.Count >= songs.Length)
            playedIndexes.Clear();

        List<int> candidates = new();

        for (int i = 0; i < songs.Length; i++)
        {
            if (songs[i] == null) continue;

            if (!playedIndexes.Contains(i))
                candidates.Add(i);
        }

        if (candidates.Count == 0)
            return 0;

        int pick = candidates[Random.Range(0, candidates.Count)];
        playedIndexes.Add(pick);

        return pick;
    }

    private bool IsReady()
    {
        if (AudioSource == null) return false;
        if (songs == null || songs.Length == 0) return false;

        return true;
    }
}
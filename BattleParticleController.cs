using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum BattleParticleTiming
{
    OnStart,
    OnAnimate,
    OnHit,
    OnComplete
}

public enum BattleParticleTarget
{
    Source,
    Target,
    Unit,
    Field
}

public class BattleParticleController : MonoBehaviour
{
    public Vector3 offset;

    [Space(8)]
    public float triggerTime = 0.25f;
    public float delay = 0f;

    [Space(8)]
    public BattleParticleTiming timing;
    public BattleParticleTarget target;

    [Header("Components")]
    public AudioSource audioSource;

    private ParticleSystem particles;
    private Action onComplete;

    private static readonly List<BattleParticleController> activeParticles = new();

    private void Awake()
    {
        particles = GetComponent<ParticleSystem>();
        if (!audioSource) audioSource = GetComponent<AudioSource>();

        transform.position += offset;
    }

    private void OnEnable()
    {
        if (!activeParticles.Contains(this))
            activeParticles.Add(this);
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        activeParticles.Remove(this);
    }

    private void OnDestroy()
    {
        activeParticles.Remove(this);
    }

    public void Play(Action complete = null)
    {
        StopAllCoroutines();

        onComplete = complete;

        StartCoroutine(DelayRoutine());
    }

    private IEnumerator DelayRoutine()
    {
        var main = particles.main;
        main.stopAction = ParticleSystemStopAction.None;

        particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        if (audioSource)
            audioSource.Stop();

        if (delay > 0f)
            yield return new WaitForSeconds(delay);

        StartCoroutine(PlaybackRoutine());
    }

    private IEnumerator PlaybackRoutine()
    {
        particles.Play(true);

        if (audioSource && audioSource.clip)
            audioSource.Play();

        if (triggerTime > 0f)
            yield return new WaitForSeconds(triggerTime);

        var main = particles.main;
        main.stopAction = ParticleSystemStopAction.Destroy;

        Action callback = onComplete;
        onComplete = null;

        callback?.Invoke();

        // If the particles finished before the trigger time,
        // destroy the object since the stop event already passed.
        Destroy(gameObject, 3f);
    }

    public static bool HasActiveParticles()
    {
        return activeParticles.Count > 0;
    }
}
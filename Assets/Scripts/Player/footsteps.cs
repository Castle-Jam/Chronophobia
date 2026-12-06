using Player;
using UnityEngine;
using System.Collections.Generic;

public class footsteps : MonoBehaviour
{
    [SerializeField] private AudioClip[] stepSounds;
    [SerializeField] private AudioClip jumpSound;
    [SerializeField] private AudioClip dashSound;
    [SerializeField] private int particleBurstCount = 5;
    [SerializeField] private float overlapWindow = 0.1f;
    private ParticleSystem stepParticles;

    private static readonly Dictionary<AudioClip, float> lastPlayed = new();

    private AudioSource source;
    private PlayerMovement movement;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        lastPlayed.Clear();
    }

    private void Awake()
    {
        source = GetComponent<AudioSource>();
        movement = GetComponent<PlayerMovement>();
        stepParticles = GetComponentInChildren<ParticleSystem>();
    }

    private void OnEnable()
    {
        movement.Jumped += PlayJump;
        movement.Dashed += PlayDash;
    }

    private void OnDisable()
    {
        movement.Jumped -= PlayJump;
        movement.Dashed -= PlayDash;
    }

    private void PlayJump() => PlayOnceCustomInput(jumpSound);
    private void PlayDash() => PlayOnceCustomInput(dashSound);
    public void Footstep() => PlayOnce();
    public void PlayOnceCustomInput(AudioClip clip)
    {
        if (clip == null) return;

        if (lastPlayed.TryGetValue(clip, out float time) && Time.time - time < overlapWindow) return;

        lastPlayed[clip] = Time.time;
        source.PlayOneShot(clip);
    }

    public void PlayOnce()
    {
        if (stepSounds == null || stepSounds.Length == 0) return;

        AudioClip stepSound = stepSounds[Random.Range(0, stepSounds.Length)];
        if (stepSound == null) return;

        if (lastPlayed.TryGetValue(stepSound, out float time) && Time.time - time < overlapWindow) return;

        lastPlayed[stepSound] = Time.time;
        source.PlayOneShot(stepSound);
        SpawnParticles();
    }

    public void SpawnParticles()
    {
        if (stepParticles == null) return;

        stepParticles.Emit(particleBurstCount);
    }
}
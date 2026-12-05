using Player;
using UnityEngine;
using System.Collections.Generic;

public class footsteps : MonoBehaviour
{
    [SerializeField] private AudioClip stepSound;
    [SerializeField] private AudioClip jumpSound;
    [SerializeField] private AudioClip dashSound;
    [SerializeField] private float overlapWindow = 0.1f;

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

    private void PlayJump() => PlayOnce(jumpSound);
    private void PlayDash() => PlayOnce(dashSound);
    public void Footstep() => PlayOnce(stepSound);

    private void PlayOnce(AudioClip clip)
    {
        if (clip == null) return;

        if (lastPlayed.TryGetValue(clip, out float time) && Time.time - time < overlapWindow) return;

        lastPlayed[clip] = Time.time;
        source.PlayOneShot(clip);
    }
}
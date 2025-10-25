using UnityEngine;

// This script goes on your NPC prefab.
// It requires an Animator component to work.
[RequireComponent(typeof(Animator))]
public class NpcAnimationRandomizer : MonoBehaviour
{
    [Header("Animation State")]
    [Tooltip("The exact name of your looping idle state in the Animator (e.g., 'Sitting')")]
    [SerializeField] private string defaultStateName = "Sitting"; // <-- IMPORTANT: Change this name

    [Header("Variation")]
    [Tooltip("Slightly varies the playback speed to prevent syncing up.")]
    [SerializeField] private float minSpeed = 0.9f;
    [SerializeField] private float maxSpeed = 1.1f;

    void Start()
    {
        Animator animator = GetComponent<Animator>();

        // 1. Randomize the speed
        // Each NPC will play the animation at a slightly different rate
        animator.speed = Random.Range(minSpeed, maxSpeed);

        // 2. Randomize the start time
        // This instantly jumps to a random point in the animation (0.0 is start, 1.0 is end)
        // This is the most effective way to break synchronization.
        animator.Play(defaultStateName, 0, Random.Range(0f, 1f));
    }
}
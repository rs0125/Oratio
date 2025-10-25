using System.Collections; // Required for Coroutines
using UnityEngine;
using TMPro; 
using Random = UnityEngine.Random; // Explicitly use Unity's Random

public class NpcController : MonoBehaviour
{
    [Header("NPC Data")]
    public string assignedQuestion;

    [Header("Internal UI References")]
    [Tooltip("The parent GameObject of this NPC's UI (e.g., the Canvas or Panel)")]
    public GameObject uiRoot; // <-- Made public as requested
    
    [Tooltip("Drag the TextMeshPro UI component that is a child of this NPC here.")]
    [SerializeField] private TextMeshProUGUI questionTextUI;

    [Header("UI Delay")]
    [SerializeField] private float minDelay = 2.0f;
    [SerializeField] private float maxDelay = 20.0f;

    /// <summary>
    /// This function is called by the SessionDistributor to give this NPC its data.
    /// It now triggers the delayed UI activation.
    /// </summary>
    public void Initialize(string questionText)
    {
        assignedQuestion = questionText;

        // Set the text immediately (even if it's hidden)
        if (questionTextUI != null)
        {
            questionTextUI.text = assignedQuestion;
        }
        else
        {
            Debug.LogWarning($"NPC {gameObject.name} is missing its 'questionTextUI' reference!", this);
        }

        // --- NEW LOGIC ---
        // Start the coroutine to show the UI after a random delay
        StartCoroutine(ShowUiWithDelay());
    }

    /// <summary>
    /// Hides this NPC's UI. This is called by the distributor at the start.
    /// </summary>
    public void DisableUI()
    {
        if (uiRoot != null)
        {
            uiRoot.SetActive(false);
        }
    }

    /// <summary>
    /// A coroutine that waits for a random time before enabling the UI.
    /// </summary>
    private IEnumerator ShowUiWithDelay()
    {
        // 1. Calculate a random wait time
        float waitTime = Random.Range(minDelay, maxDelay);
        
        // 2. Wait for that amount of time
        yield return new WaitForSeconds(waitTime);

        // 3. After waiting, enable the UI
        if (uiRoot != null)
        {
            Debug.Log($"Enabling UI for {gameObject.name} after {waitTime:F2} seconds.");
            uiRoot.SetActive(true); 
        }
        else
        {
             Debug.LogWarning($"NPC {gameObject.name} is missing its 'uiRoot' reference! Cannot enable UI.", this);
        }
    }
}
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SessionDistributor : MonoBehaviour
{
    [Header("Scene Objects")]
    [Tooltip("Drag all your NPC GameObjects from the scene hierarchy here. The npc_id from the API will be used as the index for this array.")]
    [SerializeField] private NpcController[] sceneNpcs; 

    [Header("Fetched Data")]
    public string Speech; // For debugging in the inspector

    private SessionFetcher sessionFetcher;

    void Start()
    {
        // Start with all NPC UIs hidden.
        // The NPCs themselves will remain active.
        DisableAllNpcUI();
    }

    // Subscribe to the event
    void OnEnable()
    {
        sessionFetcher = GetComponent<SessionFetcher>();
        if (sessionFetcher != null)
        {
            sessionFetcher.OnSessionDataFetched += HandleSessionDataFetched;
        }
        else
        {
            Debug.LogError("SessionDistributor requires a SessionFetcher component on the same GameObject!");
        }
    }

    // Unsubscribe
    void OnDisable()
    {
        if (sessionFetcher != null)
        {
            sessionFetcher.OnSessionDataFetched -= HandleSessionDataFetched;
        }
    }

    /// <summary>
    /// This method is called by the SessionFetcher's event.
    /// </summary>
    private void HandleSessionDataFetched(OratioAPI.SessionData data)
    {
        Debug.Log("SessionDistributor received data. Distributing questions to scene NPCs.");
        Speech = data.speech;
        DistributeQuestions(data.questions);
    }

    /// <summary>
    /// Hides the UI for all NPCs in the pool.
    /// </summary>
    void DisableAllNpcUI()
    {
        if (sceneNpcs == null) return;
        
        foreach (var npc in sceneNpcs)
        {
            if (npc != null)
            {
                npc.DisableUI(); // Calls the new method on NpcController
            }
        }
    }

    /// <summary>
    /// Iterates the fetched questions and assigns them to the NPCs in the scene.
    /// </summary>
    void DistributeQuestions(List<OratioAPI.SessionQuestion> questions)
    {
        if (sceneNpcs == null || sceneNpcs.Length == 0)
        {
            Debug.LogError("Scene NPCs array is empty! Cannot distribute questions.");
            return;
        }

        Debug.Log($"Distributing {questions.Count} questions...");

        foreach (var q in questions)
        {
            Debug.Log($"Processing question with npc_id: {q.npc_id}"); // Keep this for debugging
            int npcIndex = q.npc_id;

            // --- Safety Check ---
            if (npcIndex < 0 || npcIndex >= sceneNpcs.Length)
            {
                Debug.LogWarning($"Invalid npc_id ({npcIndex}) for question: '{q.text}'. No NPC at that index. Skipping.");
                continue; 
            }

            // --- Get the NPC ---
            NpcController targetNpc = sceneNpcs[npcIndex];
            if (targetNpc == null)
            {
                Debug.LogWarning($"NPC at index {npcIndex} is null. Skipping question: '{q.text}'.");
                continue;
            }

            // --- 3. Initialize the NPC ---
            // The Initialize method will now enable the UI for this specific NPC.
            targetNpc.Initialize(q.text);
            
            // We no longer call targetNpc.gameObject.SetActive(true);
        }
    }
}
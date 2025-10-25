using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

// Keep your namespace and data classes here
namespace OratioAPI
{
    [Serializable]
    public class SessionQuestion
    {
        public string text;
        public int npc_id;
    }

    [Serializable]
    public class SessionData
    {
        public int id;
        public string speech;
        public List<SessionQuestion> questions;
        public string created_by;
        public string generated_by;
        public string created_at;
    }
}

public class SessionFetcher : MonoBehaviour
{
    [SerializeField] private string apiUrl = "http://yourserver.com/session";
    [SerializeField] private int sessionId = 2;

    /// <summary>
    /// This event is fired when session data is successfully fetched.
    /// Other scripts can subscribe to this to get the data.
    /// </summary>
    public event Action<OratioAPI.SessionData> OnSessionDataFetched;

    // --- ADDED THIS SECTION ---
    [Header("Fetched Data")]
    [Tooltip("The list of questions fetched from the API.")]
    public List<OratioAPI.SessionQuestion> Questions;
    // --------------------------

    void Start()
    {
        StartCoroutine(FetchSession(sessionId));
    }

    IEnumerator FetchSession(int id)
    {
        string url = $"{apiUrl}?id={id}";
        using UnityWebRequest request = UnityWebRequest.Get(url);
        request.SetRequestHeader("Content-Type", "application/json");

        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.ConnectionError ||
            request.result == UnityWebRequest.Result.ProtocolError)
        {
            Debug.LogError($"API Error: {request.responseCode} - {request.error}");
        }
        else
        {
            string json = request.downloadHandler.text;
            OratioAPI.SessionData session = JsonUtility.FromJson<OratioAPI.SessionData>(json);

            // --- ADDED THIS LINE ---
            // Assign the fetched questions to the new public field
            this.Questions = session.questions;
            // -----------------------

            Debug.Log("Session data fetched successfully. Firing event.");
            // Fire the event and pass the session data to all listeners
            OnSessionDataFetched?.Invoke(session);
        }
    }
}
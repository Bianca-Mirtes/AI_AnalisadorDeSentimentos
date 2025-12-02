using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

public class HMMController : MonoBehaviour
{
    private string baseUrl;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //baseUrl = "https://rossie-reverent-anecdotally.ngrok-free.dev";
        baseUrl = "http://127.0.0.1:8000";
    }

    public void SendAV(string message)
    {
        ActionUser payload = new ActionUser { text = message };

        // 4) Serializa para JSON
        string json = JsonUtility.ToJson(payload);

        string url = $"{baseUrl}/predict";
        // envia para API
        StartCoroutine(SendToAPI(json, url));
    }

    IEnumerator SendToAPI(string json, string apiUrl)
    {
        byte[] bodyRaw = Encoding.UTF8.GetBytes(json);
        using (UnityWebRequest request = new UnityWebRequest(apiUrl, "POST"))
        {
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");

            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                ResponseAPI response = JsonUtility.FromJson<ResponseAPI>(request.downloadHandler.text);
                Debug.Log(response.sentiment);
                FindFirstObjectByType<AvStageController>().SetFeedback2(response.sentiment);
            }
            else
                Debug.LogError("Erro API: " + request.error);
        }
    }


    [Serializable]
    public class ResponseAPI
    {
        public string sentiment;
        public float pos_log_prob;
        public float neg_log_prob;
        public int wordsFound;
    }

    [Serializable]
    public class ActionUser
    {
        public string text;
    }
}

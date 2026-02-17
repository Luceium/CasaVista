using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using System.Text;
using System.IO;

public class AudioApiCall : MonoBehaviour
{
    // URL of your API endpoint
    private string apiUrl = "http://localhost:8000";
    public string transcript = "";
    private bool stillSpawning = false;

    // Start coroutine to call the API
    public void CallFasterWhisperApi(string filePath)
    {
        if (stillSpawning) {
            return;
        }
        stillSpawning = true;
        StartCoroutine(PostAudioFile(filePath));
    }

    public IEnumerator PostAudioFile(string filePath)
    {
        // SEND API CALL TO GET TRANSCRIPT
        Debug.Log("Sending audio file: " + filePath);
        if (!File.Exists(filePath))
        {
            Debug.LogError("File does not exist at: " + filePath);
            yield break;
        }

        // Create a new WWWForm
        WWWForm form = new WWWForm();
        byte[] fileData = File.ReadAllBytes(filePath);
        form.AddBinaryData("file", fileData, Path.GetFileName(filePath), "audio/wav");

        // Use UnityWebRequest.Post to send the form
        UnityWebRequest request = UnityWebRequest.Post(apiUrl + "/transcribe", form);

        // Send the request and wait for the response
        yield return request.SendWebRequest();

        // Check for errors
        if (request.result == UnityWebRequest.Result.Success)
        {
            // If the response is successful, display text
            string jsonStr = request.downloadHandler.text;
            Debug.Log(jsonStr);
            transcript = JsonUtility.FromJson<Response>(jsonStr).data;
            Debug.Log(transcript);
        }
        else
        {
            Debug.LogError("Error: " + request.error);
        }

        // SEND API CALL TO GENERATE MODEL
        string jsonData = "{\"obj_desc\": \"" + transcript + "\"}";
        request =  UnityWebRequest.Put(apiUrl+"/generate", jsonData);
        byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonData);
        Debug.Log(jsonData);
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");

        // Send the request and wait for the response
        yield return request.SendWebRequest();

        // Check for errors
        if (request.result == UnityWebRequest.Result.Success)
        {
            // If the response is successful, spawn the asset
            byte[] data = request.downloadHandler.data;
            GLBAssetSpawner.DownloadAndLoadModel(data);
        }
        else
        {
            Debug.LogError("Error: " + request.error);
        }
        stillSpawning = false;
    }

    [System.Serializable]
    public class Response
    {
        public string data;
    }
}
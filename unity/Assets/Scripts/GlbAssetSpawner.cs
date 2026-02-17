using UnityEngine;
using System.IO;
using UnityEngine.Networking; // For UnityWebRequest
using System.Collections; 
using Siccity.GLTFUtility; // For GLTFUtility Importer

public class GLBAssetSpawner : MonoBehaviour
{

    public static void DownloadAndLoadModel(byte[] modelData)
    {
        Vector3 spawnPosition = new Vector3((float)-0.64, (float)0.58, (float)3.88);

        // Save the downloaded data temporarily
        Debug.Log("Recived Bytes");
        string tempPath = Path.Combine(Application.temporaryCachePath, "tempModel.glb");
        File.WriteAllBytes(tempPath, modelData);
        Debug.Log("Wrote file to "+tempPath);

        // Load the model from the temporary file path using the Importer
        GameObject loadedModel = Importer.LoadFromFile(tempPath);

        // Check if the model was loaded successfully
        if (loadedModel != null)
        {
            ModelComponentUtils.SetTransform(loadedModel);
            ModelComponentUtils.AddXRGrabInteraction(loadedModel);
            Debug.Log("Model spawned successfully at " + spawnPosition);
        }
        else
        {
            Debug.LogError("Failed to load model.");
        }
    }
}

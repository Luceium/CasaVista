using UnityEngine;
using Siccity.GLTFUtility;

public class GLBSpawner : MonoBehaviour
{
    public string glbFilePath = "Assets/Objects/Chair.glb";
    public Vector3 spawnPosition = new Vector3((float)-0.64, (float)0.58, (float)3.88);

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.A))
        {
            SpawnGLBObject();
        }
    }

    void SpawnGLBObject()
    {
        try
        {
            // Import the GLB file
            GameObject importedObject = Importer.LoadFromFile(glbFilePath);

            // Attatch scripts and components to object


            if (importedObject != null)
            {
                // Instantiate at specified position
                Instantiate(importedObject, spawnPosition, Quaternion.identity);
            }
            else
            {
                Debug.LogError($"Failed to import GLB file: {glbFilePath}");
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Error importing GLB: {e.Message}");
            Debug.LogException(e);
        }
    }
}
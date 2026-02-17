using UnityEngine;

public class ScriptToggleManager : MonoBehaviour
{
    public AudioRecorder audioRecorder; // Reference to the AudioRecorder script

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.A)) // Press 'A' to activate the script
        {
            if (audioRecorder != null)
            {
                audioRecorder.enabled = true;
                Debug.Log("AudioRecorder activated.");
            }
        }

        if (Input.GetKeyDown(KeyCode.D)) // Press 'D' to deactivate the script
        {
            if (audioRecorder != null)
            {
                audioRecorder.enabled = false;
                Debug.Log("AudioRecorder deactivated.");
            }
        }
    }
}

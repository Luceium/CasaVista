using UnityEngine;
using System.IO;
using System.Linq;

public class AudioRecorder : MonoBehaviour
{
    private AudioClip audioClip;
    private bool isRecording = false;
    private string outputFilePath;
      // Reference to ApiCall script
    public AudioApiCall apiCall;

    void Update()
    {
        // Start recording when the space bar is pressed
        if (Input.GetKeyDown(KeyCode.Space) && !isRecording)
        {
            StartRecording();
          
        }

        // Stop recording when the space bar is released
        if (Input.GetKeyUp(KeyCode.Space) && isRecording)
        {
            StopRecording();
        }
    }

    private int recordingCount = 1; // Counter to track recording numbers

    private void StartRecording()
    {
        // Configure the recording settings
        int sampleRate = 44100; // Standard audio sample rate
        audioClip = Microphone.Start(null, false, 10, sampleRate); // 10 seconds max recording
        isRecording = true;

        // Increment the recording count and set the output file path
        string fileName = $"RecordedAudio_{recordingCount}.wav";
        outputFilePath = Path.Combine(Application.persistentDataPath, fileName);
        Debug.Log($"Microphone position: {Microphone.GetPosition(null)}");


        Debug.Log($"Recording started... Output file: {outputFilePath}");
    }
    private void StopRecording()
{
    if (!isRecording) return;

    Microphone.End(null);
    isRecording = false;
    Debug.Log("Recording stopped.");

    // Save the audio to a WAV file
    SaveWavFile(audioClip, outputFilePath);
    Debug.Log($"Audio saved to: {outputFilePath}");
    Debug.Log($"Microphone position: {Microphone.GetPosition(null)}");


    // Increment the recording count
    recordingCount++;

     // Call the API with the file path for transcription
        if (apiCall != null)
        {
            apiCall.CallFasterWhisperApi(outputFilePath); // Send the file path to the API
        }
        else
        {
            Debug.LogError("ApiCall reference is missing!");
        }
}

    private void SaveWavFile(AudioClip clip, string filePath)
    {
        // Convert AudioClip to WAV format
        if (clip == null)
        {
            Debug.LogWarning("No audio data to save!");
            return;
        }

        // WAV header and data
        using (var fileStream = new FileStream(filePath, FileMode.Create))
        {
            var wavData = ConvertToWav(clip);
            fileStream.Write(wavData, 0, wavData.Length);
        }
    }

    private byte[] ConvertToWav(AudioClip clip)
    {
        float[] samples = new float[clip.samples * clip.channels];
        clip.GetData(samples, 0);

        byte[] wavBytes = new byte[samples.Length * 2 + 44]; // WAV header size is 44 bytes
        int sampleCount = samples.Length;

        // Write WAV header
        System.Buffer.BlockCopy(System.Text.Encoding.UTF8.GetBytes("RIFF"), 0, wavBytes, 0, 4);
        System.Buffer.BlockCopy(System.BitConverter.GetBytes(36 + sampleCount * 2), 0, wavBytes, 4, 4);
        System.Buffer.BlockCopy(System.Text.Encoding.UTF8.GetBytes("WAVEfmt "), 0, wavBytes, 8, 8);
        System.Buffer.BlockCopy(System.BitConverter.GetBytes(16), 0, wavBytes, 16, 4); // PCM header size
        System.Buffer.BlockCopy(System.BitConverter.GetBytes((short)1), 0, wavBytes, 20, 2); // Audio format (PCM)
        System.Buffer.BlockCopy(System.BitConverter.GetBytes((short)clip.channels), 0, wavBytes, 22, 2); // Channels
        System.Buffer.BlockCopy(System.BitConverter.GetBytes(clip.frequency), 0, wavBytes, 24, 4); // Sample rate
        System.Buffer.BlockCopy(System.BitConverter.GetBytes(clip.frequency * clip.channels * 2), 0, wavBytes, 28, 4); // Byte rate
        System.Buffer.BlockCopy(System.BitConverter.GetBytes((short)(clip.channels * 2)), 0, wavBytes, 32, 2); // Block align
        System.Buffer.BlockCopy(System.BitConverter.GetBytes((short)16), 0, wavBytes, 34, 2); // Bits per sample
        System.Buffer.BlockCopy(System.Text.Encoding.UTF8.GetBytes("data"), 0, wavBytes, 36, 4);
        System.Buffer.BlockCopy(System.BitConverter.GetBytes(sampleCount * 2), 0, wavBytes, 40, 4);

        // Write audio data
        for (int i = 0; i < sampleCount; i++)
        {
            short sampleValue = (short)(samples[i] * 32767); // Convert to 16-bit PCM
            System.Buffer.BlockCopy(System.BitConverter.GetBytes(sampleValue), 0, wavBytes, 44 + i * 2, 2);
        }

        return wavBytes;
    }
}

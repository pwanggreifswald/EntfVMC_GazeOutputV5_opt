using UnityEngine;
using TMPro;

public class CheckFPS : MonoBehaviour
{
    //public TextMeshProUGUI fpsDisplay; // Reference to a TextMeshPro object to display FPS (optional)

    private int frameCount = 0;
    private float elapsedTime = 0f;
    private float updateInterval = 1f; // Update FPS every 1 second

    private float currentFPS = 0f;

    void Update()
    {
        frameCount++;
        elapsedTime += Time.unscaledDeltaTime;

        if (elapsedTime >= updateInterval)
        {
            currentFPS = frameCount / elapsedTime;
            Debug.Log($"Current FPS: {currentFPS}");

            // Update the display (if using TextMeshPro for UI)
            //if (fpsDisplay != null)
            //{
            //    fpsDisplay.text = $"FPS: {currentFPS:F2}";
            //}

            frameCount = 0;
            elapsedTime = 0f;
        }
    }
}

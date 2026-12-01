//using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
//using System.Text;
using System.Diagnostics;

public class DotController : MonoBehaviour
{

    // Reference to Script1
    public Manager01 frequencyReference;  // read frequency and fixedDeltaTime

    private float changeRate = 1f; // maximal change rate in size

    private Vector3 initialLocalScale = new Vector3(0.05f,0.05f,0.05f);
    private float initialSize;
    private float timeElapsed = 0f;
    private Stopwatch realWorldTimeStopwatch = new Stopwatch();
    private bool canChangeSize = false;
    //private float delayedAnimationTime = 0f;
    private float newSize, minSize;


    // Create a class to hold frame information
    public class FrameInfo
    {
        public int frame;
        public float time;
        public string realWorldTime;
        public float amplitude;
    }

    // List to store frame information
    public List<FrameInfo> frameInfoList = new List<FrameInfo>();
    //private string filePath= @"D:\Logs\Dotlog\FrameInfoFromeDot.csv";
    //private int saveCounter = 0;

    void Start()
    {

        initialSize = initialLocalScale.x;
        //UnityEngine.Debug.Log("initialSize" + initialSize);


        // Start the stopwatch for real-world time
        realWorldTimeStopwatch.Start();

        //float holdTime = frequencyReference.invisDuration;
        //Invoke("EnableSizeChange", 1f);

     
        // remove the exist logfile
        //if (File.Exists(filePath))
        //{
        //    File.Delete(filePath);
        //}
  
    }


    void OnEnable()
    {
        //UnityEngine.Debug.Log("Ball is Enabled");

        SetObjectVisibility(gameObject,true);  // make the ball can not be hidden from controll manager
        frameInfoList.Clear();
     
        //private bool canChangeSiz = false;
        //private holdTime = frequencyReference.invisDuration;
        //Invoke("EnableSizeChange", holdTime);
        
    }


    void OnDisable()
    {

        //PrintFrameInfoList();
        
        //SaveFrameInfoToCSV();
        //saveCounter++;
        //UnityEngine.Debug.Log($"file is saved from Dot: {saveCounter} times " );
         
        ResetScale();
        //UnityEngine.Debug.Log("Ball is disabled");
    }
    
    
    
    void FixedUpdate()
    {
        // Update the time elapsed
        timeElapsed += Time.fixedDeltaTime;


        // Update the ball movement
        //UnityEngine.Debug.Log("Hidden Time: " + delayedAnimationTime);
        // create a link to the controll manager script
        float frequency = frequencyReference.currentBallFrequency;
        float hiddenTime = frequencyReference.invisDuration;
        //float frequency = frequencyReference.GetCurrentBallFrequency(xxx);  // use this way to access the methods
        //float frequency = 0.5f;
        UpdateBallMovement(frequency,hiddenTime);
        

    }



    void UpdateBallMovement(float frequency, float hiddenTime)
    {
        minSize = (1f - changeRate) * initialSize;
        
        if (timeElapsed <= hiddenTime)
        {    
            //minSize = (1f - changeRate) * initialSize;
            newSize = (initialSize - minSize) * 0.5f * (Mathf.Cos(2 * Mathf.PI * frequency * 0f) + 1) + minSize;
        }
        else 
        {
            // Calculate the new size based on the cosine wave
            //minSize = (1f - changeRate) * initialSize;
            newSize = (initialSize - minSize) * 0.5f * (Mathf.Cos(2 * Mathf.PI * frequency * (timeElapsed-hiddenTime)) + 1) + minSize;
        }

        // Apply the new size to the ball
        transform.localScale = new Vector3(newSize, newSize, newSize);

        // Get the current real-world time and format it
        System.DateTime dateTimeNow = System.DateTime.Now;
        string formattedRealWorldTime = dateTimeNow.ToString("yyyy-MM-dd-HH:mm:ss:fff");

        // Create a new FrameInfo instance and add it to the list
        FrameInfo frameInfo = new FrameInfo
        {
            frame = Time.frameCount,
            time = Time.time,
            realWorldTime = formattedRealWorldTime,
            amplitude = newSize
        };

        frameInfoList.Add(frameInfo);
    }

    private void ResetScale()
    {
        //transform.localScale = initialLocalScale;
        timeElapsed = 0f;
    }

    private void PrintScale()
    {
        UnityEngine.Debug.Log("x: " + transform.localScale.x);
        UnityEngine.Debug.Log("y: " + transform.localScale.y);
        UnityEngine.Debug.Log("z: " + transform.localScale.z);
    }

    private void PrintFrameInfoList()
    {
        foreach (FrameInfo frameInfo in frameInfoList)
        {
            UnityEngine.Debug.Log($"FrameNumber: {frameInfo.frame}; Time: {frameInfo.time}; RealWorldTime: {frameInfo.realWorldTime}; Amplitude: {frameInfo.amplitude}");
        }
    }

    /*private void SaveFrameInfoToCSV()
    {

        // Create or append to the CSV file
        using (StreamWriter writer = File.AppendText(filePath))
        {
            // Write header if the file is newly created
            if (writer.BaseStream.Length == 0)
            {
                writer.WriteLine("Frame;Time;RealWorldTime;Amplitude");
            }

            // Write each FrameInfo entry as a new line in the CSV file
            foreach (FrameInfo frameInfo in frameInfoList)
            {
                string line = string.Format("{0};{1};{2};{3}",
                    frameInfo.frame, frameInfo.time, frameInfo.realWorldTime, frameInfo.amplitude);
                writer.WriteLine(line);
            }
            
            // add a blanck line at the end
            writer.WriteLine();
            
        }
    }
    */

    private void SetObjectVisibility(GameObject obj, bool isVisible)
    {
        Renderer objectRenderer = obj.GetComponent<Renderer>();

        if (objectRenderer != null)
        {
            objectRenderer.enabled = isVisible; // Toggle the SkinnedMeshRenderer component
        }

        // Recursively check children
        foreach (Transform child in obj.transform)
        {
            SetObjectVisibility(child.gameObject, isVisible);
        }
    }

}









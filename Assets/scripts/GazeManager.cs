using System;
using System.IO;
using System.Net.Sockets;
using System.Threading;
using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class GazeManager : MonoBehaviour
{
    private TcpClient client;
    private NetworkStream stream;
    private StreamReader reader;
    private StreamWriter writer;

    private int recordingBlockCounter = 0; // To track the current recording block

    // Gazepoint server details
    private string host = "127.0.0.1";
    private int port = 4242;

    // Queue for data
    private Queue<string> dataQueue = new Queue<string>();

    // Thread to collect data from the eye tracker
    private Thread gazeDataThread;
    private bool isRunning = true;  // To control the thread loop

    // Frequency of data collection (60 Hz)
    private float gazeUpdateInterval = 1f / 60f;
    
    // Process up to this many entries per frame to reduce frame rate spikes
    private int batchSize = 5;

    // Lock for thread-safe data access
    private object dataQueueLock = new object();

    // Class to hold gaze data information
    public class GazeInfo
    {
        public int blockId;  // Added to track the recording block
        public float time;
        public string realWorldTime;
        public string bpoGX;
        public string bpoGY;
        public string bpoGV;
        public string lpd;
        public string lps;
        public string lpv;
        public string rpd;
        public string rps;
        public string rpv;
    }

    public List<GazeInfo> gazeInfoList = new List<GazeInfo>();    void OnEnable()
    {
        recordingBlockCounter++; // Increment the counter for each new block
        gazeInfoList.Clear();
        
        // Initialize search string cache for commonly used keys
        if (searchStringCache.Count == 0)
        {
            searchStringCache[bpogx] = bpogx + "=\"";
            searchStringCache[bpogy] = bpogy + "=\"";
            searchStringCache[bpogv] = bpogv + "=\"";
            searchStringCache[lpd] = lpd + "=\"";
            searchStringCache[lps] = lps + "=\"";
            searchStringCache[lpv] = lpv + "=\"";
            searchStringCache[rpd] = rpd + "=\"";
            searchStringCache[rps] = rps + "=\"";
            searchStringCache[rpv] = rpv + "=\"";
        }
        
        UnityEngine.Debug.Log($"GazeManager enabled: Buffer cleared. Recording Block: {recordingBlockCounter}");

        isRunning = true; // Set the thread running flag

        // Start the data collection thread (if necessary)
        if (gazeDataThread == null || !gazeDataThread.IsAlive)
        {
            ConnectToEyeTracker();
        }
    }


    void ConnectToEyeTracker()
    {
        try
        {
            client = new TcpClient(host, port);
            if (client.Connected)
            {
                UnityEngine.Debug.Log("Connected to Gazepoint server");
                stream = client.GetStream();
                reader = new StreamReader(stream);
                writer = new StreamWriter(stream) { AutoFlush = true };

                // Initialize and start data transmission
                InitializeGazepoint();

                // Start the data collection thread
                gazeDataThread = new Thread(GazeDataUpdate);
                gazeDataThread.Start();
            }
        }
        catch (Exception e)
        {
            UnityEngine.Debug.Log($"Failed to connect to Gazepoint server: {e.Message}");
        }
    }

    void OnDisable()
    {
        // Stop the data collection thread
        isRunning = false;

        if (gazeDataThread != null && gazeDataThread.IsAlive)
        {
            gazeDataThread.Join(); // Wait for the thread to finish
            UnityEngine.Debug.Log("GazeManager disabled: Data collection stopped.");
        }

        // Close the connection to the eye tracker
        if (client != null)
        {
            client.Close();
            client = null;
            UnityEngine.Debug.Log("Disconnected from Gazepoint server.");
        }
    }

    void InitializeGazepoint()
    {
        SendCommand("<SET ID=\"ENABLE_SEND_DATA\" STATE=\"1\" />\r\n");
        SendCommand("<SET ID=\"ENABLE_SEND_POG_BEST\" STATE=\"1\" />\r\n");
        SendCommand("<SET ID=\"ENABLE_SEND_PUPIL_LEFT\" STATE=\"1\" />\r\n");
        SendCommand("<SET ID=\"ENABLE_SEND_PUPIL_RIGHT\" STATE=\"1\" />\r\n");
    }

    void SendCommand(string command)
    {
        UnityEngine.Debug.Log("Sending command: " + command);
        writer.WriteLine(command);
    }    void GazeDataUpdate()
    {
        System.Diagnostics.Stopwatch stopwatch = new System.Diagnostics.Stopwatch();
        
        while (isRunning)
        {
            stopwatch.Restart();
            
            if (client != null && client.Connected && stream != null && stream.DataAvailable)
            {
                string data = reader?.ReadLine();
                if (!string.IsNullOrEmpty(data))
                {
                    lock (dataQueueLock)
                    {
                        dataQueue.Enqueue(data);
                    }
                }
            }

            // Calculate exact sleep time to maintain 60Hz
            stopwatch.Stop();
            int sleepTime = (int)Math.Max(1, (gazeUpdateInterval * 1000) - stopwatch.ElapsedMilliseconds);
            Thread.Sleep(sleepTime);
        }
    }

    void Update()
    {
        int processedCount = 0;

        lock (dataQueueLock)
        {
            // Process multiple entries per frame up to batchSize
            // This helps prevent queue buildup and frame drops
            while (dataQueue.Count > 0 && processedCount < batchSize)
            {
                string data = dataQueue.Dequeue();
                ReadoutGazeData(data);
                processedCount++;
            }
        }
    }    // Cache key strings to reduce allocations
    private static readonly string bpogx = "BPOGX";
    private static readonly string bpogy = "BPOGY";
    private static readonly string bpogv = "BPOGV";
    private static readonly string lpd = "LPD";
    private static readonly string lps = "LPS";
    private static readonly string lpv = "LPV";
    private static readonly string rpd = "RPD";
    private static readonly string rps = "RPS";
    private static readonly string rpv = "RPV";
    
    void ReadoutGazeData(string data)
    {
        if (data.StartsWith("<REC"))
        {
            System.DateTime dateTimeNow = System.DateTime.Now;
            string formattedRealWorldTime = dateTimeNow.ToString("yyyy-MM-dd-HH:mm:ss:fff");

            // Create the GazeInfo object - keeping this pattern unchanged to ensure data consistency
            GazeInfo gazeInfo = new GazeInfo
            {
                blockId = recordingBlockCounter,
                time = Time.time,
                realWorldTime = formattedRealWorldTime,
                bpoGX = ExtractValueFromData(data, bpogx),
                bpoGY = ExtractValueFromData(data, bpogy),
                bpoGV = ExtractValueFromData(data, bpogv),
                lpd = ExtractValueFromData(data, lpd),
                lps = ExtractValueFromData(data, lps),
                lpv = ExtractValueFromData(data, lpv),
                rpd = ExtractValueFromData(data, rpd),
                rps = ExtractValueFromData(data, rps),
                rpv = ExtractValueFromData(data, rpv)
            };

            gazeInfoList.Add(gazeInfo);
        }
    }    // Cache for search strings to reduce string concatenations
    private Dictionary<string, string> searchStringCache = new Dictionary<string, string>();
    
    string ExtractValueFromData(string data, string id)
    {
        // Get or create the search string (id + "=\"")
        string searchStr;
        if (!searchStringCache.TryGetValue(id, out searchStr))
        {
            searchStr = id + "=\"";
            searchStringCache[id] = searchStr;
        }
        
        // Search for the value
        int startIndex = data.IndexOf(searchStr);
        if (startIndex != -1)
        {
            startIndex += searchStr.Length;
            int endIndex = data.IndexOf("\"", startIndex);
            if (endIndex != -1)
            {
                return data.Substring(startIndex, endIndex - startIndex);
            }
        }
        return null;
    }

    public void ClearGazeData()
    {
        UnityEngine.Debug.Log("GazeManager: Clearing gaze data after saving.");
        gazeInfoList.Clear();
    }

}
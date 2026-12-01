using UnityEngine;
//using System.Collections;
using System.Collections.Generic;
using FDTGloveUltraCSharpWrapper;
using System.IO;
using System.Text;
using System.Diagnostics;
using System.Linq;

public class GloveHandInteraction : MonoBehaviour
{
    // Reference to Script1
    public Manager01 delayFramesReference;
    private Stopwatch realWorldTimeStopwatch = new Stopwatch();

    private CfdGlove glove;
    public GameObject[] indexFingerBones;
    public GameObject[] middleFingerBones;
    public GameObject[] ringFingerBones;
    public GameObject[] pinkyFingerBones;
    private Quaternion[] indexInitialRotations;
    private Quaternion[] middleInitialRotations;
    private Quaternion[] ringInitialRotations;
    private Quaternion[] pinkyInitialRotations;
    public Queue<Quaternion>[] indexFlexQueue;
    public Queue<Quaternion>[] middleFlexQueue;
    public Queue<Quaternion>[] ringFlexQueue;
    public Queue<Quaternion>[] pinkyFlexQueue;

    [HideInInspector] public int[] indexSensors = new int[] { 3, 4 };
    [HideInInspector] public int[] middleSensors = new int[] { 6, 7 };
    [HideInInspector] public int[] ringSensors = new int[] { 9, 10 };
    [HideInInspector] public int[] pinkySensors = new int[] { 12, 13 };
    //private StringBuilder csvContent = new StringBuilder();
    //public static StringBuilder commonCsvContent = new StringBuilder();
    private StringBuilder commonCsvContent = new StringBuilder();
    [HideInInspector] public StringBuilder commonCsvContentOutput = new StringBuilder();
    [HideInInspector] public List<float> totalAvgSensorValuesList = new List<float>();
    [HideInInspector] public List<float> totalSensorValuesTimeList = new List<float>();
    

    private string GameObjectName;

    // Thresholds for finger flexion
    [Header("Thresholds")]
    [SerializeField] private float indexFlexionThreshold1 = 0.2f;
    [SerializeField] private float indexFlexionThreshold2 = 0.25f;
    [SerializeField] private float middleFlexionThreshold1 = 0.1f;
    [SerializeField] private float middleFlexionThreshold2 = 0.25f;
    [SerializeField] private float ringFlexionThreshold1 = 0.1f;
    [SerializeField] private float ringFlexionThreshold2 = 0.2f;
    [SerializeField] private float pinkyFlexionThreshold1 = 0.1f;
    [SerializeField] private float pinkyFlexionThreshold2 = 0.15f;

    // Noise Threshold
    [Header("Noise Threshold")]
    [SerializeField] private float noiseThreshold = 0.05f;

    // Max Flexion Angles
    [Header("Max Flex Angles")]
    [SerializeField] private float[] indexMaxFlexAngles = new float[] { 90f, 90f };
    [SerializeField] private float[] middleMaxFlexAngles = new float[] { 90f, 90f };
    [SerializeField] private float[] ringMaxFlexAngles = new float[] { 90f, 90f };
    [SerializeField] private float[] pinkyMaxFlexAngles = new float[] { 90f, 90f };

    // Dead Zones
    [Header("Dead Zones")]
    [SerializeField] private float[] indexDeadZones = new float[] { 0.05f, 0.05f };
    [SerializeField] private float[] middleDeadZones = new float[] { 0.05f, 0.05f };
    [SerializeField] private float[] ringDeadZones = new float[] { 0.05f, 0.05f };
    [SerializeField] private float[] pinkyDeadZones = new float[] { 0.05f, 0.05f };

    // Dynamic Thresholds
    [Header("Dynamic Thresholds")]
    [SerializeField] private float[] indexDynamicThresholds = new float[] { 0.1f, 0.1f };
    [SerializeField] private float[] middleDynamicThresholds = new float[] { 0.1f, 0.1f };
    [SerializeField] private float[] ringDynamicThresholds = new float[] { 0.1f, 0.1f };
    [SerializeField] private float[] pinkyDynamicThresholds = new float[] { 0.1f, 0.1f };

    private Dictionary<int, float> sensorValueDict = new Dictionary<int, float>();
    private Dictionary<int, float> sensorDeadZones = new Dictionary<int, float>();

    private float rawmin; // Stores the minimum sensor value since activation
    private float rawmax; // Stores the maximum sensor value since activation

    private static Dictionary<string, (float max, float min)> maxMinCalibrationValues = new Dictionary<string, (float max, float min)>();

    // FINGERVAL
    [Header("FINGERVAL")]
    [SerializeField] private bool isFingerValEnabled = true;
    private float FINGERVAL;

    // Save path for the Logfiles
    //[Header("Save path for the Logfiles")]
    //[SerializeField] private string savePath = @"D:\logs\Dotlog"; //public  @"D:\logs\singleHand_test";

    private int delayFrames;
    private int originalDelayFrames;


    void Start()
    {

        // Start the stopwatch for real-world time
        realWorldTimeStopwatch.Start();

        // start glove
        glove = new CfdGlove();
        try
        {
            glove.Open("USB0");
        }
        catch
        {
            UnityEngine.Debug.Log("Failed to open glove");
        }

        InitializeFinger(indexFingerBones, ref indexInitialRotations, ref indexFlexQueue);
        InitializeFinger(middleFingerBones, ref middleInitialRotations, ref middleFlexQueue);
        InitializeFinger(ringFingerBones, ref ringInitialRotations, ref ringFlexQueue);
        InitializeFinger(pinkyFingerBones, ref pinkyInitialRotations, ref pinkyFlexQueue);

        foreach (int sensor in indexSensors)
        {
            sensorValueDict[sensor] = 0f;
        }
        foreach (int sensor in middleSensors)
        {
            sensorValueDict[sensor] = 0f;
        }
        foreach (int sensor in ringSensors)
        {
            sensorValueDict[sensor] = 0f;
        }
        foreach (int sensor in pinkySensors)
        {
            sensorValueDict[sensor] = 0f;
        }

        /*
        // Prepare CSV headers
        csvContent.AppendLine("Frame;Time;deltaTime;" +
        "Index_" + string.Join(";Index_", indexSensors) + ";" +
        "Middle_" + string.Join(";Middle_", middleSensors) + ";" +
        "Ring_" + string.Join(";Ring_", ringSensors) + ";" +
        "Pinky_" + string.Join(";Pinky_", pinkySensors));
        */

        GameObjectName = gameObject.name;

        // Common CSV headers
        if (commonCsvContent.Length == 0)
        {
            commonCsvContent.AppendLine("GameObject;FrameNumber;Time;deltaTime;RealWorldTime;" +
            "Index_" + string.Join(";Index_", indexSensors) + ";" +
            "Middle_" + string.Join(";Middle_", middleSensors) + ";" +
            "Ring_" + string.Join(";Ring_", ringSensors) + ";" +
            "Pinky_" + string.Join(";Pinky_", pinkySensors) + ";" + "MaxCalibration" + ";" +
            "MinCalibration" + ";" + "Sensor Avg");
        }
        

        //commonCsvContent.AppendLine();

        // Initialize rawmin and rawmax with the current sensor values
        rawmin = float.MaxValue;
        rawmax = float.MinValue;
        for (int sensorIndex = 0; sensorIndex < indexSensors.Length; sensorIndex++)
        {
            int sensorId = indexSensors[sensorIndex];
            float sensorValue = glove.GetSensorScaled(sensorId);
            sensorValueDict[sensorId] = sensorValue;

            // Update rawmin and rawmax
            if (sensorValue < rawmin)
            {
                rawmin = sensorValue;
            }
            if (sensorValue > rawmax)
            {
                rawmax = sensorValue;
            }
        }

        InitializeSensorDeadZones(indexSensors, indexDeadZones);
        InitializeSensorDeadZones(middleSensors, middleDeadZones);
        InitializeSensorDeadZones(ringSensors, ringDeadZones);
        InitializeSensorDeadZones(pinkySensors, pinkyDeadZones);
    }

    public void ClearFingerQueues()
    {
        for (int i = 0; i < indexFlexQueue.Length; i++)
        {
            indexFlexQueue[i].Clear();
            middleFlexQueue[i].Clear();
            ringFlexQueue[i].Clear();
            pinkyFlexQueue[i].Clear();
        }
    }

    void InitializeFinger(GameObject[] fingerBones, ref Quaternion[] initialRotations, ref Queue<Quaternion>[] flexQueue)
    {
        initialRotations = new Quaternion[fingerBones.Length];
        flexQueue = new Queue<Quaternion>[fingerBones.Length];

        for (int i = 0; i < fingerBones.Length; i++)
        {
            initialRotations[i] = fingerBones[i].transform.localRotation;
            flexQueue[i] = new Queue<Quaternion>();
        }
    }


    void OnEnable()
    {
        //UnityEngine.Debug.Log("Hand is Enabled");
        //ClearFingerQueues();
        ClearCsvContentOutput();
        totalAvgSensorValuesList.Clear(); // clear hand data
        totalSensorValuesTimeList.Clear();
        //UnityEngine.Debug.Log("the total list number: " + totalAvgSensorValuesList.Count);
    }
    void OnDisable()
    {
        //UnityEngine.Debug.Log("Hand is Disabled");
        ClearFingerQueues();
        //RevertToInitialState();
    }

    void FixedUpdate()
    {
        if (glove.IsOpen())
        {

            originalDelayFrames = delayFramesReference.currentHandDelay;
            delayFrames = originalDelayFrames;
            //UnityEngine.Debug.Log($"originalDelazFrames: {originalDelayFrames}");
            //UnityEngine.Debug.Log($"DelayFrames: {delayFrames}");

            UpdateFinger(indexFingerBones, indexSensors, indexInitialRotations, indexFlexQueue, 0, indexFlexionThreshold1, indexFlexionThreshold2, rawmin, rawmax);
            UpdateFinger(middleFingerBones, middleSensors, middleInitialRotations, middleFlexQueue, 1, middleFlexionThreshold1, middleFlexionThreshold2, rawmin, rawmax);
            UpdateFinger(ringFingerBones, ringSensors, ringInitialRotations, ringFlexQueue, 2, ringFlexionThreshold1, ringFlexionThreshold2, rawmin, rawmax);
            UpdateFinger(pinkyFingerBones, pinkySensors, pinkyInitialRotations, pinkyFlexQueue, 3, pinkyFlexionThreshold1, pinkyFlexionThreshold2, rawmin, rawmax);

            // Log sensor data and update rawmin and rawmax
            LogSensorData();
            UpdateCalibrationValues();
        }
    }

    public void SetDelayFrames(int newDelayFrames)
    {
        delayFrames = newDelayFrames;
    }

    public void SetDelayFrames2(int originalDelayFrames)
    {
        delayFrames = originalDelayFrames;
    }

    void UpdateCalibrationValues()
    {
        // Iterate through all sensors to update rawmin and rawmax
        foreach (int sensor in sensorValueDict.Keys)
        {
            float sensorValue = sensorValueDict[sensor];

            // Check if the current sensor value exceeds the highest or lowest recorded flexions
            if (sensorValue < rawmin)
            {
                rawmin = sensorValue;
            }
            if (sensorValue > rawmax)
            {
                rawmax = sensorValue;
            }

            // Update the max and min calibration values for the current game object
            if (!maxMinCalibrationValues.ContainsKey(gameObject.name))
            {
                maxMinCalibrationValues[gameObject.name] = (sensorValue, sensorValue);
            }
            else
            {
                var (max, min) = maxMinCalibrationValues[gameObject.name];
                maxMinCalibrationValues[gameObject.name] = (Mathf.Max(max, sensorValue), Mathf.Min(min, sensorValue));
            }
        }
    }

    private float NormalizeSensorValue(float rawValue, float rawmin, float rawmax)
    {
        if (rawmax == rawmin)
        {
            // Avoid division by zero, return 0 to prevent NaN results
            return 0f;
        }
        return (rawValue - rawmin) / (rawmax - rawmin);
    }

    void UpdateFinger(GameObject[] fingerBones, int[] sensorIndices, Quaternion[] initialRotations, Queue<Quaternion>[] flexQueue, int fingerIndex, float dynamicThreshold1, float dynamicThreshold2, float rawmin, float rawmax)
    {
        float fingerSensorSum = 0f;
        for (int i = 0; i < sensorIndices.Length; i++)
        {
            float sensorValue = glove.GetSensorScaled(sensorIndices[i]);
            sensorValueDict[sensorIndices[i]] = sensorValue;
            fingerSensorSum += sensorValue;
        }

        float normalizedFlexion = Mathf.Clamp01(NormalizeSensorValue(fingerSensorSum, rawmin, rawmax));

        if (isFingerValEnabled)
        {
            float indexSensorSum = (glove.GetSensorScaled(indexSensors[0]) + glove.GetSensorScaled(indexSensors[1])) / 2f;
            float middleSensorSum = (glove.GetSensorScaled(middleSensors[0]) + glove.GetSensorScaled(middleSensors[1])) / 2f;
            float ringSensorSum = (glove.GetSensorScaled(ringSensors[0]) + glove.GetSensorScaled(ringSensors[1])) / 2f;
            float pinkySensorSum = (glove.GetSensorScaled(pinkySensors[0]) + glove.GetSensorScaled(pinkySensors[1])) / 2f;

            // How many fingers be uesd
            //float FINGERVAL = (indexSensorSum + middleSensorSum + ringSensorSum + pinkySensorSum) / 4f;
            //float FINGERVAL = (indexSensorSum + middleSensorSum + ringSensorSum ) / 3f;
            //float FINGERVAL = (middleSensorSum + ringSensorSum + pinkySensorSum) / 3f;
            //float FINGERVAL = (indexSensorSum + middleSensorSum + pinkySensorSum) / 3f;
            //glove02 pinky
            float FINGERVAL = ( indexSensorSum  + middleSensorSum ) / 2f;
            //glove01 index
            //float FINGERVAL = (middleSensorSum  + pinkySensorSum ) / 2f;
            //float FINGERVAL = (indexSensorSum  + pinkySensorSum ) / 2f;
            //float FINGERVAL = indexSensorSum;
            //float FINGERVAL = pinkySensorSum;


            for (int i = 0; i < fingerBones.Length; i++)
            {
                float fixedThreshold = GetThresholdForFinger(fingerIndex, i, dynamicThreshold1, dynamicThreshold2);
                float dynamicThreshold = GetDynamicThreshold(fingerIndex, i);
                float combinedThreshold = Mathf.Max(fixedThreshold, dynamicThreshold);

                if (Mathf.Abs(FINGERVAL) < combinedThreshold)
                {
                    FINGERVAL = 0f;
                }

                if (Mathf.Abs(FINGERVAL) < sensorDeadZones[sensorIndices[0]])
                {
                    FINGERVAL = 0f;
                }

                float averageFlex = FINGERVAL * GetMaxFlexAngleForFinger(fingerIndex, i);

                Quaternion newRotation = initialRotations[i] * Quaternion.Euler(averageFlex, 0f, 0f);
                flexQueue[i].Enqueue(newRotation);

                if (flexQueue[i].Count > delayFrames)
                {
                    Quaternion oldFlex = flexQueue[i].Dequeue();
                    fingerBones[i].transform.localRotation = oldFlex;
                }
            }
        }
        else
        {
            for (int i = 0; i < fingerBones.Length; i++)
            {
                float sensorValue = sensorValueDict[sensorIndices[i]];

                float fixedThreshold = GetThresholdForFinger(fingerIndex, i, dynamicThreshold1, dynamicThreshold2);
                float dynamicThreshold = GetDynamicThreshold(fingerIndex, i);
                float combinedThreshold = Mathf.Max(fixedThreshold, dynamicThreshold);

                if (Mathf.Abs(sensorValue) < combinedThreshold)
                {
                    sensorValue = 0f;
                }

                if (Mathf.Abs(sensorValue) < sensorDeadZones[sensorIndices[0]])
                {
                    sensorValue = 0f;
                }

                float averageFlex = sensorValue * GetMaxFlexAngleForFinger(fingerIndex, i);

                Quaternion newRotation = initialRotations[i] * Quaternion.Euler(averageFlex, 0f, 0f);
                flexQueue[i].Enqueue(newRotation);

                if (flexQueue[i].Count > delayFrames)
                {
                    Quaternion oldFlex = flexQueue[i].Dequeue();
                    fingerBones[i].transform.localRotation = oldFlex;
                }
            }
        }
    }



    private float GetThresholdForFinger(int fingerIndex, int boneIndex, float threshold1, float threshold2)
    {
        float threshold = (boneIndex == 0) ? threshold1 : threshold2;
        return threshold;
    }

    private float GetDynamicThreshold(int fingerIndex, int boneIndex)
    {
        float[] dynamicThresholds = null;
        switch (fingerIndex)
        {
            case 0:
                dynamicThresholds = indexDynamicThresholds;
                break;
            case 1:
                dynamicThresholds = middleDynamicThresholds;
                break;
            case 2:
                dynamicThresholds = ringDynamicThresholds;
                break;
            case 3:
                dynamicThresholds = pinkyDynamicThresholds;
                break;
        }

        if (dynamicThresholds != null && boneIndex >= 0 && boneIndex < dynamicThresholds.Length)
        {
            return dynamicThresholds[boneIndex];
        }

        return 0.0f;
    }

    private float GetMaxFlexAngleForFinger(int fingerIndex, int boneIndex)
    {
        float[] maxFlexArray = null;
        switch (fingerIndex)
        {
            case 0:
                maxFlexArray = indexMaxFlexAngles;
                break;
            case 1:
                maxFlexArray = middleMaxFlexAngles;
                break;
            case 2:
                maxFlexArray = ringMaxFlexAngles;
                break;
            case 3:
                maxFlexArray = pinkyMaxFlexAngles;
                break;
        }

        if (maxFlexArray != null && boneIndex >= 0 && boneIndex < maxFlexArray.Length)
        {
            return maxFlexArray[boneIndex];
        }

        return 0.0f;
    }

    private float ApplyDeadZone(float value, float deadZone)
    {
        if (Mathf.Abs(value) < deadZone)
        {
            return 0f; // Set it to zero if it's within the dead zone
        }
        return value;
    }

    void LogSensorData()
    {

        // Get the current real-world time and format it
        System.DateTime dateTimeNow = System.DateTime.Now;
        string formattedRealWorldTime = dateTimeNow.ToString("yyyy-MM-dd-HH:mm:ss:fff");

        List<float> sensorValues = new List<float>();
        List<float> avgSensorValues = new List<float>();

        foreach (int sensor in sensorValueDict.Keys)
        {
            float rawValue = sensorValueDict[sensor];
            sensorValues.Add(rawValue);
        }

        /* for debug show sensor values
        for (int i = 0; i < sensorValues.Count; i ++)
        {
            UnityEngine.Debug.Log("the sensor index in the list " + i + ":" + sensorValues[i]);
         }
        */
        
        for (int i = 0; i < sensorValues.Count; i += 2)
        {
            float avg = (sensorValues[i] + sensorValues[i + 1])/2;
            avgSensorValues.Add(avg);
        }
        float totalAvgSensorValues = avgSensorValues.Sum()/avgSensorValues.Count;
        totalAvgSensorValuesList.Add(totalAvgSensorValues);
        totalSensorValuesTimeList.Add(Time.time);

        //UnityEngine.Debug.Log("the total value after the average: " + totalAvgSensorValues);
        //UnityEngine.Debug.Log("the total list number: " + totalAvgSensorValuesList.Count);


        // Log frame count and time in milliseconds
        //csvContent.AppendLine(Time.frameCount + ";" + (Time.time) + ";" + (Time.deltaTime) + ";" + string.Join(";", sensorValues));

        // Append data to commonCsvContent
        // UnityEngine.Debug.Log("Size of sensorValues: " + sensorValues.Count);
        commonCsvContent.AppendLine(GameObjectName + ";" + Time.frameCount + ";" + (Time.time) + ";" + (Time.deltaTime) + ";" + (formattedRealWorldTime) + ";" + string.Join(";", sensorValues) + ";" + (rawmax) + ";" + (rawmin) + ";" + (totalAvgSensorValues));
        commonCsvContentOutput.AppendLine(GameObjectName + ";" + Time.frameCount + ";" + (Time.time) + ";" + (Time.deltaTime) + ";" + (formattedRealWorldTime) + ";" + string.Join(";", sensorValues) + ";" + (rawmax) + ";" + (rawmin) + ";" +(totalAvgSensorValues));
        //commonCsvContent.AppendLine();
    }

    void ClearCsvContentOutput()
    {
        // Check if there is at least one line in the StringBuilder
        if (commonCsvContentOutput.Length > 0)
        {
            commonCsvContentOutput.Clear();
        }
    }




    public void RevertToInitialState()
    {
        RevertFingerToInitialState(indexFingerBones, indexInitialRotations);
        RevertFingerToInitialState(middleFingerBones, middleInitialRotations);
        RevertFingerToInitialState(ringFingerBones, ringInitialRotations);
        RevertFingerToInitialState(pinkyFingerBones, pinkyInitialRotations);
    }

    public void RevertFingerToInitialState(GameObject[] fingerBones, Quaternion[] rotations)
    {
        for (int i = 0; i < fingerBones.Length; i++)
        {
            fingerBones[i].transform.localRotation = rotations[i];
        }
    }

    void OnApplicationQuit()
    {
        if (glove != null && glove.IsOpen())
        {
            //string savePath = @"D:\logs\singleHand_test"; // Specify the desired save path
            // check the folder, whether it is exist
            /*
            if (!Directory.Exists(savePath))
            {
                Directory.CreateDirectory(savePath);
            }
            */

            //string fileName = "flexion_values_" + gameObject.name + ".csv"; // File name generation as before
            //string filePath = Path.Combine(savePath, fileName);
            //File.WriteAllText(filePath, csvContent.ToString());
            //Debug.Log("CSV file saved at " + filePath);


            /*
            string commonFilePath = Path.Combine(savePath, "common_flexion_values.csv");
            File.WriteAllText(commonFilePath, commonCsvContent.ToString());

            string commonTmpFilePath = Path.Combine(savePath, "common_flexion_values_tmp.csv");
            File.WriteAllText(commonTmpFilePath, commonCsvContentOutput.ToString());
            */
            
            
            //UnityEngine.Debug.Log("Common CSV file saved at " + commonFilePath);

            //string commonTxtFilePath = Path.Combine(savePath, "common_flexion_values.txt");
            //File.WriteAllText(commonTxtFilePath, commonCsvContent.ToString());
            //Debug.Log("Common TXT file saved at " + commonTxtFilePath);

            /*
            // Save the max and min calibration values to a separate CSV and TXT file
            string calibrationFilePath = Path.Combine(savePath, "calibration_values.csv");
            //string calibrationTxtFilePath = Path.Combine(savePath, "calibration_values.txt");
            StringBuilder calibrationCsvContent = new StringBuilder();

            // Add column headers for the minimum and maximum values
            calibrationCsvContent.AppendLine("GameObject;MaxValue;MinValue");

            foreach (var entry in maxMinCalibrationValues)
            {
                calibrationCsvContent.AppendLine(entry.Key + ";" + entry.Value.max + ";" + entry.Value.min);
            }

            File.WriteAllText(calibrationFilePath, calibrationCsvContent.ToString());
            //UnityEngine.Debug.Log("Calibration CSV file saved at " + calibrationFilePath);

            //File.WriteAllText(calibrationTxtFilePath, calibrationCsvContent.ToString());
            //Debug.Log("Calibration TXT file saved at " + calibrationTxtFilePath);
            */
            
            glove.Close();
        }
    }


    private void InitializeSensorDeadZones(int[] sensorIndices, float[] deadZoneValues)
    {
        for (int i = 0; i < sensorIndices.Length; i++)
        {
            sensorDeadZones[sensorIndices[i]] = deadZoneValues[i];
        }
    }

    private void RecalibrateIfNeeded()
    {
        foreach (int sensor in sensorValueDict.Keys)
        {
            float sensorValue = sensorValueDict[sensor];

            // Check if the current sensor value exceeds the highest or lowest recorded flexions
            if (sensorValue < rawmin)
            {
                rawmin = sensorValue;
            }
            if (sensorValue > rawmax)
            {
                rawmax = sensorValue;
            }
        }
    }
}

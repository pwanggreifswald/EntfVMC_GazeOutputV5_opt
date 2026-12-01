using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class ScoreCaculator2 : MonoBehaviour
{
    public DotController dotController;  // read the list of the frameInfo
    public GloveHandInteraction gloveHandInteraction; // read the list of the handinfo
    public Manager01 delayFramesReference;      // read the current delay
    private List<DotController.FrameInfo> copiedFrameInfoList = new List<DotController.FrameInfo>();
    private List<float> copiedSensorValues = new List<float>();
    private List<float> copiedTimeList = new List<float>();
    private int delayFrames;
    //private int frameCounter = 0;
    //private int frameCounterStop = 500;


    [HideInInspector] public float score = 0f;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
        /*
        // demo for online caculator 
        frameCounter++;

        // Check if 500 frames have passed
        if (frameCounter >= frameCounterStop)
        {
            // Output message
            UnityEngine.Debug.Log("500 frames passed");

            // Reset the frame counter
            frameCounter = 0;
        }
        */
    
    }

    void OnDisable()
    {
        // readout the dot amplitude
        copiedFrameInfoList.AddRange(dotController.frameInfoList);
        List<float> dotAmplitude = new List<float>();
        List<float> NdotAmplitude = new List<float>();
        List<float> InvNdotAmplitude = new List<float>();
        foreach (DotController.FrameInfo frameInfo in copiedFrameInfoList)
        {
            dotAmplitude.Add(frameInfo.amplitude);
        }

        List<float> dotTime = new List<float>();
        foreach (DotController.FrameInfo frameInfo in copiedFrameInfoList)
        {
            dotTime.Add(frameInfo.time);
        }

        // readout the hand amplitude
        copiedSensorValues = gloveHandInteraction.totalAvgSensorValuesList;
        copiedTimeList = gloveHandInteraction.totalSensorValuesTimeList;
        delayFrames = delayFramesReference.currentHandDelay;

       

        //UnityEngine.Debug.Log($"hand data length: {copiedSensorValues.Count} !");
        //UnityEngine.Debug.Log($"hand data first: {copiedSensorValues[0]} !");


        //UnityEngine.Debug.Log($"hand data time vector length: {copiedSensorValues.Count} !");
        //UnityEngine.Debug.Log($"dot data length: {dotAmplitude.Count} !");

        // note that the caculation is inaccuracy due to the flateration of the time sampling in hand

        // creadte a dummy hand amplitude
        //List<float> handAmplitude = CreateDummyHand(dotAmplitude.Count, 0.1f);


        // caculate the mean square error.  // note that the caculation is inaccuracy due to the flateration of the time sampling in hand
        // inverse normalize the ball amplitude
        //float maxSize = 0.05f;
        //float changeRate = 1f; 
        //float minSize = (1f - changeRate) * maxSize;
        NdotAmplitude = DoNorm(dotAmplitude, 0f, 0.05f);
        InvNdotAmplitude = NdotAmplitude.Select(x => 1f - x).ToList();
        // normalize the sensor amplitude
        float minSize = Mathf.Min(copiedSensorValues.ToArray());
        float maxSize = Mathf.Max(copiedSensorValues.ToArray());
        Debug.Log("min sensor amplitude: " + minSize);
        Debug.Log("max sensor amplitude:" + maxSize);
        copiedSensorValues = DoNorm(copiedSensorValues, minSize, maxSize);
        
        
        // for debug ball amplitue
        /*for (int i = 0; i < InvNdotAmplitude.Count; i++)
        {
            // Print out the float value to the console
            Debug.Log("Ball value at index " + i + ": " + InvNdotAmplitude[i]);
        }*/
        
        
        //score = CalculateMSE(InvNdotAmplitude, copiedSensorValues);
        
        // re-match vh to ball
        //Debug.Log("ball length: "  + InvNdotAmplitude.Count);
        //Debug.Log("sensor data length: " + copiedSensorValues.Count);
        //InvNdotAmplitude = InvNdotAmplitude.GetRange(delayFrames,InvNdotAmplitude.Count-delayFrames);
        //copiedSensorValues = copiedSensorValues.GetRange(0, copiedSensorValues.Count-delayFrames);
        //Debug.Log("ball length after: "  + InvNdotAmplitude.Count);
        //Debug.Log("sensor data length after: " + copiedSensorValues.Count);
        // new score cauclator
        
        if (InvNdotAmplitude.Count >= 100)
        {
            InvNdotAmplitude = InvNdotAmplitude.GetRange(100,InvNdotAmplitude.Count-100);  // remove first 1s
            int startIdx = 100-delayFrames;
            int endIdx = copiedSensorValues.Count-delayFrames;
            int newCount = endIdx-startIdx;
            copiedSensorValues = copiedSensorValues.GetRange(startIdx, newCount);
            //Debug.Log("ball length after: "  + InvNdotAmplitude.Count);
            //Debug.Log("sensor data length after: " + copiedSensorValues.Count);
        }
        
        //UnityEngine.Debug.Log($"vector length1: {InvNdotAmplitude.Count} !");
        //UnityEngine.Debug.Log($"vector length2: {copiedSensorValues.Count} !");
        
        // debug show the copiedSensorValues
        /*for (int i = 0; i <copiedSensorValues.Count; i++)
        {
            // Print out the float value to the console
            Debug.Log("Sensor value at index " + i + ": " + copiedSensorValues[i]);
        }*/

        
        // demean the hand sensor value
        //copiedSensorValues = RemoveMean(copiedSensorValues);
        
        // compute score using MSE
        score = CalculateMSE(InvNdotAmplitude, copiedSensorValues);
        
        // score = CalculateMSE(dotAmplitude, handAmplitude);
        
        UnityEngine.Debug.Log($"current delayFrame: {delayFrames} !");
        UnityEngine.Debug.Log($"From SC2 Estimated Mean Square Error: {score} !");
    

        //UnityEngine.Debug.Log("number of frames: " + copiedFrameInfoList.Count);
        //PrintFrameInfoList();
        copiedFrameInfoList.Clear();
        copiedSensorValues.Clear();
        copiedTimeList.Clear();
    }



    private List<float> CreateDummyHand(int length, float value)
    {
        List<float> handList = new List<float>(length);
        for (int i = 0; i < length; i++)
        {
            handList.Add(value);
        }
        return handList;
    }


    private List<float> RemoveMean(List<float> inputList)
    {
        if (inputList != null && inputList.Count > 0)
        {
            // Calculate the mean value
            float sum = 0f;
            foreach (float number in inputList)
            {
                sum += number;
            }
            float mean = sum / inputList.Count;

            // Print the mean value
            UnityEngine.Debug.Log("Mean value: " + mean);

            // Demean the list
            List<float> demeanedList = new List<float>();
            foreach (float number in inputList)
            {
                demeanedList.Add(number - mean);
            }
        
        
            return demeanedList;
        }
        else
        {
            return inputList;
        }
    }
    
    
    private float CalculateMSE(List<float> actual, List<float> predicted)
    {

        float sumSquaredDifference = 0f;

        for (int i = 0; i < Mathf.Min(actual.Count, predicted.Count); i++)
        {
            float difference = actual[i] - predicted[i];
            sumSquaredDifference += difference * difference;
        }

        float meanSquaredDifference = sumSquaredDifference / Mathf.Min(actual.Count, predicted.Count);

        return meanSquaredDifference;
    }

    
    
    
    
    
    private List<float> DoNorm(List<float> data, float minValue, float maxValue)
    {
        List<float> NormData = new List<float>();

        for (int i = 0; i < data.Count; i++)
        {
            float normalizedValue = (data[i] - minValue) / (maxValue - minValue);
            NormData.Add(normalizedValue);
        }

        return NormData;
    }


    /* fix this part later
    private List<float> InterpolateData(List<float> oldTime, List<float> oldData, List<float> newTime)
    {
        List<float> newData = new List<float>();

        for (int i = 0; i < newTime.Count; i++)
        {
            // Find the indices of the two nearest oldTime values
            int index1 = FindIndexForTime(oldTime, newTime[i]);
            int index2 = Mathf.Min(index1 + 1, oldTime.Count - 1);

            // Perform linear interpolation
            float t = Mathf.InverseLerp(oldTime[index1], oldTime[index2], newTime[i]);
            float interpolatedValue = Mathf.Lerp(oldData[index1], oldData[index2], t);

            // Add the interpolated value to the new data list
            newData.Add(interpolatedValue);
        }

        return newData;
    }

    private int FindIndexForTime(List<float> times, float targetTime)
    {
        // Find the index of the nearest time value
        int index = times.BinarySearch(targetTime);

        // If the exact match is not found, adjust the index
        if (index < 0)
        {
            index = ~index;

            // Adjust the index if the target time is smaller than all elements
            if (index == 0)
            {
                index = 0;
            }
            else if (index == times.Count)
            {
                index = times.Count - 1;
            }
            else
            {
                // Get the index of the closest lower value
                float lowerValue = times[index - 1];
                float upperValue = times[index];
                index = (targetTime - lowerValue < upperValue - targetTime) ? index - 1 : index;
            }
        }

        return Mathf.Clamp(index, 0, times.Count - 1);
    }
    */

}

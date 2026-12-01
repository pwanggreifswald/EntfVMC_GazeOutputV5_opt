//using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System.Text;
using System.Diagnostics;
using TMPro;

public class DataOutputManager : MonoBehaviour
{

    public DotController dotController;  // read the list of the frameInfo (ball)
    public GloveHandInteraction gloveHandInteraction; // read the list of the handinfo
    public GazeManager gazeManager;    // read eye tracker information
    private List<DotController.FrameInfo> copiedFrameInfoList = new List<DotController.FrameInfo>();
    private StringBuilder copiedHandInfoString = new StringBuilder();
    private List<GazeManager.GazeInfo> copiedGazeInfoList = new List<GazeManager.GazeInfo>();
    private int[] indexSensors;
    private int[] middleSensors;
    private int[] ringSensors;
    private int[] pinkySensors;
    //private int saveCounter = 0;

    /*
    public class FrameInfo 
    {
        public int frame;
        public float time;
        public string realWorldTime;
        public float amplitude;
    }

    // List to store frame information
    public List<FrameInfo> PrintframeInfoList = new List<FrameInfo>();
    */
 
    private string fileNameDot;
    private string fileNameHand;
    private string fileNameGaze;
    
    private string filePathDot;
    private string filePathHand;
    private string filePathGaze;

    private string filePath; //= @"D:\Logs\Dotlog"; // Default Path


    public TMP_InputField ExperimentordnerInput;
    public TMP_InputField ParticipantnumberInput;


    // Start is called before the first frame update
    void Start()
    {
        indexSensors = gloveHandInteraction.indexSensors;
        middleSensors = gloveHandInteraction.middleSensors;
        ringSensors = gloveHandInteraction.ringSensors;
        pinkySensors = gloveHandInteraction.pinkySensors;
        // Combine the default directory and file name
        //UpdateFilePath();

    }



    void OnDisable()
    {
        UpdateFilePath();

        copiedFrameInfoList.AddRange(dotController.frameInfoList);
        copiedHandInfoString = gloveHandInteraction.commonCsvContentOutput;
        copiedGazeInfoList.AddRange(gazeManager.gazeInfoList);

        // Copy data from the gaze manager before it gets cleared
        //copiedGazeInfoList = new List<GazeManager.GazeInfo>(gazeManager.gazeInfoList);

        UnityEngine.Debug.Log("number of frames read from DataOutputManager: " + copiedGazeInfoList.Count);
        //PrintGazeInfoList();

        //UnityEngine.Debug.Log("number of frames: " + copiedFrameInfoList.Count);
        //PrintFrameInfoList();
        SaveFrameInfoToCSV();
        SaveHandInfoToCSV();
        SaveGazeInfoToCSV();
        /* for debug save times
        saveCounter++;
        if (saveCounter == 1)
        {
            PrintFrameInfoList();
        }
        UnityEngine.Debug.Log($"file is saved from Manager: {saveCounter} times ");
        */

        gazeManager.ClearGazeData();

        copiedFrameInfoList.Clear();
        copiedHandInfoString = new StringBuilder();  //new add
        copiedGazeInfoList.Clear();
    }

    // set file name
    private void UpdateFilePath()
    {
        filePath = ExperimentordnerInput.text;
        
        fileNameDot = ParticipantnumberInput.text + "_FrameInfoFromManager.csv";
        fileNameHand = ParticipantnumberInput.text + "_HandInfoFromManager.csv";
        fileNameGaze = ParticipantnumberInput.text + "_GazeInfoFromManager.csv";

        filePathDot = Path.Combine(filePath, fileNameDot);
        filePathHand = Path.Combine(filePath, fileNameHand);
        filePathGaze = Path.Combine(filePath, fileNameGaze);
    }

    private void PrintFrameInfoList()
    {
        foreach (DotController.FrameInfo frameInfo in copiedFrameInfoList)
        {
            UnityEngine.Debug.Log($"FrameNumber: {frameInfo.frame}; Time: {frameInfo.time}; RealWorldTime: {frameInfo.realWorldTime}; Amplitude: {frameInfo.amplitude}");
        }
    }

    private void PrintGazeInfoList()
    {
        foreach (GazeManager.GazeInfo gazeInfo in copiedGazeInfoList)
        {
            UnityEngine.Debug.Log($"Time: {gazeInfo.time}; RealWorldTime: {gazeInfo.realWorldTime}; BPOGX: {gazeInfo.bpoGX}; BPOGY: {gazeInfo.bpoGY}; BPOGV: {gazeInfo.bpoGV}");
        }
    }


    private void SaveGazeInfoToCSV()
    {
        using (StreamWriter writer = File.AppendText(filePathGaze))
        {
            if (writer.BaseStream.Length == 0)
            {
                writer.WriteLine("BlockId;Time;realWorldTime;BPOGX;BPOGY;BPOGV;LPD;LPS;LPV;RPD;RPS;RPV");
                writer.WriteLine();
            }

            foreach (GazeManager.GazeInfo gazeInfo in copiedGazeInfoList)
            {
                string line = string.Format("{0};{1};{2};{3};{4};{5};{6};{7};{8};{9};{10};{11}",
                    gazeInfo.blockId, gazeInfo.time, gazeInfo.realWorldTime, gazeInfo.bpoGX, gazeInfo.bpoGY, gazeInfo.bpoGV,
                    gazeInfo.lpd, gazeInfo.lps, gazeInfo.lpv, gazeInfo.rpd, gazeInfo.rps, gazeInfo.rpv);
                writer.WriteLine(line);
            }

            writer.WriteLine();
        }
    }


    private void SaveFrameInfoToCSV()
    {
   
        // Create or append to the CSV file
        using (StreamWriter writer = File.AppendText(filePathDot))
        {
            // Write header if the file is newly created
            if (writer.BaseStream.Length == 0)
            {
                writer.WriteLine("Frame;Time;RealWorldTime;Amplitude");
                writer.WriteLine();
            }

            // Write each FrameInfo entry as a new line in the CSV file
            foreach (DotController.FrameInfo frameInfo in copiedFrameInfoList)
            {
                string line = string.Format("{0};{1};{2};{3}",
                    frameInfo.frame, frameInfo.time, frameInfo.realWorldTime, frameInfo.amplitude);
                writer.WriteLine(line);
            }

            // add a blanck line at the end
            writer.WriteLine();

        }
  
    }

    private void SaveHandInfoToCSV()
    {
 
        // Create or append to the CSV file
        using (StreamWriter writer = File.AppendText(filePathHand))
        {
            
            // Check for null sensor lists
            if (indexSensors == null || middleSensors == null || ringSensors == null || pinkySensors == null)
            {
                UnityEngine.Debug.Log("One or more sensor lists are null");
                return;
            }
            
            // Write header if the file is newly created
            if (writer.BaseStream.Length == 0)
            {
                writer.WriteLine("GameObject;FrameNumber;Time;deltaTime;RealWorldTime;" +
                "Index_" + string.Join(";Index_", indexSensors) + ";" +
                "Middle_" + string.Join(";Middle_", middleSensors) + ";" +
                "Ring_" + string.Join(";Ring_", ringSensors) + ";" +
                "Pinky_" + string.Join(";Pinky_", pinkySensors) + ";" + "MaxCalibration" + ";" +
                "MinCalibration" + ";" + "Sensor Avg");
                writer.WriteLine();
            }

            writer.WriteLine(copiedHandInfoString);  // already added a blank line at the end

        }

    }

}

using UnityEngine;
using System;
using System.IO.Ports;
using System.Threading;

public class TriggerBoxUnitySpace : MonoBehaviour
{

    //public SerialPort TriggerBox = new SerialPort("COM6", 2000000);

    private bool sendPulse = false;


    public string comPort = "COM5";
    public int baudRate = 2000000;

    private SerialPort TriggerBox;

    void Start()
    {
        TriggerBox = new SerialPort(comPort, baudRate);
        TriggerBox.ReadTimeout = 5000;
        TriggerBox.Open();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            sendPulse = true;
        }

        if (sendPulse)
        {
            SendTTL();
            sendPulse = false;
        }
    }
    private void SendTTL()
    {
        byte[] data = { 0x01 }; // Set Bit 0
        TriggerBox.Write(data, 0, 1);
        Thread.Sleep(10); // Maintain the signal for a short period

        data[0] = 0x00; // Reset Bit 0
        TriggerBox.Write(data, 0, 1);

        // Add a small delay to allow data to loop back
        Thread.Sleep(10);

        // Read the buffer
        if (TriggerBox.BytesToRead > 0)
        {
            byte[] buffer = new byte[TriggerBox.BytesToRead];
            TriggerBox.Read(buffer, 0, buffer.Length);
            Debug.Log("Data received: " + BitConverter.ToString(buffer));
        }
        else
        {
            Debug.Log("No data was read.");
        }

        Debug.Log("TTL pulse sent!");
    }
    /*
    private void SendTTL()
    {
        byte[] data = { 0x01 }; // Set Bit 0
        TriggerBox.Write(data, 0, 1);
        Thread.Sleep(10); // Maintain the signal for a short period

        data[0] = 0x00; // Reset Bit 0
        TriggerBox.Write(data, 0, 1);

        Debug.Log("TTL pulse sent!");
    }

    void OnApplicationQuit()
    {
        if (TriggerBox.IsOpen)
        {
            TriggerBox.Close();
        }
    }*/
}

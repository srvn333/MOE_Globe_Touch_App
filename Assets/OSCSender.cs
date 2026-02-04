using UnityEngine;
using extOSC;

public class OSCSender : MonoBehaviour
{
    public OSCTransmitter transmitter;

    public void ApplyConfig()
    {
        if (transmitter == null)
        {
            Debug.LogError("OSCTransmitter not assigned!");
            return;
        }

        if (string.IsNullOrEmpty(OSCTextConfigLoader.OscIP))
        {
            Debug.LogError("OSC IP not loaded from config!");
            return;
        }

        transmitter.RemoteHost = OSCTextConfigLoader.OscIP;
        transmitter.RemotePort = OSCTextConfigLoader.OscPort;

        Debug.Log($"OSC Transmitter configured → {transmitter.RemoteHost}:{transmitter.RemotePort}");
    }

    public void SendTrigger(int index)
    {
        if (transmitter == null)
        {
            Debug.LogError("OSCTransmitter missing!");
            return;
        }

        if (index < 0 || index >= OSCTextConfigLoader.Triggers.Count)
        {
            Debug.LogError($"Invalid trigger index: {index}");
            return;
        }

        var message = new OSCMessage(OSCTextConfigLoader.Triggers[index]);
        message.AddValue(OSCValue.Int(1)); // Resolume expects 1

        transmitter.Send(message);
    }
}

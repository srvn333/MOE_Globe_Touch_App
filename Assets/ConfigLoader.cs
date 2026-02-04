using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class OSCTextConfigLoader : MonoBehaviour
{
    public static string OscIP;
    public static int OscPort;
    public static List<string> Triggers = new List<string>();

    void Awake()
    {
        LoadConfig();

        if (IsConfigValid())
            ApplyOSCSettings();
        else
            Debug.LogError("OSC CONFIG INVALID — transmitter NOT configured");
    }

    void LoadConfig()
    {
        Triggers.Clear();
        OscIP = null;
        OscPort = -1;

        string path = Path.Combine(Application.streamingAssetsPath, "config.txt");

        if (!File.Exists(path))
        {
            Debug.LogError("config.txt not found in StreamingAssets!");
            return;
        }

        string[] lines = File.ReadAllLines(path);
        bool readTriggers = false;

        foreach (string rawLine in lines)
        {
            string line = rawLine.Trim();

            if (string.IsNullOrEmpty(line) || line.StartsWith("#"))
                continue;

            if (line.StartsWith("OSC ADDRESS"))
            {
                OscIP = GetValue(line);
            }
            else if (line.StartsWith("OSC PORT"))
            {
                if (!int.TryParse(GetValue(line), out OscPort))
                {
                    Debug.LogError("Invalid OSC PORT value in config");
                    OscPort = -1;
                }
            }
            else if (line.StartsWith("TRIGGERS"))
            {
                readTriggers = true;
            }
            else if (readTriggers)
            {
                Triggers.Add(line);
            }
        }

        Debug.Log($"CONFIG READ → IP:{OscIP} PORT:{OscPort} TRIGGERS:{Triggers.Count}");
    }

    bool IsConfigValid()
    {
        if (string.IsNullOrEmpty(OscIP))
        {
            Debug.LogError("OSC ADDRESS missing in config");
            return false;
        }

        if (OscPort <= 0)
        {
            Debug.LogError("OSC PORT missing or invalid in config");
            return false;
        }

        if (Triggers.Count == 0)
        {
            Debug.LogError("No TRIGGERS found in config");
            return false;
        }

        return true;
    }

    void ApplyOSCSettings()
    {
        OSCSender sender = FindObjectOfType<OSCSender>();

        if (sender == null)
        {
            Debug.LogError("OSCSender not found — cannot apply OSC config");
            return;
        }

        sender.ApplyConfig();
    }

    string GetValue(string line)
    {
        int index = line.IndexOf(':');
        return index >= 0 ? line.Substring(index + 1).Trim() : null;
    }
}

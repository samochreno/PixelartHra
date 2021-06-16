using UnityEngine;

public class ConsoleToGUI : MonoBehaviour
{
    private static string myLog = "";
    private string output;
    private string stack;
     
    private void OnEnable()
    {
        Application.logMessageReceived += Log;
    }
     
    private void OnDisable()
    {
        Application.logMessageReceived -= Log;
    }
     
    public void Log(string logString, string stackTrace, LogType type)
    {
        output = logString;
        stack = stackTrace;
        myLog = output + "\n" + myLog;
        if (myLog.Length > 5000)
        {
            myLog = myLog.Substring(0, 4000);
        }
    }
     
    private void OnGUI()
    {
        {
            myLog = GUI.TextArea(new Rect(15, 15, Screen.width - Screen.width / 4, Screen.height / 10), myLog);
        }
    }
}
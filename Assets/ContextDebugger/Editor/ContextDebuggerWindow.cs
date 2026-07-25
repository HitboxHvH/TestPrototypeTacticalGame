using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

public class ContextDebuggerWindow : EditorWindow
{   
    //Old stable console

    private Vector2 scrollPos;
    private int selectedTab = 0;
    private string[] tabNames = new string[0];

    [MenuItem("Window/Context Debugger")]
    public static void ShowWindow()
    {
        var window = GetWindow<ContextDebuggerWindow>();
        window.titleContent = new GUIContent("Context Debugger", EditorGUIUtility.FindTexture("d_UnityEditor.ConsoleWindow"));
    }

    void OnGUI()
    {
        tabNames = new string[GameLogger.objectLogs.Keys.Count];
        GameLogger.objectLogs.Keys.CopyTo(tabNames, 0);

        if (tabNames.Length == 0)
        {
            GUILayout.Label("Логов нет", EditorStyles.boldLabel);
            return;
        }

        selectedTab = GUILayout.Toolbar(selectedTab, tabNames);

        if (GUILayout.Button("Очистить"))
        {
            GameLogger.Clear();
            selectedTab = 0;
        }

        EditorGUILayout.Space();

        scrollPos = EditorGUILayout.BeginScrollView(scrollPos);

        string currentObject = tabNames[selectedTab];
        foreach (string log in GameLogger.objectLogs[currentObject])
        {
            GUILayout.Label(log);
        }

        EditorGUILayout.EndScrollView();
    }
}

using UnityEngine;
using UnityEditor;

public class ContextConsole : EditorWindow
{
    /* Hitbox:
    Контекстное окно для отображения логов
    To do: Есть такой интересный вопрос считается ли это дебаггером или нет?
    */

    [MenuItem("Window/Context Console")]
    public static void ShowWindow() // Можно ренеймить
    {
        var window = GetWindow<ContextConsole>();
        window.titleContent = new GUIContent("Context Console", EditorGUIUtility.FindTexture("d_UnityEditor.ConsoleWindow"));
    }



    void OnGUI()
    {   
        //EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);


        GUI.Button(new Rect(0, 0, 50, 25), "Test");

        //To do: Интересный вопрос сам инструмент делает какие то логи?
        //GUILayout.Button("Кнопка");
        if (GUI.Button(new Rect(50, 0, 50, 25), "Clear")) //new Rect (x, y, width, height)
        {
            Debug.Log("ContextConsole: Нажата кнопка по имени кнопка.");
        }

        GUI.Button(new Rect(100, 0, 50, 25), "Test");
    }
}

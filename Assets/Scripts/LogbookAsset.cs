using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

[CreateAssetMenu(fileName = "LogbookAsset", menuName = "OdysseyProject/LogbookAsset", order = 0)]
public class LogbookAsset : ScriptableObject {
    [SerializeReference]
    public Logbook.LogbookAction[] actions = new Logbook.LogbookAction[0];
}

#if UNITY_EDITOR

[CustomEditor(typeof(LogbookAsset))]
public class LogbookAssetEditor : Editor {
    public override void OnInspectorGUI() {
        LogbookAsset logbook = (LogbookAsset)target;

        for (int i = 0; i < logbook.actions.Length; i++)
        {
            Logbook.LogbookAction action = logbook.actions[i];

            if(action == null) logbook.actions[i] = Logbook.LogbookAction.CreateNewOfType(Logbook.LogbookAction.LogbookActionType.Text);
        }

        DrawDefaultInspector();
    }
}

#endif
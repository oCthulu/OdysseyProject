using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class Logbook : MonoBehaviour
{
    public static Logbook instance;

    [System.Serializable]
    public abstract class LogbookAction{
        public static Logbook logbook {get => Logbook.instance;}

        public enum LogbookActionType
        {
            Text,
            AwaitNextButton,
            LoadScene
        }

        public abstract void StartAction();
        public abstract void UpdateAction();
        public abstract bool EndAction();
        public abstract bool IsDone();
        public abstract bool Skip();

        public abstract LogbookActionType GetActionType();

        #if UNITY_EDITOR
        public abstract void DrawEditor(Rect pos, SerializedProperty property);
        public abstract float GetEditorHeight();

        public bool editorExpanded;
        #endif


        public static LogbookAction CreateNewOfType(LogbookActionType type){
            switch(type){
                case LogbookActionType.Text:
                    return new TextLogbookAction();
                case LogbookActionType.AwaitNextButton:
                    return new AwaitNextButtonLogbookAction();
                case LogbookActionType.LoadScene:
                    return new LoadSceneLogbookAction();
                default:
                    return new TextLogbookAction();
            }
        }
    }

    [System.Serializable]
    public class TextLogbookAction : LogbookAction{
        public override LogbookActionType GetActionType() {
            return LogbookActionType.Text;
        }

        public string text;
        public int curChar;

        public TextLogbookAction(string text = ""){
            this.text = text;
            curChar = 0;
        }

        public override void StartAction() {
            curChar = 0;
        }

        public override void UpdateAction()
        {
            Logbook.instance.text.text += text[curChar];
            curChar++;
        }

        public override bool EndAction()
        {
            return true;
        }

        public override bool IsDone()
        {
            return curChar >= text.Length;
        }

        public override bool Skip(){
            while(!IsDone()){
                UpdateAction();
            }

            return true;
        }

        #if UNITY_EDITOR

        public override void DrawEditor(Rect pos, SerializedProperty property){
            //add some padding
            pos.height -= 2;

            //draw textbox
            EditorStyles.textField.wordWrap = true;
            EditorStyles.textArea.stretchHeight = true;

            EditorGUI.BeginChangeCheck();

            text = EditorGUI.TextArea(pos, text);

            if(EditorGUI.EndChangeCheck()){
                EditorUtility.SetDirty(property.serializedObject.targetObject);
            }

            //EditorGUI.PropertyField(pos, property.FindPropertyRelative("text"), GUIContent.none);
        }

        public override float GetEditorHeight(){
            return 100 + 2;
        }

        #endif
    }

    [System.Serializable]
    public class AwaitNextButtonLogbookAction : LogbookAction{
        public override LogbookActionType GetActionType() {
            return LogbookActionType.AwaitNextButton;
        }
        
        bool isDone;
        [SerializeField]
        public bool clearText;
        [SerializeField]
        public string buttonText;

        public AwaitNextButtonLogbookAction(){
            clearText = true;
            buttonText = "Next";
        }

        public override void StartAction() {
            logbook.ShowButton(buttonText);
            logbook.button.onClick.AddListener(OnClick);
            isDone = false;
        }
        public override void UpdateAction() {}

        public override bool EndAction()
        {
            logbook.HideButton();
            logbook.button.onClick.RemoveListener(OnClick);
            return true;
        }

        public override bool IsDone()
        {
            return isDone;
        }

        public override bool Skip()
        {
            return false;
        }

        public void OnClick(){
            isDone = true;
            if(clearText) logbook.text.text = "";
        }

        #if UNITY_EDITOR
        public override void DrawEditor(Rect pos, SerializedProperty property){
            pos.height = 18;

            EditorGUI.PropertyField(pos, property.FindPropertyRelative("clearText"), new GUIContent("Clear Text"));
            pos.y += 20;

            EditorGUI.PropertyField(pos, property.FindPropertyRelative("buttonText"), new GUIContent("Button Label"));
        }

        public override float GetEditorHeight(){
            return 40;
        }
        #endif
    }

    [System.Serializable]
    public class LoadSceneLogbookAction : LogbookAction{
        public override LogbookActionType GetActionType() {
            return LogbookActionType.LoadScene;
        }
        
        bool isDone;
        [SerializeField]
        public int sceneIndex;
        [SerializeField]
        public string buttonLabel;

        public override void StartAction() {
            logbook.ShowButton(buttonLabel);
            logbook.button.onClick.AddListener(OnClick);
            isDone = false;
        }
        public override void UpdateAction() {}

        public override bool EndAction()
        {
            logbook.HideButton();
            logbook.button.onClick.RemoveListener(OnClick);
            return true;
        }

        public override bool IsDone()
        {
            return isDone;
        }

        public override bool Skip()
        {
            return false;
        }

        public void OnClick(){
            isDone = true;

            SceneTransition.instance.ChangeScene(sceneIndex);
        }

        #if UNITY_EDITOR
        public override void DrawEditor(Rect pos, SerializedProperty property){
            EditorGUI.PropertyField(new Rect(pos.x, pos.y, pos.width, 18), property.FindPropertyRelative("sceneIndex"), new GUIContent("Scene Index"));
            EditorGUI.PropertyField(new Rect(pos.x, pos.y + 20, pos.width, 18), property.FindPropertyRelative("buttonLabel"), new GUIContent("Button Label"));
        }

        public override float GetEditorHeight(){
            return 40;
        }
        #endif
    }

    public TextMeshProUGUI text;
    public Button button;
    public TextMeshProUGUI buttonText;

    public LogbookAction currentAction;

    //[SerializeReference]
    [HideInInspector]
    public LogbookAction[] actions = new LogbookAction[] {
        new TextLogbookAction(){
            text = "A critical error has occured."
        },
        new AwaitNextButtonLogbookAction(){
            clearText = true,
            buttonText = "Next"
        },
        new TextLogbookAction(){
            text = "You will now be brought back to the main menu"
        },
        new LoadSceneLogbookAction(){
            sceneIndex = 0,
            buttonLabel = "Go to menu"
        }
    };

    public Queue<LogbookAction> remainingActions;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        if (LogbookDataHolder.nextLogbookAsset != null)
        {
            actions = LogbookDataHolder.nextLogbookAsset.actions;
            LogbookDataHolder.nextLogbookAsset = null;
        }

        remainingActions = new Queue<LogbookAction>(actions);
        StartNextLogbookAction();
    }

    // Update is called once per frame
    void Update()
    {
        

        if(currentAction == null) return;

        currentAction.UpdateAction();

        if(Input.GetButtonDown("Skip")) currentAction.Skip();

        if(currentAction.IsDone()) StartNextLogbookAction();
    }

    public bool StartNextLogbookAction(){
        if(currentAction != null) currentAction.EndAction();

        if(remainingActions.Count == 0) {
            currentAction = null;
            return false;
        }

        LogbookAction action = remainingActions.Dequeue();
        currentAction = action;

        action.StartAction();

        return true;
    }

    public void ShowButton(string buttonLabel){
        buttonText.text = buttonLabel;
        button.gameObject.SetActive(true);
    }

    public void HideButton(){
        button.gameObject.SetActive(false);
    }
}


#if UNITY_EDITOR

[CustomPropertyDrawer(typeof(Logbook.LogbookAction), true)]
[CanEditMultipleObjects]
public class LogbookActionEditor : PropertyDrawer {

    Logbook.LogbookAction GetAction(SerializedProperty property){
        Object targetObject = property.serializedObject.targetObject;
        object obj = fieldInfo.GetValue(targetObject);

        if(obj == null) return null;

        Logbook.LogbookAction action = obj as Logbook.LogbookAction;
        if (obj.GetType().IsArray)
        {
            //get the characters between the brackets
            int indexA = property.propertyPath.IndexOf('[') + 1;
            int indexB = property.propertyPath.IndexOf(']');

            string chars = property.propertyPath.Substring(indexA, indexB - indexA);
            
            int index = int.Parse(chars);

            action = ((Logbook.LogbookAction[])obj)[index];
        }

        return action;
    }

    void SetAction(SerializedProperty property, Logbook.LogbookAction action){
        Object targetObject = property.serializedObject.targetObject;
        object obj = fieldInfo.GetValue(targetObject);

        if(obj == null) return;

        if (obj.GetType().IsArray)
        {
            //get the characters between the brackets
            int indexA = property.propertyPath.IndexOf('[') + 1;
            int indexB = property.propertyPath.IndexOf(']');

            string chars = property.propertyPath.Substring(indexA, indexB - indexA);
            
            int index = int.Parse(chars);

            ((Logbook.LogbookAction[])obj)[index] = action;
        }
        else{
            fieldInfo.SetValue(targetObject, action);
        }
    }

    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        Logbook.LogbookAction action = GetAction(property);
        if(action == null) return 0;

        if(action.editorExpanded){
            return 40 + action.GetEditorHeight();
        }

        return 20;
    }

    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        EditorGUI.BeginProperty(position, label, property);
        Object targetObject = property.serializedObject.targetObject;

        Logbook.LogbookAction action = GetAction(property);
        if(action == null) return;
            
        Rect pos = new Rect(position.x, position.y, position.width, 18);

        action.editorExpanded = EditorGUI.Foldout(pos, action.editorExpanded, label);

        if(action.editorExpanded){
            int dropdownType = (int)action.GetActionType();

            pos.y += 20;

            int newDropdownType = EditorGUI.Popup(pos, dropdownType, new[]{
                "Text",
                "Next Button",
                "Load Scene"
            });

            if(newDropdownType != dropdownType){
                Logbook.LogbookAction newAction = Logbook.LogbookAction.CreateNewOfType((Logbook.LogbookAction.LogbookActionType)newDropdownType);
                newAction.editorExpanded = action.editorExpanded;

                SetAction(property, newAction);
            }

            pos.y += 20;

            pos = new Rect(pos.x, pos.y, pos.width, position.height - 40);

            action.DrawEditor(pos, property);
        }
        EditorGUI.EndProperty();

        property.serializedObject.ApplyModifiedProperties();
    }
}

#endif
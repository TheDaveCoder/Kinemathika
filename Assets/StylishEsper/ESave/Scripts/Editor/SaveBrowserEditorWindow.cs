//***************************************************************************************
// Writer: Stylish Esper
//***************************************************************************************

#if UNITY_EDITOR
using Esper.ESave.Database;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace Esper.ESave.Editor
{
    public class SaveBrowserEditorWindow : EditorWindow
    {
        private Button refreshButton;
        private VisualElement saveButtonContent;
        private VisualElement saveTableContent;

        [MenuItem("Window/ESave/Save Browser")]
        public static void Open()
        {
            SaveBrowserEditorWindow wnd = GetWindow<SaveBrowserEditorWindow>();
            wnd.titleContent = new GUIContent("Save Browser");
        }

        private void CreateGUI()
        {
            minSize = new Vector2(500, 400);

            VisualElement root = rootVisualElement;
            var visualTree = AssetSearch.Find<VisualTreeAsset>("ESave", "Scripts/Editor/SaveBrowserEditorWindow.uxml");
            visualTree.CloneTree(root);

            refreshButton = root.Q<Button>("RefreshButton");
            saveButtonContent = root.Q<VisualElement>("SaveButtonContent");
            saveTableContent = root.Q<VisualElement>("SaveTableContent");

            ESaveSettingsEditorWindow.GetOrCreateSettings();

            refreshButton.clicked += Refresh;

            Refresh();
        }

        private void Refresh()
        {
            saveButtonContent.Clear();
            saveTableContent.Clear();

            if (!ESaveDatabase.IsConnected)
            {
                ESaveDatabase.Initialize();
            }

            var saves = ESaveDatabase.GetAllSaveStates();

            foreach (var save in saves)
            {
                var button = new ToolbarButton();
                button.AddToClassList("saveTableButton");
                button.text = $"Save {save.Id}";

                button.clicked += () =>
                {
                    if (!ESaveDatabase.IsConnected)
                    {
                        ESaveDatabase.Initialize();
                    }

                    saveTableContent.Clear();
                    var records = ESaveDatabase.GetAllData(save.TableName);

                    int space = 0;

                    foreach (var record in records)
                    {
                        var recordElement = new DataRecordElement(save, record);
                        recordElement.style.top = space;

                        saveTableContent.Add(recordElement);

                        space--;
                    }
                };

                saveButtonContent.Add(button);
            }
        }
    }
}
#endif
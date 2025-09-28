//***************************************************************************************
// Writer: Stylish Esper
//***************************************************************************************

#if UNITY_EDITOR
using Esper.ESave.Database;
using Esper.ESave.Encryption;
using Esper.ESave.Settings;
using System.IO;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace Esper.ESave.Editor
{
    [InitializeOnLoad]
    public class ESaveSettingsEditorWindow : EditorWindow
    {
        private const string alreadyShownKey = "com.stylishesper.esave.settings_shown";

        private TextField databaseNameField;
        private EnumField debugLogField;
        private Toggle logRuntimePathToggle;
        private EnumField encryptionMethodField;
        private TextField aesKeyField;
        private EnumField multithreadModeField;
        private Button generateKeyButton;
        private Button deleteAllSavesButton;
        private Button erasePlayerSettingsButton;
        private Button deleteEverythingButton;

        private ESaveSettings settings;

        private string previousDatabaseName;

        static ESaveSettingsEditorWindow()
        {
            EditorApplication.delayCall += ShowOnStartup;
        }

        private static void ShowOnStartup()
        {
            var isAlreadyShown = EditorPrefs.GetBool(alreadyShownKey, false);

            if (!isAlreadyShown)
            {
                Open();
                EditorPrefs.SetBool(alreadyShownKey, true);
            }

            EditorApplication.delayCall -= ShowOnStartup;
        }

        [MenuItem("Window/ESave/Settings")]
        public static void Open()
        {
            ESaveSettingsEditorWindow wnd = GetWindow<ESaveSettingsEditorWindow>();
            wnd.titleContent = new GUIContent("ESave Settings");
        }

        private void CreateGUI()
        {
            minSize = new Vector2(350, 350);

            VisualElement root = rootVisualElement;
            var visualTree = AssetSearch.Find<VisualTreeAsset>("ESave", "Scripts/Editor/ESaveSettingsEditorWindow.uxml");
            visualTree.CloneTree(root);

            databaseNameField = root.Q<TextField>("DatabaseNameField");
            debugLogField = root.Q<EnumField>("DebugLogField");
            logRuntimePathToggle = root.Q<Toggle>("LogRuntimePathToggle");
            encryptionMethodField = root.Q<EnumField>("EncryptionMethodField");
            aesKeyField = root.Q<TextField>("AESKeyField");
            multithreadModeField = root.Q<EnumField>("MultithreadModeField");
            generateKeyButton = root.Q<Button>("GenerateKeyButton");
            deleteAllSavesButton = root.Q<Button>("DeleteAllSavesButton");
            erasePlayerSettingsButton = root.Q<Button>("ErasePlayerSettingsButton");
            deleteEverythingButton = root.Q<Button>("DeleteEverythingButton");

            databaseNameField.RegisterCallback<FocusOutEvent>(x =>
            {
                SetupDatabase(previousDatabaseName, settings.databaseName);
                previousDatabaseName = settings.databaseName;
            });

            encryptionMethodField.RegisterValueChangedCallback(x =>
            {
                UpdateInspector();
            });

            generateKeyButton.clicked += GenerateKey;
            deleteAllSavesButton.clicked += DeleteAllSaves;
            erasePlayerSettingsButton.clicked += ErasePlayerSettings;
            deleteEverythingButton.clicked += DeleteEverything;

            settings = GetOrCreateSettings();
            var serializedObject = new SerializedObject(settings);
            databaseNameField.BindProperty(serializedObject.FindProperty("databaseName"));
            debugLogField.BindProperty(serializedObject.FindProperty("debugLogMode"));
            logRuntimePathToggle.BindProperty(serializedObject.FindProperty("logRuntimePath"));
            encryptionMethodField.BindProperty(serializedObject.FindProperty("encryptionMethod"));
            aesKeyField.BindProperty(serializedObject.FindProperty("aesKey"));
            multithreadModeField.BindProperty(serializedObject.FindProperty("multithreadMode"));

            previousDatabaseName = databaseNameField.text;

            SetupDatabase(previousDatabaseName, settings.databaseName);
            UpdateInspector();
        }

        private static void SetupDatabase(string previousValue, string newValue)
        {
            if (Application.isPlaying)
            {
                return;
            }

            if (!Directory.Exists(Application.streamingAssetsPath))
            {
                Directory.CreateDirectory(Application.streamingAssetsPath);
            }

            if (!string.IsNullOrEmpty(previousValue) && File.Exists(Path.Combine(Application.streamingAssetsPath, $"{previousValue}.db")))
            {
                AssetDatabase.RenameAsset(Path.Combine("Assets", "StreamingAssets", $"{previousValue}.db"), $"{newValue}.db");
            }
            else
            {
                File.WriteAllBytes(Path.Combine(Application.streamingAssetsPath, $"{newValue}.db"), new byte[] { });
            }

            ESaveDatabase.Initialize();
            ESaveDatabase.Disconnect();
        }

        public static ESaveSettings GetOrCreateSettings()
        {
            string assetDirectoryPath = Path.Combine(AssetSearch.FindFolder("ESave"), "Resources", "ESave", "Settings");
            string fullAssetPath = Path.Combine(assetDirectoryPath, "ESaveSettings.asset");
            string fullDirectoryPath = Path.GetFullPath(assetDirectoryPath);

            if (!Directory.Exists(fullDirectoryPath))
            {
                Directory.CreateDirectory(fullDirectoryPath);
            }

            var settings = AssetSearch.Find<ESaveSettings>(fullAssetPath);

            if (!settings)
            {
                settings = CreateInstance<ESaveSettings>();
                settings.databaseName = $"{Application.productName}_Saves";
                settings.debugLogMode = ESaveSettings.DebugLogMode.Normal;
                settings.encryptionMethod = ESaveSettings.EncryptionMethod.None;
                settings.aesKey = ESaveEncryption.GenerateKey().ToBase64String();
                settings.multithreadMode = ESaveSettings.MultithreadMode.Disabled;
                AssetDatabase.CreateAsset(settings, fullAssetPath);
                AssetDatabase.SaveAssets();
            }

            return settings;
        }

        private void DeleteAllSaves()
        {
            bool disconnectOnComplete = false;

            if (ESaveDatabase.IsConnected)
            {
                disconnectOnComplete = true;
            }
            else
            {
                ESaveDatabase.Initialize();
            }

            ESaveDatabase.DeleteAllSaveTables();

            if (disconnectOnComplete)
            {
                ESaveDatabase.Disconnect();
            }

            EditorUtility.DisplayDialog("Done.", "All saves successfully deleted.", "Ok");
        }

        private void ErasePlayerSettings()
        {
            bool disconnectOnComplete = false;

            if (ESaveDatabase.IsConnected)
            {
                disconnectOnComplete = true;
            }
            else
            {
                ESaveDatabase.Initialize();
            }

            ESave.GetPlayerSettings().DeleteAllData();

            if (disconnectOnComplete)
            {
                ESaveDatabase.Disconnect();
            }

            EditorUtility.DisplayDialog("Done.", "Player settings successfully erased.", "Ok");
        }

        private void DeleteEverything()
        {
            bool disconnectOnComplete = false;

            if (ESaveDatabase.IsConnected)
            {
                ESaveDatabase.Disconnect();
            }
            else
            {
                disconnectOnComplete = true;
            }

            var databaseRuntimeFullPath = Path.Combine(ESaveDatabase.DatabaseRuntimeDirectoryPath, $"{ESave.Settings.databaseName}.db");

            if (File.Exists(databaseRuntimeFullPath))
            {
                File.Delete(databaseRuntimeFullPath);
            }

            ESaveDatabase.Initialize();

            if (disconnectOnComplete)
            {
                ESaveDatabase.Disconnect();
            }

            EditorUtility.DisplayDialog("Done.", "All saves and player settings successfully deleted.", "Ok");
        }

        private void GenerateKey()
        {
            settings.aesKey = ESaveEncryption.GenerateKey().ToBase64String();
        }

        private void UpdateInspector()
        {
            if (settings.encryptionMethod == ESaveSettings.EncryptionMethod.AES)
            {
                aesKeyField.style.display = DisplayStyle.Flex;
                generateKeyButton.style.display = DisplayStyle.Flex;
            }
            else
            {
                aesKeyField.style.display = DisplayStyle.None;
                generateKeyButton.style.display = DisplayStyle.None;
            }
        }
    }
}
#endif
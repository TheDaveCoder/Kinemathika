//***************************************************************************************
// Writer: Stylish Esper
//***************************************************************************************

using UnityEngine;

namespace Esper.ESave.Settings
{
    /// <summary>
    /// ESave's settings.
    /// </summary>
    public class ESaveSettings : ScriptableObject
    {
        /// <summary>
        /// The save database name.
        /// </summary>
        public string databaseName = "MyGame_Saves";

        /// <summary>
        /// Controls the debug messages logged in the console.
        /// </summary>
        public DebugLogMode debugLogMode = DebugLogMode.Normal;

        /// <summary>
        /// If the path to the runtime database should be logged when ESave is initialized.
        /// </summary>
        public bool logRuntimePath;

        /// <summary>
        /// The encryption method.
        /// </summary>
        public EncryptionMethod encryptionMethod;

        /// <summary>
        /// The AES algorithm key. If this is changed
        /// </summary>
        public string aesKey;

        /// <summary>
        /// The multithread mode used when saving and loading.
        /// </summary>
        public MultithreadMode multithreadMode;

        /// <summary>
        /// Supported log modes.
        /// </summary>
        public enum DebugLogMode
        {
            /// <summary>
            /// No logs.
            /// </summary>
            None,

            /// <summary>
            /// Normal logs.
            /// </summary>
            Normal
        }

        /// <summary>
        /// Supported encryption methods.
        /// </summary>
        public enum EncryptionMethod
        {
            /// <summary>
            /// No encryption.
            /// </summary>
            None,

            /// <summary>
            /// Enable AES encryption.
            /// </summary>
            AES
        }

        /// <summary>
        /// The mode for what type of saving and loading tasks are handled in the main or separate thread.
        /// </summary>
        public enum MultithreadMode
        {
            /// <summary>
            /// Handle everything on the main thread.
            /// </summary>
            Disabled,

            /// <summary>
            /// Only handle major tasks in a separate thread. Major tasks are essentially saving and loading 
            /// (i.e. ESave.Save, ESave.Load). Minor tasks are handled on the main thread.
            /// </summary>
            Major,

            /// <summary>
            /// Handle both major and minor tasks in a separate thread. Minor tasks are small things like
            /// saveState.AddData or saveState.GetData.
            /// </summary>
            [InspectorName("Major and Minor")]
            Minor
        }
    }
}
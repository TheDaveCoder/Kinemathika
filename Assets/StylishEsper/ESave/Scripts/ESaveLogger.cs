//***************************************************************************************
// Writer: Stylish Esper
//***************************************************************************************

using Esper.ESave.Settings;
using UnityEngine;

namespace Esper.ESave
{
    /// <summary>
    /// ESave console logger.
    /// </summary>
    public static class ESaveLogger
    {
        /// <summary>
        /// Logs a message to the Unity Console.
        /// </summary>
        /// <param name="message">String or object to be converted to string representation for display.</param>
        public static void Log(object message)
        {
            if (ESave.Settings.debugLogMode == ESaveSettings.DebugLogMode.Normal)
            {
                Debug.Log(message);
            }
        }

        /// <summary>
        /// Logs a warning message to the Unity Console.
        /// </summary>
        /// <param name="message">String or object to be converted to string representation for display.</param>
        public static void LogWarning(object message)
        {
            if (ESave.Settings.debugLogMode == ESaveSettings.DebugLogMode.Normal)
            {
                Debug.LogWarning(message);
            }
        }

        /// <summary>
        /// Logs an error message to the Unity console.
        /// </summary>
        /// <param name="message">String or object to be converted to string representation for display.</param>
        public static void LogError(object message)
        {
            if (ESave.Settings.debugLogMode == ESaveSettings.DebugLogMode.Normal)
            {
                Debug.LogError(message);
            }
        }
    }
}
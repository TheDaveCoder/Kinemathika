//***************************************************************************************
// Writer: Stylish Esper
//***************************************************************************************

using UnityEngine;

namespace Esper.ESave
{
    /// <summary>
    /// Initializes ESave.
    /// </summary>
    public class ESaveInitializer : MonoBehaviour
    {
        /// <summary>
        /// The active instance.
        /// </summary>
        private static ESaveInitializer instance;

        private void Awake()
        {
            if (instance)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
            DontDestroyOnLoad(gameObject);

            ESave.Initialize();
        }

        private void OnApplicationQuit()
        {
            ESave.Terminate();
        }
    }
}
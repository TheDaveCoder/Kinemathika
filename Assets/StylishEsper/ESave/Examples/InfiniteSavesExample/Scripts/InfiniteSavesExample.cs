//***************************************************************************************
// Writer: Stylish Esper
//***************************************************************************************

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Esper.ESave.Examples
{
    /// <summary>
    /// An example script that can manage infinite saves.
    /// </summary>
    public class InfiniteSavesExample : MonoBehaviour
    {
        /// <summary>
        /// Time elapsed data ID.
        /// </summary>
        private const string timeElapsedID = "TimeElapsed";

        /// <summary>
        /// The save slot prefab.
        /// </summary>
        [SerializeField]
        private Button saveSlotPrefab;

        /// <summary>
        /// A button that creates a new save state.
        /// </summary>
        [SerializeField]
        private Button createSaveButton;

        /// <summary>
        /// A button that deletes all save states.
        /// </summary>
        [SerializeField]
        private Button deleteAllButton;

        /// <summary>
        /// Parent transform of save slots.
        /// </summary>
        [SerializeField]
        private Transform content;

        /// <summary>
        /// Text that displays the time elapsed.
        /// </summary>
        [SerializeField]
        private Text timeElapsedText;

        /// <summary>
        /// A toggle that controls the save/load mode. If toggled on, clicking on a save slot will load it. If toggled off,
        /// clicking on a save slot will overwrite the save.
        /// </summary>
        [SerializeField]
        private Toggle modeToggle;

        /// <summary>
        /// A list of loaded save slots.
        /// </summary>
        private List<Button> slots = new();

        /// <summary>
        /// The amount of time elapsed.
        /// </summary>
        private float timeElapsed;

        /// <summary>
        /// If load mode is enabled.
        /// </summary>
        private bool LoadMode { get => modeToggle.isOn; }

        private void Awake()
        {
            // Initialize ESave
            ESave.Initialize();

            // Add button events
            createSaveButton.onClick.AddListener(CreateNewSave);
            deleteAllButton.onClick.AddListener(DeleteAllSaves);
        }

        private void Start()
        {
            // Get all save states
            ESave.GetAllSaveStates().OnComplete(result =>
            {
                // Create slots for existing save states
                foreach (var existingSave in result)
                {
                    CreateNewSaveSlot(existingSave);
                }
            });
        }

        private void Update()
        {
            // Increment time per frame
            timeElapsed += Time.deltaTime;
            timeElapsedText.text = $"Time Elapsed: {timeElapsed:0.00}";
        }

        private void OnApplicationQuit()
        {
            // Unload active save if it exists
            if (SaveState.active != null)
            {
                ESave.Unload();
            }

            // End database connection
            ESave.Terminate();
        }

        /// <summary>
        /// Creates a save slot for a save state.
        /// </summary>
        /// <param name="saveState">The save state.</param>
        public void CreateNewSaveSlot(SaveState saveState)
        {
            // Instantiate the save slot
            var slot = Instantiate(saveSlotPrefab, content);

            // Set the slot text
            var slotText = slot.transform.GetChild(0).GetComponent<Text>();
            slotText.text = $"Save Slot {slots.Count}";

            // Move save creator button to the bottom
            createSaveButton.transform.SetAsLastSibling();

            // Add on-click event for loading
            slot.onClick.AddListener(() => LoadOrOverwriteSave(saveState));

            slots.Add(slot);
        }

        /// <summary>
        /// Creates a new save.
        /// </summary>
        public void CreateNewSave()
        {
            // Create a new save state
            ESave.CreateSave().OnComplete(result =>
            {
                // Save the time elapsed
                // Techincally, nothing is being overwitten at this stage since it is an empty save
                OverwriteSave(result);

                // Create the save slot
                CreateNewSaveSlot(result);
            });
        }

        /// <summary>
        /// Deletes all save states.
        /// </summary>
        public void DeleteAllSaves()
        {
            // Delete all save states
            ESave.DeleteAllSaves().OnComplete(result =>
            {
                // Remove UI objects
                foreach (var slot in slots)
                {
                    Destroy(slot.gameObject);
                }

                slots.Clear();
            });
        }

        /// <summary>
        /// Loads a save.
        /// </summary>
        /// <param name="saveState">The save state.</param>
        public void LoadSave(SaveState saveState)
        {
            saveState.GetData<float>(timeElapsedID).OnComplete(result =>
            {
                timeElapsed = result;
            });
        }

        /// <summary>
        /// Overwrites a save.
        /// </summary>
        /// <param name="saveState">The save state.</param>
        public void OverwriteSave(SaveState saveState)
        {
            // Ensure it's the active save to allow editing
            ESave.Load(saveState).OnComplete(result =>
            {
                // Save the time elapsed
                result.AddData(timeElapsedID, timeElapsed).OnComplete(_ =>
                {
                    // Confirm changes
                    ESave.Save(result);
                });
            });
        }

        /// <summary>
        /// Loads or overwrites the save state based on the active mode.
        /// </summary>
        /// <param name="saveState">The save state.</param>
        public void LoadOrOverwriteSave(SaveState saveState)
        {
            if (LoadMode)
            {
                LoadSave(saveState);
            }
            else
            {
                OverwriteSave(saveState);
            }
        }
    }
}
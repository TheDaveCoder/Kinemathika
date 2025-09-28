//***************************************************************************************
// Writer: Stylish Esper
//***************************************************************************************

using UnityEngine;
using Esper.ESave.Settings;
using Esper.ESave.Database;
using UnityEngine.Events;
using Esper.ESave.Threading;
using System;
using System.Collections.Generic;

namespace Esper.ESave
{
    /// <summary>
    /// Handles runtime save management.
    /// </summary>
    public static class ESave
    {
        private static string settingsPath = "ESave/Settings/ESaveSettings";
        private static string activeSaveTableName = ESaveDatabase.activeSaveTableName;

        private static ESaveSettings settings;

        /// <summary>
        /// ESave's settings—not to be confused with PlayerSettings.
        /// </summary>
        public static ESaveSettings Settings
        {
            get
            {
                if (!settings)
                {
                    settings = Resources.Load<ESaveSettings>(settingsPath);
                }

                return settings;
            }
        }

        /// <summary>
        /// If ESave has already been initialized.
        /// </summary>
        public static bool IsInitialized { get => ESaveDatabase.IsConnected; }

        /// <summary>
        /// A callback for when any save operation is started.
        /// </summary>
        public static UnityEvent onSaveOperationStarted = new();

        /// <summary>
        /// A callback for when any save operation has ended.
        /// </summary>
        public static UnityEvent onSaveOperationEnded = new();

        /// <summary>
        /// Initializes ESave. This is required to get it to work properly at runtime.
        /// </summary>
        /// <returns>True if ESave was successfully initialized. Otherwise, false.</returns>
        public static bool Initialize()
        {
            if (IsInitialized)
            {
                return true;
            }

            try
            {
                ESaveDatabase.Initialize();
                ESaveLogger.Log("ESave: successfully initialized.");
                return true;
            }
            catch (Exception ex)
            {
                ESaveLogger.LogError($"ESave: failed to initialize. {ex}");
                return false;
            }
        }

        /// <summary>
        /// Disconnects from the database. Initialize will need to be called again before working with ESave's API.
        /// </summary>
        /// <returns>Returns true if the database connection was successfully terminated. Otherwise, false</returns>
        public static bool Terminate()
        {
            try
            {
                if (SaveState.active != null)
                {
                    Unload();
                }

                ESaveDatabase.Disconnect();
                ESaveLogger.Log("ESave: successfully terminated.");

                return true;
            }
            catch (Exception ex)
            {
                ESaveLogger.LogError($"ESave: failed to terminate. {ex}");
                return false;
            }
        }

        /// <summary>
        /// Gets the save name of a save by it's ID.
        /// </summary>
        /// <param name="id">The save ID.</param>
        /// <returns>The save name.</returns>
        private static string GetSaveName(int id)
        {
            return $"save{id}";
        }

        /// <summary>
        /// Gets the player settings.
        /// </summary>
        /// <returns>The player settings save data.</returns>
        public static PlayerSettings GetPlayerSettings()
        {
            if (!ESaveDatabase.IsConnected || !ESaveDatabase.TableExists(ESaveDatabase.settingsTableName))
            {
                ESaveLogger.LogWarning($"ESave: player settings does not exist! Has ESave been initialized?");
                return null;
            }

            var settings = new PlayerSettings();
            return settings;
        }

        /// <summary>
        /// Creates a new save state. This does not set the save state as active.
        /// </summary>
        /// <returns>The save operation that stores the result (SaveState).</returns>
        public static SaveOperation<SaveState> CreateSave()
        {
            var operation = new SaveOperation<SaveState>(() =>
            {
                for (int i = 0; i < int.MaxValue; i++)
                {
                    string tableName = GetSaveName(i);
                    if (!ESaveDatabase.TableExists(tableName))
                    {
                        ESaveDatabase.CreateSaveTable(tableName);
                        var save = new SaveState(i);
                        ESaveLogger.Log($"ESave: successfully created a new save state.");
                        return save;
                    }
                }

                return null;

            }, ESaveSettings.MultithreadMode.Minor);

            return operation;
        }

        /// <summary>
        /// Creates a new save state with an ID. If a save state with the id already exists, the
        /// existing one will simply be returned. This does not set the save state as active.
        /// </summary>
        /// <param name="id">The save ID.</param>
        /// <returns>The save operation that stores the result (SaveState).</returns>
        public static SaveOperation<SaveState> CreateSave(int id)
        {
            var operation = new SaveOperation<SaveState>(() =>
            {
                string tableName = GetSaveName(id);
                if (ESaveDatabase.TableExists(tableName))
                {
                    var saveState = new SaveState(id);
                    return saveState;
                }
                else
                {
                    ESaveDatabase.CreateSaveTable(tableName);
                    var save = new SaveState(id);
                    ESaveLogger.Log($"ESave: successfully created a new save state.");
                    return save;
                }
            }, ESaveSettings.MultithreadMode.Minor);

            return operation;
        }

        /// <summary>
        /// Loads a save state and sets it as active.
        /// </summary>
        /// <param name="id">The save ID.</param>
        /// <returns>The save operation that stores the result (SaveState).</returns>
        public static SaveOperation<SaveState> Load(int id)
        {
            var operation = new SaveOperation<SaveState>(() =>
            {
                var tableName = GetSaveName(id);
                if (!ESaveDatabase.TableExists(tableName))
                {
                    ESaveLogger.LogWarning($"ESave: save state with the save ID {id} does not exist!");
                    return null;
                }

                ESaveDatabase.MigrateTable(tableName, activeSaveTableName);
                var save = new SaveState(id);
                SaveState.active = save;

                ESaveLogger.Log("ESave: successfully loaded the save state.");

                return save;
            }, ESaveSettings.MultithreadMode.Major);

            return operation;
        }

        /// <summary>
        /// Loads a save state and sets it as active.
        /// </summary>
        /// <param name="saveState">The save state.</param>
        /// <returns>The save operation that stores the result (SaveState).</returns>
        public static SaveOperation<SaveState> Load(SaveState saveState)
        {
            var operation = new SaveOperation<SaveState>(() =>
            {
                var tableName = GetSaveName(saveState.Id);
                if (!ESaveDatabase.TableExists(tableName))
                {
                    ESaveLogger.LogWarning($"ESave: save state with the save ID {saveState.Id} does not exist!");
                    return null;
                }

                ESaveDatabase.MigrateTable(tableName, activeSaveTableName);
                SaveState.active = saveState;

                ESaveLogger.Log("ESave: successfully loaded the save state.");

                return saveState;
            }, ESaveSettings.MultithreadMode.Major);

            return operation;
        }

        /// <summary>
        /// Unloads the active save state.
        /// </summary>
        /// <returns>The save operation that stores the result (bool). The result is true if the active save state
        /// was successfully unloaded. Otherwise, false.</returns>
        public static SaveOperation<bool> Unload()
        {
            var operation = new SaveOperation<bool>(() =>
            {
                if (SaveState.active == null || !ESaveDatabase.TableExists(ESaveDatabase.activeSaveTableName))
                {
                    ESaveLogger.LogWarning($"ESave: can't unload when no active save state is set.");
                    return false;
                }

                ESaveDatabase.TruncateTable(ESaveDatabase.activeSaveTableName);
                SaveState.active = null;

                ESaveLogger.Log("ESave: successfully unloaded the active save state.");

                return true;
            }, ESaveSettings.MultithreadMode.Major);

            return operation;
        }

        /// <summary>
        /// Checks if a specific save state is currently loaded (the active save).
        /// </summary>
        /// <param name="id">The save ID.</param>
        /// <returns>True if the save state is loaded (active). Otherwise, false.</returns>
        public static bool IsLoaded(int id)
        {
            return IsLoaded(GetSaveState(id));
        }

        /// <summary>
        /// Checks if a specific save state is currently loaded (the active save).
        /// </summary>
        /// <param name="saveState">The save state to check.</param>
        /// <returns>True if the save state is loaded (active). Otherwise, false.</returns>
        public static bool IsLoaded(SaveState saveState)
        {
            return saveState.IsEditable;
        }

        /// <summary>
        /// Gets a save state. The save state may be uneditable until it's loaded with ESave.Load.
        /// </summary>
        /// <param name="id">The save ID.</param>
        /// <returns>The save state with the specific ID or null if it doesn't exist.</returns>
        public static SaveState GetSaveState(int id)
        {
            var tableName = GetSaveName(id);
            if (!ESaveDatabase.TableExists(tableName))
            {
                ESaveLogger.LogWarning($"ESave: save state with the save ID {id} does not exist!");
                return null;
            }

            var save = new SaveState(id);
            return save;
        }

        /// <summary>
        /// Gets a list of all save states.
        /// </summary>
        /// <returns>The save operation that stores the result (List<SaveState>).</returns>
        public static SaveOperation<List<SaveState>> GetAllSaveStates()
        {
            var operation = new SaveOperation<List<SaveState>>(() =>
            {
                return ESaveDatabase.GetAllSaveStates();
            }, ESaveSettings.MultithreadMode.Major);

            return operation;
        }

        /// <summary>
        /// Confirms all changes made to the active save state.
        /// </summary>
        /// <returns>The save operation that stores the result (SaveState).</returns>
        public static SaveOperation<SaveState> Save()
        {
            return Save(SaveState.active.Id);
        }

        /// <summary>
        /// Confirms all changes made to a save state. This will overwrite another save state if its ID is
        /// different from the active save state ID and also set it as active. Use with caution.
        /// </summary>
        /// <param name="saveState">The save state.</param>
        /// <returns>The save operation that stores the result (SaveState).</returns>
        public static SaveOperation<SaveState> Save(SaveState saveState)
        {
            return Save(saveState.Id);
        }

        /// <summary>
        /// Confirms all changes made to a save state. This will overwrite another save state if its ID is
        /// different from the active save state ID and also set it as active. Use with caution.
        /// </summary>
        /// <param name="id">The save ID.</param>
        /// <returns>The save operation that stores the result (SaveState).</returns>
        public static SaveOperation<SaveState> Save(int id)
        {
            var operation = new SaveOperation<SaveState>(() =>
            {
                if (SaveState.active == null)
                {
                    ESaveLogger.LogWarning("ESave: you are trying to save when no active save state is set! You must load a save first.");
                    return null;
                }

                var tableName = GetSaveName(id);
                ESaveDatabase.MigrateTable(activeSaveTableName, tableName);

                ESaveLogger.Log("ESave: successfully saved the active save state.");

                if (SaveState.active.Id != id)
                {
                    SaveState.active = new SaveState(id);
                }

                return SaveState.active;
            }, ESaveSettings.MultithreadMode.Major);

            return operation;
        }

        /// <summary>
        /// Checks if a save with the specific ID exists.
        /// </summary>
        /// <param name="id">The save ID.</param>
        /// <returns>True if the save exists. Otherwise, false.</returns>
        public static bool HasSave(int id)
        {
            string tableName = GetSaveName(id);
            return ESaveDatabase.TableExists(tableName);
        }

        /// <summary>
        /// Deletes a save. Use with caution.
        /// </summary>
        /// <param name="saveState">The save state.</param>
        /// <returns>The save operation that stores the result (bool). The result is true if the save was successfully
        /// deleted. Otherwise, false.</returns>
        public static SaveOperation<bool> DeleteSave(SaveState saveState)
        {
            return DeleteSave(saveState.Id);
        }

        /// <summary>
        /// Deletes a save. Use with caution.
        /// </summary>
        /// <param name="id">The save ID.</param>
        /// <returns>The save operation that stores the result (bool). The result is true if the save was successfully
        /// deleted. Otherwise, false.</returns>
        public static SaveOperation<bool> DeleteSave(int id)
        {
            var operation = new SaveOperation<bool>(() =>
            {
                var tableName = GetSaveName(id);
                if (ESaveDatabase.TableExists(tableName))
                {
                    ESaveDatabase.DeleteTable(tableName);
                    ESaveLogger.Log("ESave: successfully deleted the save state.");
                    return true;
                }
                else
                {
                    ESaveLogger.Log("ESave: cannot delete a save state that doesn't exist.");
                    return false;
                }
            }, ESaveSettings.MultithreadMode.Major);

            return operation;
        }

        /// <summary>
        /// Deletes all saves. Use with caution.
        /// </summary>
        /// <returns>The save operation that stores the result (bool). The result in this case is irrelevant (always 
        /// true).</returns>
        public static SaveOperation<bool> DeleteAllSaves()
        {
            var operation = new SaveOperation<bool>(() =>
            {
                ESaveDatabase.DeleteAllSaveTables();
                ESaveLogger.Log("ESave: successfully deleted all saves states.");
                return true;
            }, ESaveSettings.MultithreadMode.Major);

            return operation;
        }
    }
}
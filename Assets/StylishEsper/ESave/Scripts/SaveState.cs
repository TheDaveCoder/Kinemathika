//***************************************************************************************
// Writer: Stylish Esper
//***************************************************************************************

using Esper.ESave.Database;
using Esper.ESave.Encryption;
using Esper.ESave.SavableObjects;
using Esper.ESave.Threading;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Esper.ESave
{
    /// <summary>
    /// A save state class that allows saving and loading save data.
    /// </summary>
    public class SaveState
    {
        /// <summary>
        /// The name of the save table.
        /// </summary>
        protected string tableName;

        /// <summary>
        /// The name of the active save table.
        /// </summary>
        protected string activeTableName;

        /// <summary>
        /// The save id.
        /// </summary>
        public int Id { get; protected set; }

        /// <summary>
        /// If the save state can be edited. Only the active save can be edited. Use ESave.Load to set a save as active.
        /// </summary>
        public bool IsEditable { get => Id == -1 || (active != null && active.Id == Id); }

        /// <summary>
        /// The name of the save table.
        /// </summary>
        public string TableName { get => tableName; }

        /// <summary>
        /// The name of the active table.
        /// </summary>
        public string ActiveTableName { get => active != null && active.Id == Id ? activeTableName : tableName; }

        /// <summary>
        /// The active save state.
        /// </summary>
        public static SaveState active;

        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="id">The save id.</param>
        public SaveState(int id)
        {
            Id = id;
            tableName = $"save{Id}";
            activeTableName = ESaveDatabase.activeSaveTableName;
        }

        /// <summary>
        /// Deletes all data. Use with caution. The save state itself it not deleted. To delete the save state itself, 
        /// use ESave.DeleteSave instead.
        /// </summary>
        /// <returns>The save operation that stores the result (bool). The result in this case is irrelevant (always 
        /// true).</returns>
        public SaveOperation<bool> DeleteAllData()
        {
            var operation = new SaveOperation<bool>(() =>
            {
                ESaveDatabase.TruncateTable(tableName);
                return true;
            }, Settings.ESaveSettings.MultithreadMode.Major);

            return operation;
        }

        /// <summary>
        /// Removes data with a specific ID.
        /// </summary>
        /// <param name="id">The data ID.</param>
        /// <returns>The save operation that stores the result (bool). The result is true if the data was successfully
        /// deleted. Otherwise, false.</returns>
        public SaveOperation<bool> DeleteData(string id)
        {
            var operation = new SaveOperation<bool>(() =>
            {
                if (!IsEditable)
                {
                    ESaveLogger.LogWarning("Save State: cannot edit a save state that isn't active.");
                    return false;
                }

                if (!HasData(id))
                {
                    ESaveLogger.LogWarning($"Save State: data with the ID {id} does not exist.");
                    return false;
                }

                ESaveDatabase.DeleteData(activeTableName, id);
                return true;
            }, Settings.ESaveSettings.MultithreadMode.Minor);

            return operation;
        }

        /// <summary>
        /// Removes data entries by their IDs.
        /// </summary>
        /// <param name="ids">The list of data IDs.</param>
        /// <returns>The save operation that stores the result (bool). The result is true if all specified data's were
        /// deleted. If even one fails, the result is false.</returns>
        public SaveOperation<bool> DeleteData(params string[] ids)
        {
            var operation = new SaveOperation<bool>(() =>
            {
                if (!IsEditable)
                {
                    ESaveLogger.LogWarning("Save State: cannot edit a save state that isn't active.");
                    return false;
                }

                bool allSucceeded = true;

                foreach (var id in ids)
                {
                    if (!HasData(id))
                    {
                        ESaveLogger.LogWarning($"Save State: data with the ID '{id}' does not exist.");
                        allSucceeded = false;
                        continue;
                    }

                    ESaveDatabase.DeleteData(activeTableName, id);
                }

                return allSucceeded;
            }, Settings.ESaveSettings.MultithreadMode.Minor);

            return operation;
        }

        /// <summary>
        /// Adds or updates save data with a given ID.
        /// </summary>
        /// <typeparam name="T">The data type.</typeparam>
        /// <param name="id">The ID of the data.</param>
        /// <param name="value">The data.</param>
        /// <returns>The save operation that stores the result (bool). The result is true if the data was successfully
        /// added. Otherwise, false.</returns>
        public SaveOperation<bool> AddData<T>(string id, T value)
        {
            var operation = new SaveOperation<bool>(() =>
            {
                if (!IsEditable)
                {
                    ESaveLogger.LogWarning("Save State: cannot edit a save state that isn't active.");
                    return false;
                }

                // Apply JSON format and encryption (if applicable)
                byte[] data;
                byte[] iv = ESaveEncryption.GenerateIV();

                if (ESave.Settings.encryptionMethod == Settings.ESaveSettings.EncryptionMethod.AES)
                {
                    data = value.ToJson().AESEncrypt(ESave.Settings.aesKey.FromBase64String(), iv);
                }
                else
                {
                    data = value.ToJson().FromUTF8String();
                }

                if (HasData(id))
                {
                    ESaveDatabase.UpdateData(activeTableName, id, iv, data);
                }
                else
                {
                    ESaveDatabase.InsertData(activeTableName, id, iv, data);
                }

                return true;
            }, Settings.ESaveSettings.MultithreadMode.Minor);

            return operation;
        }

        /// <summary>
        /// Adds or update save data with given IDs and values.
        /// </summary>
        /// <param name="entries">The data entries.</param>
        /// <returns>The save operation that stores the result (bool). The result is true if all provided data was
        /// added successfully. If even one fails to be added, the result is false.</returns>
        public SaveOperation<bool> AddData(params (string id, object value)[] entries)
        {
            var operation = new SaveOperation<bool>(() =>
            {
                if (!IsEditable)
                {
                    ESaveLogger.LogWarning("Save State: cannot edit a save state that isn't active.");
                    return false;
                }

                foreach (var (id, value) in entries)
                {
                    if (value == null)
                    {
                        ESaveLogger.LogWarning($"Save State: value for ID '{id}' is null. Skipping.");
                        continue;
                    }

                    byte[] data;
                    byte[] iv = ESaveEncryption.GenerateIV();

                    string json;
                    try
                    {
                        json = value.ToJson();
                    }
                    catch (Exception ex)
                    {
                        ESaveLogger.LogError($"Save State: Failed to serialize value for ID '{id}': {ex.Message}");
                        continue;
                    }

                    if (ESave.Settings.encryptionMethod == Settings.ESaveSettings.EncryptionMethod.AES)
                    {
                        data = json.AESEncrypt(ESave.Settings.aesKey.FromBase64String(), iv);
                    }
                    else
                    {
                        data = json.FromUTF8String();
                    }

                    if (HasData(id))
                    {
                        ESaveDatabase.UpdateData(activeTableName, id, iv, data);
                    }
                    else
                    {
                        ESaveDatabase.InsertData(activeTableName, id, iv, data);
                    }
                }

                return true;
            }, Settings.ESaveSettings.MultithreadMode.Minor);

            return operation;
        }

        /// <summary>
        /// Adds or updates save data with a given ID.
        /// </summary>
        /// <param name="id">The ID of the data.</param>
        /// <param name="value">The data.</param>
        /// <returns>The save operation that stores the result (bool). The result is true if the data was successfully
        /// added. Otherwise, false.</returns>
        public SaveOperation<bool> AddData(string id, Vector4 value)
        {
            return AddData(id, value.ToSavable());
        }

        /// <summary>
        /// Adds or updates save data with a given ID.
        /// </summary>
        /// <param name="id">The ID of the data.</param>
        /// <param name="value">The data.</param>
        /// <returns>The save operation that stores the result (bool). The result is true if the data was successfully
        /// added. Otherwise, false.</returns>
        public SaveOperation<bool> AddData(string id, Vector3 value)
        {
            return AddData(id, value.ToSavable());
        }

        /// <summary>
        /// Adds or updates save data with a given ID.
        /// </summary>
        /// <param name="id">The ID of the data.</param>
        /// <param name="value">The data.</param>
        /// <returns>The save operation that stores the result (bool). The result is true if the data was successfully
        /// added. Otherwise, false.</returns>
        public SaveOperation<bool> AddData(string id, Vector2 value)
        {
            return AddData(id, value.ToSavable());
        }

        /// <summary>
        /// Adds or updates save data with a given ID.
        /// </summary>
        /// <param name="id">The ID of the data.</param>
        /// <param name="value">The data.</param>
        /// <returns>The save operation that stores the result (bool). The result is true if the data was successfully
        /// added. Otherwise, false.</returns>
        public SaveOperation<bool> AddData(string id, Vector3Int value)
        {
            return AddData(id, value.ToSavable());
        }

        /// <summary>
        /// Adds or updates save data with a given ID.
        /// </summary>
        /// <param name="id">The ID of the data.</param>
        /// <param name="value">The data.</param>
        /// <returns>The save operation that stores the result (bool). The result is true if the data was successfully
        /// added. Otherwise, false.</returns>
        public SaveOperation<bool> AddData(string id, Vector2Int value)
        {
            return AddData(id, value.ToSavable());
        }

        /// <summary>
        /// Adds or updates save data with a given ID.
        /// </summary>
        /// <param name="id">The ID of the data.</param>
        /// <param name="value">The data.</param>
        /// <returns>The save operation that stores the result (bool). The result is true if the data was successfully
        /// added. Otherwise, false.</returns>
        public SaveOperation<bool> AddData(string id, Quaternion value)
        {
            return AddData(id, value.ToSavable());
        }

        /// <summary>
        /// Adds or updates save data with a given ID.
        /// </summary>
        /// <param name="id">The ID of the data.</param>
        /// <param name="value">The data.</param>
        /// <returns>The save operation that stores the result (bool). The result is true if the data was successfully
        /// added. Otherwise, false.</returns>
        public SaveOperation<bool> AddData(string id, Color value)
        {
            return AddData(id, value.ToSavable());
        }

        /// <summary>
        /// Adds or updates save data with a given ID.
        /// </summary>
        /// <param name="id">The ID of the data.</param>
        /// <param name="value">The data.</param>
        /// <returns>The save operation that stores the result (bool). The result is true if the data was successfully
        /// added. Otherwise, false.</returns>
        public SaveOperation<bool> AddData(string id, Transform value)
        {
            return AddData(id, value.ToSavable());
        }

        /// <summary>
        /// Adds or updates save data with a given ID.
        /// </summary>
        /// <param name="id">The ID of the data.</param>
        /// <param name="value">The data.</param>
        /// <returns>The save operation that stores the result (bool). The result is true if the data was successfully
        /// added. Otherwise, false.</returns>
        public SaveOperation<bool> AddData(string id, RectTransform value)
        {
            return AddData(id, value.ToSavable());
        }

        /// <summary>
        /// Gets data by its ID.
        /// </summary>
        /// <typeparam name="T">The type.</typeparam>
        /// <param name="id">The ID of the data.</param>
        /// <param name="defaultValue">A default value to fallback to in case the data doesn't exist.</param>
        /// <returns>The save operation that stores the result (T).</returns>
        public SaveOperation<T> GetData<T>(string id, T defaultValue = default)
        {
            var operation = new SaveOperation<T>(() =>
            {
                if (!HasData(id))
                {
                    ESaveLogger.LogWarning($"Save State: data with the ID {id} does not exist.");
                    return defaultValue;
                }

                string tableName = ActiveTableName;
                var record = ESaveDatabase.GetData(tableName, id);

                // Decrypt data before returning it if AES is enabled
                if (ESave.Settings.encryptionMethod == Settings.ESaveSettings.EncryptionMethod.AES)
                {
                    return record.data.AESDecrypt(ESave.Settings.aesKey.FromBase64String(), record.iv).ToObject<T>();
                }
                else
                {
                    return record.data.ToUTF8String().ToObject<T>();
                }
            }, Settings.ESaveSettings.MultithreadMode.Minor);

            return operation;
        }

        /// <summary>
        /// Gets data by its ID immediately by ignoring the multithread mode.
        /// </summary>
        /// <typeparam name="T">The type.</typeparam>
        /// <param name="id">The ID of the data.</param>
        /// <param name="defaultValue">A default value to fallback to in case the data doesn't exist.</param>
        /// <returns>The save operation that stores the result (T).</returns>
        public SaveOperation<T> GetDataImmediate<T>(string id, T defaultValue = default)
        {
            var operation = new SaveOperation<T>(() =>
            {
                if (!HasData(id))
                {
                    ESaveLogger.LogWarning($"Save State: data with the ID {id} does not exist.");
                    return defaultValue;
                }

                string tableName = ActiveTableName;
                var record = ESaveDatabase.GetData(tableName, id);

                // Decrypt data before returning it if AES is enabled
                if (ESave.Settings.encryptionMethod == Settings.ESaveSettings.EncryptionMethod.AES)
                {
                    return record.data.AESDecrypt(ESave.Settings.aesKey.FromBase64String(), record.iv).ToObject<T>();
                }
                else
                {
                    return record.data.ToUTF8String().ToObject<T>();
                }
            }, Settings.ESaveSettings.MultithreadMode.Disabled);

            return operation;
        }

        /// <summary>
        /// Gets a list of data of the same type by IDs.
        /// </summary>
        /// <typeparam name="T">The type.</typeparam>
        /// <param name="ids">The list of data IDs.</param>
        /// <returns>The save operation that stores the result (Dictionary<string, T>).</returns>
        public SaveOperation<Dictionary<string, T>> GetData<T>(params string[] ids)
        {
            var operation = new SaveOperation<Dictionary<string, T>>(() =>
            {
                var results = new Dictionary<string, T>();

                string tableName = ActiveTableName;

                foreach (var id in ids)
                {
                    if (!HasData(id))
                    {
                        ESaveLogger.LogWarning($"Save State: data with the ID {id} does not exist.");
                        results[id] = default;
                        continue;
                    }

                    var record = ESaveDatabase.GetData(tableName, id);

                    try
                    {
                        T value = ESave.Settings.encryptionMethod == Settings.ESaveSettings.EncryptionMethod.AES
                            ? record.data.AESDecrypt(ESave.Settings.aesKey.FromBase64String(), record.iv).ToObject<T>()
                            : record.data.ToUTF8String().ToObject<T>();

                        results[id] = value;
                    }
                    catch (Exception ex)
                    {
                        ESaveLogger.LogError($"Save State: failed to deserialize ID {id}: {ex.Message}");
                        results[id] = default;
                    }
                }

                return results;
            }, Settings.ESaveSettings.MultithreadMode.Minor);

            return operation;
        }

        /// <summary>
        /// Gets a list of data by their IDs and types.
        /// </summary>
        /// <param name="entries">The list of data to get by their ID and type.</param>
        /// <returns>The save operation that stores the result (Dictionary<string, dynamic>).</returns>
        public SaveOperation<Dictionary<string, dynamic>> GetData(params (string id, Type type)[] entries)
        {
            var operation = new SaveOperation<Dictionary<string, dynamic>>(() =>
            {
                var results = new Dictionary<string, dynamic>();
                string tableName = ActiveTableName;

                foreach (var (id, type) in entries)
                {
                    if (!HasData(id))
                    {
                        results[id] = default;
                        continue;
                    }

                    var record = ESaveDatabase.GetData(tableName, id);

                    try
                    {
                        string json = ESave.Settings.encryptionMethod == Settings.ESaveSettings.EncryptionMethod.AES
                            ? record.data.AESDecrypt(ESave.Settings.aesKey.FromBase64String(), record.iv)
                            : record.data.ToUTF8String();

                        results[id] = json.ToObject(type);
                    }
                    catch
                    {
                        results[id] = default;
                    }
                }

                return results;
            }, Settings.ESaveSettings.MultithreadMode.Minor);

            return operation;
        }

        /// <summary>
        /// Gets a Vector4 by ID.
        /// <param name="id">The ID of the data.</param>
        /// <param name="defaultValue">A default value to fallback to in case the data doesn't exist.</param>
        /// <returns>The save operation that stores the result (Vector4).</returns>
        public SaveOperation<Vector4> GetVector4(string id, Vector4 defaultValue = default)
        {
            var operation = GetData<SavableVector>(id);
            var boundOperation = new SaveOperation<Vector4>();
            boundOperation.BindStart(operation, (x) =>
            {
                if (x == null)
                {
                    return defaultValue;
                }

                return x.vector4Value;
            });
            return boundOperation;
        }

        /// <summary>
        /// Gets a Vector3 by ID.
        /// <param name="id">The ID of the data.</param>
        /// <param name="defaultValue">A default value to fallback to in case the data doesn't exist.</param>
        /// <returns>The save operation that stores the result (Vector3).</returns>
        public SaveOperation<Vector3> GetVector3(string id, Vector3 defaultValue = default)
        {
            var operation = GetData<SavableVector>(id);
            var boundOperation = new SaveOperation<Vector3>();
            boundOperation.BindStart(operation, (x) =>
            {
                if (x == null)
                {
                    return defaultValue;
                }

                return x.vector3Value;
            });
            return boundOperation;
        }

        /// <summary>
        /// Gets a Vector2 by ID.
        /// <param name="id">The ID of the data.</param>
        /// <param name="defaultValue">A default value to fallback to in case the data doesn't exist.</param>
        /// <returns>The save operation that stores the result (Vector2).</returns>
        public SaveOperation<Vector2> GetVector2(string id, Vector2 defaultValue = default)
        {
            var operation = GetData<SavableVector>(id);
            var boundOperation = new SaveOperation<Vector2>();
            boundOperation.BindStart(operation, (x) =>
            {
                if (x == null)
                {
                    return defaultValue;
                }

                return x.vector2Value;
            });
            return boundOperation;
        }

        /// <summary>
        /// Gets a Vector3Int by ID.
        /// <param name="id">The ID of the data.</param>
        /// <param name="defaultValue">A default value to fallback to in case the data doesn't exist.</param>
        /// <returns>The save operation that stores the result (Vector3Int).</returns>
        public SaveOperation<Vector3Int> GetVector3Int(string id, Vector3Int defaultValue = default)
        {
            var operation = GetData<SavableVectorInt>(id);
            var boundOperation = new SaveOperation<Vector3Int>();
            boundOperation.BindStart(operation, (x) =>
            {
                if (x == null)
                {
                    return defaultValue;
                }

                return x.vector3IntValue;
            });
            return boundOperation;
        }

        /// <summary>
        /// Gets a Vector2Int by ID.
        /// <param name="id">The ID of the data.</param>
        /// <param name="defaultValue">A default value to fallback to in case the data doesn't exist.</param>
        /// <returns>The save operation that stores the result (Vector2Int).</returns>
        public SaveOperation<Vector2Int> GetVector2Int(string id, Vector2Int defaultValue = default)
        {
            var operation = GetData<SavableVectorInt>(id);
            var boundOperation = new SaveOperation<Vector2Int>();
            boundOperation.BindStart(operation, (x) =>
            {
                if (x == null)
                {
                    return defaultValue;
                }

                return x.vector2IntValue;
            });
            return boundOperation;
        }

        /// <summary>
        /// Gets a Quaternion by ID.
        /// <param name="id">The ID of the data.</param>
        /// <param name="defaultValue">A default value to fallback to in case the data doesn't exist.</param>
        /// <returns>The save operation that stores the result (Quaternion).</returns>
        public SaveOperation<Quaternion> GetQuaternion(string id, Quaternion defaultValue = default)
        {
            var operation = GetData<SavableVector>(id);
            var boundOperation = new SaveOperation<Quaternion>();
            boundOperation.BindStart(operation, (x) =>
            {
                if (x == null)
                {
                    return defaultValue;
                }

                return x.quaternionValue;
            });
            return boundOperation;
        }

        /// <summary>
        /// Gets a color by ID.
        /// <param name="id">The ID of the data.</param>
        /// <param name="defaultValue">A default value to fallback to in case the data doesn't exist.</param>
        /// <returns>The save operation that stores the result (Color).</returns>
        public SaveOperation<Color> GetColor(string id, Color defaultValue = default)
        {
            var operation = GetData<SavableVector>(id);
            var boundOperation = new SaveOperation<Color>();
            boundOperation.BindStart(operation, (x) =>
            {
                if (x == null)
                {
                    return defaultValue;
                }

                return x.colorValue;
            });
            return boundOperation;
        }

        /// <summary>
        /// Gets a SavableTransform by ID.
        /// </summary>
        /// <param name="id">The ID of the data.</param>
        /// <param name="defaultValue">A default value to fallback to in case the data doesn't exist.</param>
        /// <returns>The save operation that stores the result (SavableTransform).</returns>
        public SaveOperation<SavableTransform> GetTransform(string id, SavableTransform defaultValue = default)
        {
            return GetData(id, defaultValue);
        }

        /// <summary>
        /// Gets a SavableRectTransform by ID.
        /// </summary>
        /// <param name="id">The ID of the data.</param>
        /// <param name="defaultValue">A default value to fallback to in case the data doesn't exist.</param>
        /// <returns>The save operation that stores the result (SavableRectTransform).</returns>
        public SaveOperation<SavableRectTransform> GetRectTransform(string id, SavableRectTransform defaultValue = default)
        {
            return GetData(id, defaultValue);
        }

        /// <summary>
        /// Checks if data with a specific ID exists.
        /// </summary>
        /// <param name="id">The data ID.</param>
        /// <returns>True if the data with the specific ID exists. Otherwise, false.</returns>
        public bool HasData(string id)
        {
            return ESaveDatabase.HasData(ActiveTableName, id);
        }

        /// <summary>
        /// Checks if a save state is empty (no saved data exists).
        /// </summary>
        /// <returns>True if the save state is empty. Otherwise, false.</returns>
        public bool IsEmpty()
        {
            return !ESaveDatabase.HasAnyData(ActiveTableName);
        }
    }
}
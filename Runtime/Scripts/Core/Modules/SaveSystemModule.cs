using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;
using core.gameplay;
using System.IO;
using System.Linq;
using System.Text;
using Newtonsoft.Json;
using static core.GameManager;
using static core.IO;

namespace core.modules
{
    [System.Serializable]
    public struct GameSaveData
    {
        // Pair of actor persistent id with pairs of data  
        public SaveDataPairs<string, SaveDataPairs<string, string>> GameData;
        public SaveDataPairs<string, string> ConfigData;

        public void InitData()
        {
            GameData = new SaveDataPairs<string, SaveDataPairs<string, string>>();
            ConfigData = new SaveDataPairs<string, string>();
        }
    }

    [System.Serializable]
    public class SaveDataPairs<Type, T>
    {
        public List<Type> keys;
        public List<T> values;

        public void AddData(Type key, T value)
        {
            if (keys == null || values == null)
            {
                keys = new List<Type>();
                values = new List<T>();

                keys.Add(key);
                values.Add(value);
            }
            else if (keys.Contains(key))
                values[GetKeyID(key)] = value;
            else
            {
                keys.Add(key);
                values.Add(value);
            }
        }

        public bool ContainsKey(Type key)
        {
            if (keys != null)
                return keys.Contains(key);
            else
                return false;
        }

        private int GetKeyID(Type key)
        {
            int id = keys.IndexOf(key);
            return id;
        }

        public T GetData(Type key, T defaultData)
        {
            if (keys != null && keys.Contains(key))
                return values[GetKeyID(key)];
            else
                return defaultData;
        }

        public T GetData(Type key)
        {
            return values[GetKeyID(key)];
        }
    }

    public class SaveSystemModule : BaseModule
    {
        public GameSaveData gameSaveData = new GameSaveData();

        public override void onInitialize()
        {
            gameSaveData.InitData();

            // Load config data immediately
            SaveSystem_LoadConfigData();
        }

        private void SaveSystem_LoadConfigData()
        {
            // Has to be async and have a saving state lockup
        }

        private void SaveSystem_SaveConfigData()
        {
            // Has to be async and have a saving state lockup
        }

        /// <summary>
        /// Saves into memory a pair of data. This pair is associated with a unique actor and consists of a key of type string and a value of type T. 
        /// </summary>
        public void SaveSystem_GameData_Set<T>(string actorGUID, string key, T data)
        {
            string dataParse = DataToBinaryString(data);

            if (gameSaveData.GameData.ContainsKey(actorGUID))
                gameSaveData.GameData.GetData(actorGUID).AddData(key, dataParse);
            else
            {
                gameSaveData.GameData.AddData(actorGUID, new SaveDataPairs<string, string>());
                gameSaveData.GameData.GetData(actorGUID).AddData(key, dataParse);
            }
        }

        /// <summary>
        /// Returns a pair of data from memory with a specific key of type string 
        /// </summary>
        public T SaveSystem_GameData_Get<T>(string actorGUID, string key, T defaultData)
        {
            string stringDefaultData = DataToBinaryString(defaultData);

            if (gameSaveData.GameData.ContainsKey(actorGUID))
            {
                string rawData = gameSaveData.GameData.GetData(actorGUID).GetData(key, stringDefaultData);
                return BinaryStringToData<T>(rawData);
            }
            else
                return defaultData;
        }
        
        /// <summary>
        /// Tells Save System Module to save data to disk. This process is async and the SaveSystem event can be used to determine the current state 
        /// </summary>
        public void SaveSystem_Game_Save()
        {
            // Save data to file
            EventManager.Trigger("SaveSystem", new Dictionary<string, object> { { "isSaving", true } });
            string path = GetSavePath();

            Debug.Log("Saving data to: " + path);

            IO.WriteDataToFile<GameSaveData>(path, gameSaveData, true, true, onSaveDataSuccess);
        }

        /// <summary>
        /// Tells Save System Module to load data from disk into memory. This process is async and the SaveSystem event can be used to determine the current state 
        /// </summary>
        public void SaveSystem_Game_Load()
        {
            // Load and process data from file
            EventManager.Trigger("SaveSystem", new Dictionary<string, object> { { "isLoading", true } });

            string path = GetSavePath();

            Debug.Log("Loading data from: " + path);

            IO.ReadDataFromFile<GameSaveData>(path, true, onLoadDataSuccess);
        }

        private string GetSavePath()
        {
            string path = Path.Combine(Application.persistentDataPath, "savedata");

            if (!Directory.Exists(path))
                Directory.CreateDirectory(path);

            return Path.Combine(path, "data.dat");
        }

        private void onSaveDataSuccess()
        {
            Debug.Log("SAVE SUCESSFULL!");
            EventManager.Trigger("SaveSystem", new Dictionary<string, object> { { "isSaving", false } });
        }

        private void onLoadDataSuccess(GameSaveData data)
        {
            Debug.Log("LOAD SUCESSFULL!");
            gameSaveData = data;
            EventManager.Trigger("SaveSystem", new Dictionary<string, object> { { "isLoading", false } });
        }
    }
}
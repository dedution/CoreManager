using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Threading.Tasks;
using UnityEngine;

namespace core
{
    public class IO
    {
        public static void ReadDataFromFile(string filePath, bool isAsync = false, Action<string> onSuccess = null, Action onFailure = null)
        {
            if (!File.Exists(filePath))
            {
                if (onFailure != null)
                    onFailure.Invoke();

                return;
            }

            // On Main thread
            if (!isAsync)
            {
                StreamReader reader = new StreamReader(filePath);
                string data = reader.ReadToEnd();
                reader.Close();

                if (onSuccess != null)
                    onSuccess.Invoke(data);
            }
            // Async task
            else
                ReadTextAsync(filePath, onSuccess);
        }

        public static void ReadDataFromFile<T>(string filePath, bool isAsync = false, Action<T> onSuccess = null, Action onFailure = null)
        {
            if (isAsync)
            {
                ReadDataAsync<T>(filePath, onSuccess, onFailure);
                return;
            }

            FileStream file;

            if (!File.Exists(filePath))
            {
                if (onFailure != null)
                    onFailure.Invoke();

                return;
            }
            else
                file = File.OpenRead(filePath);

            BinaryFormatter bf = new BinaryFormatter();
            T data = (T)bf.Deserialize(file);
            file.Close();

            if (onSuccess != null)
                onSuccess.Invoke(data);
        }

        #region Async Methods
        private static async Task ReadTextAsync(string filePath, Action<string> onSuccess = null)
        {
            StreamReader reader = new StreamReader(filePath);
            string data = await reader.ReadToEndAsync();
            reader.Close();

            if (onSuccess != null)
                onSuccess.Invoke(data);
        }

        private static async Task ReadDataAsync<T>(string filePath, Action<T> onSuccess = null, Action onFailure = null)
        {
            if (!File.Exists(filePath))
            {
                if (onFailure != null)
                    onFailure.Invoke();
            }
            else
            {
                byte[] result;

                using (FileStream SourceStream = File.Open(filePath, FileMode.Open))
                {
                    result = new byte[SourceStream.Length];
                    await SourceStream.ReadAsync(result, 0, (int)SourceStream.Length);
                }

                BinaryFormatter bf = new BinaryFormatter();
                T data;

                using (MemoryStream ms = new MemoryStream(result))
                {
                    data = (T)bf.Deserialize(ms);
                }

                if (onSuccess != null)
                    onSuccess.Invoke(data);
            }
        }

        private static async Task WriteTextAsync(string filePath, string data, Action onSuccess = null)
        {
            StreamWriter writer = new StreamWriter(filePath, false);
            await writer.WriteAsync(data);
            writer.Close();

            if (onSuccess != null)
                onSuccess.Invoke();
        }

        private static async Task WriteBinaryAsync<T>(string filePath, T data, bool canOverwrite = true, Action onSuccess = null, Action onFailure = null)
        {
            if (File.Exists(filePath))
            {
                if (!canOverwrite && onFailure != null)
                {
                    onFailure.Invoke();
                    return;
                }
            }

            byte[] result;
            BinaryFormatter bf = new BinaryFormatter();

            using (MemoryStream ms = new MemoryStream())
            {
                bf.Serialize(ms, data);
                result = ms.ToArray();
            }

            using (FileStream fs = new FileStream(filePath, FileMode.OpenOrCreate, FileAccess.Write))
            {
                await fs.WriteAsync(result, 0, result.Length);
            }

            if (onSuccess != null)
                onSuccess.Invoke();
        }

        #endregion

        public static void WriteDataToFile(string filePath, string data, bool canOverwrite = true, bool isAsync = false, Action onSuccess = null, Action onFailure = null)
        {
            if (File.Exists(filePath) && !canOverwrite)
            {
                if (onFailure != null)
                    onFailure.Invoke();

                return;
            }

            if (!isAsync)
            {
                StreamWriter writer = new StreamWriter(filePath, false);
                writer.Write(data);
                writer.Close();

                if (onSuccess != null)
                    onSuccess.Invoke();
            }
            else
                WriteTextAsync(filePath, data, onSuccess);
        }

        public static void WriteDataToFile<T>(string filePath, T data, bool canOverwrite = true, bool isAsync = false, Action onSuccess = null, Action onFailure = null)
        {
            if (isAsync)
            {
                WriteBinaryAsync<T>(filePath, data, canOverwrite, onSuccess, onFailure);
                return;
            }

            FileStream file;

            if (File.Exists(filePath))
            {
                if (canOverwrite)
                    file = File.OpenRead(filePath);
                else
                {
                    if (onFailure != null)
                        onFailure.Invoke();

                    return;
                }
            }
            else
                file = File.Create(filePath);

            BinaryFormatter bf = new BinaryFormatter();
            bf.Serialize(file, data);
            file.Close();

            if (onSuccess != null)
                onSuccess.Invoke();
        }

        public static void ReadJSONFromFile<T>(string filePath, bool isAsync, Action<T> onSuccess = null, Action onFailure = null)
        {
            ReadDataFromFile(filePath, isAsync, (string data) =>
            {
                if (onSuccess != null)
                    onSuccess.Invoke(ParseFromJSON<T>(data));
            }, onFailure);
        }

        public static void WriteJSONToFile<T>(string filePath, T data, bool canOverwrite = true, bool isAsync = false, Action onSuccess = null, Action onFailure = null)
        {
            string dataParsed = ParseToJSON(data);

            WriteDataToFile(filePath, dataParsed, canOverwrite, isAsync, () =>
            {
                if (onSuccess != null)
                    onSuccess.Invoke();

            }, onFailure);
        }

        public static string ParseToJSON<T>(T data)
        {
            return JsonUtility.ToJson(data);
        }

        public static T ParseFromJSON<T>(string data)
        {
            return JsonUtility.FromJson<T>(data);
        }

        // Convert an object to a byte array
        private static byte[] ObjectToByteArray<T>(T obj)
        {
            if (obj == null)
                return null;

            BinaryFormatter bf = new BinaryFormatter();
            MemoryStream ms = new MemoryStream();
            bf.Serialize(ms, obj);

            return ms.ToArray();
        }

        // Convert a byte array to an Object
        private static T ByteArrayToObject<T>(byte[] arrBytes)
        {
            MemoryStream memStream = new MemoryStream();
            BinaryFormatter binForm = new BinaryFormatter();
            memStream.Write(arrBytes, 0, arrBytes.Length);
            memStream.Seek(0, SeekOrigin.Begin);
            T obj = (T)binForm.Deserialize(memStream);

            return obj;
        }

        public static string DataToBinaryString<T>(T originalData)
        {
            byte[] dataBytes = IO.ObjectToByteArray(originalData);
            string dataParse = BitConverter.ToString(dataBytes);

            return dataParse;
        }

        public static T BinaryStringToData<T>(string byteStringData)
        {
            byte[] data = Array.ConvertAll<string, byte>(byteStringData.Split('-'), s => Convert.ToByte(s, 16));
            return IO.ByteArrayToObject<T>(data);
        }
    }
}
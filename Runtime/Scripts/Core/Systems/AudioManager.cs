using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.IO;

namespace core.modules
{
    [System.Serializable]
    public class AudioData
    {
        public AudioData()
        {

        }

        public string[] audioclips;
    }

    public static class AudioManager
    {
        // TODO:
        // Loading audio for UI
        // Controller audio support
        // Implement support for audio occlusion

        private static List<AudioSource> AudioSourcePool = new List<AudioSource>();
        private static Dictionary<string, AudioClip> LoadedAudioData = new Dictionary<string, AudioClip>();
        private static int AudioSourcePoolID = 0;
        private static GameObject PoolRoot;
        private static AudioManagerCoroutineRunner CoroutineRunner;
        private const int POOLSIZE = 30;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSplashScreen)]
        public static void Init()
        {
            if (PoolRoot != null)
                Object.Destroy(PoolRoot);

            AudioSourcePool.Clear();
            LoadedAudioData.Clear();
            AudioSourcePoolID = 0;

            // Populate pool of audio sources
            PopulatePool();

            // Load audio from streaming assets. This data is persistent, load with caution.
            LoadAudioFromAssets();
        }

        private static void LoadAudioFromAssets()
        {
            // StreamingAssets/Data/Audio.asset -- AssetBundle containing this persistent data
            var audioPackPath = Application.streamingAssetsPath + "/data/audio";
            CoroutineRunner.StartCoroutine(AsyncLoadAudioPack(audioPackPath));
        }

        private static IEnumerator AsyncLoadAudioPack(string path)
        {
            if(!File.Exists(path))
            {
                Debug.LogWarning("Audio data not found!");
                yield break;
            }

            var bundleLoadRequest = AssetBundle.LoadFromFileAsync(path);
            yield return bundleLoadRequest;

            var myLoadedAssetBundle = bundleLoadRequest.assetBundle;

            if (myLoadedAssetBundle == null)
            {
                Debug.LogError("Failed to load Audio AssetBundle!");
                yield break;
            }
            
            // Load audio.json, which contains all the data about the files being loaded
            var audioConfigLR = myLoadedAssetBundle.LoadAssetAsync<TextAsset>("audio");
            yield return audioConfigLR;

            TextAsset audioConfig = audioConfigLR.asset as TextAsset;

            if (audioConfig == null)
            {
                Debug.LogError("Audio config reading failed!");
                yield break;
            }

            AudioData manifest = JsonUtility.FromJson<AudioData>(audioConfig.text);

            foreach(string clipID in manifest.audioclips)
            {
                var assetLoadRequest = myLoadedAssetBundle.LoadAssetAsync<AudioClip>(clipID);
                yield return assetLoadRequest;

                AudioClip audioClip = assetLoadRequest.asset as AudioClip;

                LoadedAudioData[clipID] = audioClip;
            }
            
            myLoadedAssetBundle.Unload(false);
        }

        private static void PopulatePool()
        {
            PoolRoot = new GameObject("Audio Source Pool");
            Object.DontDestroyOnLoad(PoolRoot);
            CoroutineRunner = PoolRoot.AddComponent<AudioManagerCoroutineRunner>();

            for(int i = 0; i < POOLSIZE; i++)
            {
                GameObject newASource_obj = new GameObject("ASource_" + i);
                newASource_obj.transform.SetParent(PoolRoot.transform);
                AudioSource newASource = newASource_obj.AddComponent<AudioSource>();
                ConfigNewASource(newASource);
                AudioSourcePool.Add(newASource);
            }
        }

        private static void ConfigNewASource(AudioSource source)
        {
            
        }

        private static void MoveNextPool()
        {
            if(AudioSourcePoolID < POOLSIZE -1)
                AudioSourcePoolID++;
            else
                AudioSourcePoolID = 0;
        }

        public static void ResetAll()
        {
            for(int i = 0; i < POOLSIZE; i++)
            {
                ResetAudio(i);
            }
        }

        public static void ResetAudio(int IDx)
        {
            AudioSource source = AudioSourcePool[IDx];
            source.Stop();
            ConfigNewASource(source);
        }

        public static void ResetAudio(AudioSource source)
        {
            source.Stop();
            ConfigNewASource(source);
        }

        public static AudioSource PlayAudio(AudioClip clip, Vector3 audioPosition = new Vector3(), bool isLoop = false, bool is2D = true)
        {
            AudioSource source = GetNextAudio();
            source.clip = clip;
            source.loop = isLoop;
            source.transform.position = audioPosition;
            source.Play();

            return source;
        }

        public static AudioSource PlayAudio(string clipID, Vector3 audioPosition = new Vector3(), bool isLoop = false)
        {
            if(!LoadedAudioData.ContainsKey(clipID))
                return null;

            AudioSource source = GetNextAudio();
            source.clip = LoadedAudioData[clipID];
            source.loop = isLoop;
            source.transform.position = audioPosition;
            source.Play();

            return source;
        }

        public static AudioSource GetNextAudio()
        {
            AudioSource source = AudioSourcePool[AudioSourcePoolID];
            MoveNextPool();
            return source;
        }
    }

    internal sealed class AudioManagerCoroutineRunner : MonoBehaviour
    {
    }
}

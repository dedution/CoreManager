using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using core.modules;
using System;
using static core.GameManager;
using static UnityEngine.InputSystem.InputAction;
using core.console;

namespace core.gameplay
{
    [Serializable]
    public struct ActorsaveData
    {
        public bool Enabled;
        public string GUID;
        public void GenerateGUID()
        {
            if (string.IsNullOrWhiteSpace(GUID))
            {
                GUID = System.Guid.NewGuid().ToString();
            }
        }
    }



    public abstract class GameActor : MonoBehaviour
    {
        struct InputReference
        {
            public string action;
            public InputCallbackType callback_type;
            public Action<CallbackContext> callback;

            public InputReference(string action, InputCallbackType callback_type, Action<CallbackContext> callback)
            {
                this.action = action;
                this.callback_type = callback_type;
                this.callback = callback;
            }
        }

        enum InputCallbackType
        {
            Pressed,
            Released,
            Hold
        }

        // Variables
        [Header("Actor Params")]
        public bool actorUpdatesViaManager = false;

        [Header("Save System")]
        public ActorsaveData saveDataParameters = new ActorsaveData();

        // Input helpers
        private Dictionary<string, List<InputReference>> inputCallbacks = new Dictionary<string, List<InputReference>>();

        void Start()
        {
            // Register Actor
            ActOnModule((ActorModule module) => { module.RegisterActor(this); });

            // Initialize actor
            onStart();
        }

        protected virtual void onStart()
        { }

        // Called via Actor Manager Module
        public virtual void onUpdate()
        { }

        protected T SaveSystem_GetData<T>(string dataKey, T defaultData)
        {
            T data = defaultData;

            if (saveDataParameters.Enabled)
                ActOnModule((SaveSystemModule module) => { data = module.SaveSystem_GameData_Get(saveDataParameters.GUID, dataKey, defaultData); }, true);

            return data;
        }

        protected void SaveSystem_SetData<T>(string dataKey, T saveData)
        {
            if (saveDataParameters.Enabled)
                ActOnModule((SaveSystemModule module) => { module.SaveSystem_GameData_Set(saveDataParameters.GUID, dataKey, saveData); }, true);
        }

        private void OnDestroy()
        {
            // Unregister Actor
            ActOnModule((ActorModule module) => { module.UnregisterActor(this); });
            ClearAllRegisteredActions();
            onDestroy();
        }

        protected virtual void onDestroy()
        {
        }

        #region Helpers

        protected static Argument[] NoArgs()
        {
            return new Argument[] { };
        }

        private void AddToCallbacks(string action, InputCallbackType callback_type, Action<CallbackContext> logicAction, string map = "Player")
        {
            InputReference reference = new InputReference(action, callback_type, logicAction);

            if (!inputCallbacks.ContainsKey(map))
            {
                inputCallbacks.Add(map, new List<InputReference>());
            }

            inputCallbacks[map].Add(reference);
        }

        protected void RegisterActionPressed(string action, Action<CallbackContext> logicAction, string map = "Player")
        {
            InputManager.onActionPressed(action, logicAction, map);
            AddToCallbacks(action, InputCallbackType.Pressed, logicAction, map);
        }

        protected void RegisterActionHold(string action, Action<CallbackContext> logicAction, string map = "Player")
        {
            InputManager.onActionHold(action, logicAction, map);
            AddToCallbacks(action, InputCallbackType.Hold, logicAction, map);
        }

        protected void RegisterActionReleased(string action, Action<CallbackContext> logicAction, string map = "Player")
        {
            InputManager.onActionReleased(action, logicAction, map);
            AddToCallbacks(action, InputCallbackType.Released, logicAction, map);
        }

        protected void ClearAllRegisteredActions()
        {
            foreach (string map in inputCallbacks.Keys)
            {
                foreach (InputReference input_ref in inputCallbacks[map])
                {
                    switch (input_ref.callback_type)
                    {
                        case InputCallbackType.Pressed:
                            {
                                InputManager.UnsubscribeToActionPressed(input_ref.action, input_ref.callback, map);
                                break;
                            }
                        case InputCallbackType.Hold:
                            {
                                InputManager.UnsubscribeToActionHold(input_ref.action, input_ref.callback, map);
                                break;
                            }
                        case InputCallbackType.Released:
                            {
                                InputManager.UnsubscribeToActionReleased(input_ref.action, input_ref.callback, map);
                                break;
                            }
                    }
                }
            }
            inputCallbacks.Clear();
        }
        #endregion
    }
}
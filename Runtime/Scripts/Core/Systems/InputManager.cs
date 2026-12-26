using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine.InputSystem;
using Codice.Client.BaseCommands;

namespace core.modules
{
    public class InputManager
    {
        private static PlayerInput m_PlayerInput;
        private static InputActionAsset m_GameActionAsset;

        public static void Init()
        {
            m_PlayerInput = GameManager.CreateBehaviorOnDummy<PlayerInput>();
            m_PlayerInput.notificationBehavior = PlayerNotifications.InvokeUnityEvents;
            m_GameActionAsset = ScriptableObject.CreateInstance<InputActionAsset>();

            InputActionAsset default_actions = LoadActionAssetConfiguration("Input/DefaultInputAsset");
            InputActionAsset game_actions = LoadActionAssetConfiguration("Input/InputAsset");

            m_GameActionAsset = game_actions == null ? default_actions : game_actions;

            SetAssetConfiguration(m_GameActionAsset);
        }
        
        private static void SetAssetConfiguration(InputActionAsset asset, string currentActionMap = "Player")
        {
            if (m_PlayerInput == null)
                return;

            // Set the action asset
            m_PlayerInput.actions = asset;
            m_PlayerInput.actions.Enable();

            // Refresh maps otherwise weird behavior may happen on first input
            foreach (InputActionMap map in m_PlayerInput.actions.actionMaps)
            {
                map.Enable();
                map.Disable();
            }

            SwitchCurrentMap(currentActionMap);
        }

        public static string GetCurrentScheme()
        {
            if (m_PlayerInput == null)
                return "";

            return m_PlayerInput.currentControlScheme;
        }

        public static bool IsUsingGamepad()
        {
            if (m_PlayerInput == null)
                return false;

            return m_PlayerInput.currentControlScheme == "Gamepad";
        }

        public static InputActionAsset LoadActionAssetConfiguration(string asset, string currentActionMap = "Player", bool useAsync = false)
        {
            InputActionAsset inputData = Resources.Load<InputActionAsset>(asset);

            if (inputData != null)
                return inputData;
            else
                Debug.LogWarning($"[RESOURCES] Input Asset {asset} not found!");
            return null;
        }

        public static void SwitchCurrentMap(string map)
        {
            if (m_PlayerInput == null)
                return;

            // Set the action asset
            m_PlayerInput.SwitchCurrentActionMap(map);
        }

        public static string GetCurrentMap()
        {
            if (m_PlayerInput == null)
                return "";

            return m_PlayerInput.currentActionMap.name;
        }

        public static void RestoreCurrentMap()
        {
            if (m_PlayerInput == null)
                return;

            SwitchCurrentMap(m_PlayerInput.defaultActionMap);
        }

        /* button was pressed or is held */
        public static void onActionHold(string action, Action<InputAction.CallbackContext> logicAction, string map = "Player")
        {
            if (m_PlayerInput == null)
                return;

            if (m_PlayerInput.actions.FindActionMap(map).FindAction(action) != null)
                m_PlayerInput.actions.FindActionMap(map)[action].performed += logicAction;
        }

        public static void UnsubscribeToActionHold(string action, Action<InputAction.CallbackContext> logicAction, string map = "Player")
        {
            if (m_PlayerInput == null)
                return;

            if (m_PlayerInput.actions.FindActionMap(map).FindAction(action) != null)
                m_PlayerInput.actions.FindActionMap(map)[action].performed -= logicAction;
        }

        /* button was pressed */
        public static void onActionPressed(string action, Action<InputAction.CallbackContext> logicAction, string map = "Player")
        {
            if (m_PlayerInput == null)
                return;

            if (m_PlayerInput.actions.FindActionMap(map).FindAction(action) != null)
                m_PlayerInput.actions.FindActionMap(map)[action].started += logicAction;
        }

        /* button was released */
        public static void onActionReleased(string action, Action<InputAction.CallbackContext> logicAction, string map = "Player")
        {
            if (m_PlayerInput == null)
                return;

            if (m_PlayerInput.actions.FindActionMap(map).FindAction(action) != null)
                m_PlayerInput.actions.FindActionMap(map)[action].canceled += logicAction;
        }

        public static void UnsubscribeToActionPressed(string action, Action<InputAction.CallbackContext> logicAction, string map = "Player")
        {
            if (m_PlayerInput == null)
                return;

            if (m_PlayerInput.actions.FindActionMap(map).FindAction(action) != null)
                m_PlayerInput.actions.FindActionMap(map)[action].started -= logicAction;
        }

        public static void UnsubscribeToActionReleased(string action, Action<InputAction.CallbackContext> logicAction, string map = "Player")
        {
            if (m_PlayerInput == null)
                return;

            if (m_PlayerInput.actions.FindActionMap(map).FindAction(action) != null)
                m_PlayerInput.actions.FindActionMap(map)[action].canceled -= logicAction;
        }

        public static bool IsActionPressed(string action, string map = "Player")
        {
            if (m_PlayerInput == null)
                return false;

            if (m_PlayerInput.actions.FindActionMap(map).FindAction(action) != null)
                return m_PlayerInput.actions.FindActionMap(map)[action].IsPressed();
            else
                return false;
        }

        public static bool IsActionReleased(string action, string map = "Player")
        {
            if (m_PlayerInput == null)
                return false;

            if (m_PlayerInput.actions.FindActionMap(map).FindAction(action) != null)
                return m_PlayerInput.actions.FindActionMap(map)[action].WasReleasedThisFrame();
            else
                return false;
        }

        public static bool IsActionPressedThisFrame(string action, string map = "Player")
        {
            if (m_PlayerInput == null)
                return false;

            if (m_PlayerInput.actions.FindActionMap(map).FindAction(action) != null)
                return m_PlayerInput.actions.FindActionMap(map)[action].WasPressedThisFrame();
            else
                return false;
        }

        // Read direct values from action
        public static T ReadActionValue<T>(string action, bool checkReleased = false, string map = "Player", T defaultValue = default(T)) where T : struct
        {
            if (m_PlayerInput == null)
                return default;

            InputAction inputAction = m_PlayerInput.actions.FindActionMap(map)[action];

            if (inputAction != null && !checkReleased)
                return inputAction.ReadValue<T>();
            else
                return (inputAction == null || inputAction.WasReleasedThisFrame()) ? defaultValue : inputAction.ReadValue<T>();
        }

        // Here for now
        public static void LimitGamepadToFirst()
        {
            if (m_PlayerInput == null)
                return;

            m_PlayerInput.currentActionMap.devices = new[] { Gamepad.all[0] };
        }
    }
}
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;

namespace TechStoreSimulator
{
    // One cursor policy for nested menus. Gameplay never owns input while a menu is open.
    public static class StoreUIInput
    {
        public static bool Blocked
        {
            get
            {
                var manager = GameManager.Instance;
                var campaign = manager ? manager.GetComponent<BusinessCampaign>() : null;
                var inventory = manager ? manager.GetComponent<InventoryUI>() : null;
                var map = Object.FindFirstObjectByType<global::TechStoreMiniMap>();
                return MainMenuUI.IsOpen || Time.timeScale == 0f ||
                    (campaign && campaign.UIOpen) || (inventory && inventory.IsVisible) || (map && map.Expanded);
            }
        }
        public static void RefreshCursor()
        {
            bool blocked = Blocked;
            Cursor.lockState = blocked ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = blocked;
        }
        public static void EnsureEventSystem()
        {
            var system = EventSystem.current;
            if (!system) system = Object.FindFirstObjectByType<EventSystem>();
            if (!system) system = new GameObject("Store EventSystem", typeof(EventSystem)).GetComponent<EventSystem>();
            system.enabled = true;
            var module = system.GetComponent<InputSystemUIInputModule>();
            foreach (var other in system.GetComponents<BaseInputModule>())
                if (other != module) other.enabled = false;
            if (!module) module = system.gameObject.AddComponent<InputSystemUIInputModule>();
            module.enabled = true;
            if (module.point == null || module.leftClick == null) module.AssignDefaultActions();
        }
    }
}

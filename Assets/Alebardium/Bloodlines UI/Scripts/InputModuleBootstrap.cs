using UnityEngine;
using UnityEngine.EventSystems;

namespace BloodlinesUI
{
    [RequireComponent(typeof(EventSystem))]
    [DefaultExecutionOrder(-100)]
    public class InputModuleBootstrap : MonoBehaviour
    {
        private void Awake()
        {
            if (EventSystem.current != null && EventSystem.current.gameObject != gameObject)
            {
                gameObject.SetActive(false);
                return;
            }

#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
            var inputModuleType = System.Type.GetType(
                "UnityEngine.InputSystem.UI.InputSystemUIInputModule, Unity.InputSystem");
            if (inputModuleType == null)
            {
                return;
            }

            var legacyModule = GetComponent<StandaloneInputModule>();
            if (legacyModule != null)
            {
                legacyModule.enabled = false;
                Destroy(legacyModule);
            }

            if (GetComponent(inputModuleType) == null)
            {
                var module = gameObject.AddComponent(inputModuleType);

                var assignDefaults = inputModuleType.GetMethod(
                    "AssignDefaultActions",
                    System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
                if (assignDefaults != null)
                {
                    assignDefaults.Invoke(module, null);
                }
            }
#endif
        }
    }
}

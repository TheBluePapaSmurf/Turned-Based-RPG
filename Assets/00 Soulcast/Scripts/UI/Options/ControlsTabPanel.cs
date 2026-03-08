using System.Collections.Generic;
using UnityEngine;

namespace Soulcast.UI.Options
{
    /// <summary>
    /// Displays all control bindings in the Controls tab of the Options menu.
    /// Instantiates a ControlBindingRow prefab for every entry in the binding list.
    /// </summary>
    public class ControlsTabPanel : MonoBehaviour
    {
        [Header("Layout")]
        [Tooltip("Container under which all binding rows are spawned")]
        [SerializeField] private Transform bindingRowContainer;

        [Tooltip("Prefab that contains a ControlBindingRow component")]
        [SerializeField] private GameObject controlBindingRowPrefab;

        [Header("Bindings")]
        [Tooltip("List of all control bindings shown to the player")]
        [SerializeField] private List<ControlBindingData> controlBindings = new List<ControlBindingData>
        {
            new ControlBindingData { actionDisplayName = "Move",           keyLabel = "WASD"        },
            new ControlBindingData { actionDisplayName = "Run",            keyLabel = "Left Shift"  },
            new ControlBindingData { actionDisplayName = "Jump",           keyLabel = "Space"       },
            new ControlBindingData { actionDisplayName = "Attack",         keyLabel = "Left Mouse"  },
            new ControlBindingData { actionDisplayName = "Interact",       keyLabel = "E"           },
            new ControlBindingData { actionDisplayName = "Open Inventory", keyLabel = "I"           },
        };

        private readonly List<GameObject> spawnedRows = new List<GameObject>();

        private void OnEnable()
        {
            BuildRows();
        }

        private void OnDisable()
        {
            ClearRows();
        }

        /// <summary>Clears existing rows and rebuilds them from the binding list.</summary>
        private void BuildRows()
        {
            ClearRows();

            if (controlBindingRowPrefab == null)
            {
                Debug.LogError("[ControlsTabPanel] ControlBindingRow prefab is not assigned!");
                return;
            }

            if (bindingRowContainer == null)
            {
                Debug.LogError("[ControlsTabPanel] Binding row container is not assigned!");
                return;
            }

            foreach (ControlBindingData bindingData in controlBindings)
            {
                GameObject rowObject = Instantiate(controlBindingRowPrefab, bindingRowContainer);
                ControlBindingRow row = rowObject.GetComponent<ControlBindingRow>();

                if (row != null)
                {
                    row.Populate(bindingData);
                }
                else
                {
                    Debug.LogWarning("[ControlsTabPanel] ControlBindingRow component not found on prefab!");
                }

                spawnedRows.Add(rowObject);
            }
        }

        /// <summary>Destroys all instantiated binding rows.</summary>
        private void ClearRows()
        {
            foreach (GameObject rowObject in spawnedRows)
            {
                if (rowObject != null)
                    Destroy(rowObject);
            }

            spawnedRows.Clear();
        }
    }
}

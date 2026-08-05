using System.Collections;
using UnityEngine;

namespace dpn
{
    /// <summary>
    /// Hides all controller/ray/pointer visuals on start while keeping input fully functional.
    /// </summary>
    [RequireComponent(typeof(DpnCameraRig))]
    public class DpnVisualSuppressor : MonoBehaviour
    {
        void Start()
        {
            // Coroutine delays one frame so DpnPointerManager.Start() runs first,
            // otherwise it re-enables the pointer after we disable it.
            StartCoroutine(SuppressAfterStart());
        }

        private IEnumerator SuppressAfterStart()
        {
            yield return null;

            SuppressPointerVisuals();
            SuppressControllerModels();
        }

        private void SuppressPointerVisuals()
        {
            if (DpnPointerManager.Instance == null)
            {
                Debug.LogWarning("DpnVisualSuppressor: DpnPointerManager not found.");
                return;
            }

            DpnPointerManager.Instance.IsPointerEnabled = false;
            DpnPointerManager.Instance.IsRayEnabled = false;
        }

        private void SuppressControllerModels()
        {
            // Flip / Daydream controllers — no SetModelVisible, disable MeshRenderers directly
            var daydreamControllers = GetComponentsInChildren<DpnDaydreamController>(includeInactive: true);
            foreach (var controller in daydreamControllers)
            {
                var renderers = controller.GetComponentsInChildren<MeshRenderer>(includeInactive: true);
                foreach (var r in renderers)
                    r.enabled = false;
            }

            if (daydreamControllers.Length == 0)
                Debug.LogWarning("DpnVisualSuppressor: No controller found in children.");
        }
    }
}

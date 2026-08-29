using UnityEngine;

namespace HippoLib.MVC
{
    /// <summary>
    /// Component attached to the root Customer Prefab.
    /// Manages the visual child attachment, animations, and world-space interactions
    /// for an active customer in the 3D scene.
    /// </summary>
    public class CustomerActor : MonoBehaviour
    {
        [Header("Anchors & Components")]
        [Tooltip("Transform slot where the 3D visual prefab is instantiated as a child.")]
        public Transform VisualAnchor;

        [Tooltip("Optional Animator component for customer idle, talk, or walk-away states.")]
        public Animator Animator;

        public CustomerModel Model { get; private set; }
        public GameObject CurrentVisual { get; private set; }

        public void Initialize(CustomerModel model)
        {
            Model = model;

            // Spawn the customer's 3D visual prefab under the anchor
            if (model != null && model.VisualPrefab != null)
            {
                SetVisual(model.VisualPrefab);
            }

            if (Model != null)
            {
                Model.OnWalkedAway += HandleWalkedAway;
            }
        }

        private void OnDestroy()
        {
            if (Model != null)
            {
                Model.OnWalkedAway -= HandleWalkedAway;
            }
        }

        public void SetVisual(GameObject visualPrefab)
        {
            if (CurrentVisual != null)
            {
                Destroy(CurrentVisual);
                CurrentVisual = null;
            }

            if (visualPrefab != null)
            {
                Transform parent = VisualAnchor != null ? VisualAnchor : transform;
                CurrentVisual = Instantiate(visualPrefab, parent.position, parent.rotation, parent);
                
                // If the visual has an Animator, automatically hook it up
                if (Animator == null)
                {
                    Animator = CurrentVisual.GetComponentInChildren<Animator>();
                }
            }
        }

        private void HandleWalkedAway()
        {
            if (Animator != null)
            {
                Animator.SetTrigger("WalkAway");
            }
        }
    }
}

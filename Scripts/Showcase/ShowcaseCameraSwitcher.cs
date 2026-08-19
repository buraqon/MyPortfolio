using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

namespace HippoLib.Showcase
{
    public class ShowcaseCameraSwitcher : MonoBehaviour
    {
        [SerializeField] private CinemachineBrain brain;
        [SerializeField] private List<CinemachineCamera> shots = new();
        [SerializeField] private int activeShotIndex;

        private void Awake()
        {
            if (brain == null) return;
            var blend = brain.DefaultBlend;
            blend.Style = CinemachineBlendDefinition.Styles.Cut;
            brain.DefaultBlend = blend;
        }

        private void Start()
        {
            ApplyActiveShot();
        }

        private void Update()
        {
            if (Keyboard.current == null) return;
            if (Keyboard.current.rightArrowKey.wasPressedThisFrame) NextShot();
            if (Keyboard.current.leftArrowKey.wasPressedThisFrame) PreviousShot();
        }

        public void NextShot()
        {
            if (shots.Count == 0) return;
            CutTo((activeShotIndex + 1) % shots.Count);
        }

        public void PreviousShot()
        {
            if (shots.Count == 0) return;
            CutTo((activeShotIndex - 1 + shots.Count) % shots.Count);
        }

        public void CutTo(int index)
        {
            if (shots.Count == 0) return;
            activeShotIndex = Mathf.Clamp(index, 0, shots.Count - 1);
            ApplyActiveShot();
        }

        private void ApplyActiveShot()
        {
            for (var i = 0; i < shots.Count; i++)
            {
                var priority = shots[i].Priority;
                priority.Value = i == activeShotIndex ? 10 : 0;
                shots[i].Priority = priority;
            }
        }

        [ContextMenu("Find Shots In Children")]
        private void FindShotsInChildren()
        {
            shots = new List<CinemachineCamera>(GetComponentsInChildren<CinemachineCamera>(true));
#if UNITY_EDITOR
            UnityEditor.EditorUtility.SetDirty(this);
#endif
        }
    }
}

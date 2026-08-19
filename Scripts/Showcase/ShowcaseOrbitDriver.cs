using Unity.Cinemachine;
using UnityEngine;

namespace HippoLib.Showcase
{
    [RequireComponent(typeof(CinemachineCamera))]
    [RequireComponent(typeof(CinemachineOrbitalFollow))]
    public class ShowcaseOrbitDriver : MonoBehaviour
    {
        [SerializeField] private float degreesPerSecond = 15f;

        private CinemachineOrbitalFollow _orbitalFollow;

        private void Awake()
        {
            _orbitalFollow = GetComponent<CinemachineOrbitalFollow>();
        }

        private void Update()
        {
            _orbitalFollow.HorizontalAxis.Value += degreesPerSecond * Time.deltaTime;
        }
    }
}

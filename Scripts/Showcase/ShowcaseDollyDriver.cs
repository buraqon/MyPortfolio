using Unity.Cinemachine;
using UnityEngine;

namespace HippoLib.Showcase
{
    [RequireComponent(typeof(CinemachineCamera))]
    public class ShowcaseDollyDriver : MonoBehaviour
    {
        [SerializeField] private Transform pointA;
        [SerializeField] private Transform pointB;
        [SerializeField] private float duration = 6f;
        [SerializeField] private bool pingPong = true;

        private float _time;

        private void Update()
        {
            _time += Time.deltaTime;
            var t = pingPong ? Mathf.PingPong(_time / duration, 1f) : Mathf.Clamp01(_time / duration);
            transform.position = Vector3.Lerp(pointA.position, pointB.position, t);
        }
    }
}

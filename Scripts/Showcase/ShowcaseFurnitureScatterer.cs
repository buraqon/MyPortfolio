using System.Collections.Generic;
using UnityEngine;

namespace HippoLib.Showcase
{
    public class ShowcaseFurnitureScatterer : MonoBehaviour
    {
        [SerializeField] private GameObject[] furniturePrefabs;
        [SerializeField] private int count = 10;
        [SerializeField] private Vector2 areaSize = new Vector2(20f, 20f);
        [SerializeField] private float dropHeight = 1f;
        [SerializeField] private float maxLinearSpeed = 0.3f;
        [SerializeField] private float maxAngularSpeedDegrees = 20f;
        [SerializeField] private List<Rigidbody> spawnedFurniture = new();

        private void Awake()
        {
            foreach (var rigidbody in spawnedFurniture)
            {
                if (rigidbody != null)
                {
                    ApplyRandomTumble(rigidbody);
                }
            }
        }

        [ContextMenu("Disable Gravity")]
        public void DisableGravity() => SetGravityEnabled(false);

        [ContextMenu("Enable Gravity")]
        public void EnableGravity() => SetGravityEnabled(true);

        public void SetGravityEnabled(bool gravityEnabled)
        {
            foreach (var rigidbody in spawnedFurniture)
            {
                if (rigidbody == null)
                {
                    continue;
                }

                rigidbody.useGravity = gravityEnabled;

                if (!gravityEnabled)
                {
                    rigidbody.transform.rotation = Random.rotation;
                    ApplyRandomTumble(rigidbody);
                }
            }
        }

        private void ApplyRandomTumble(Rigidbody rigidbody)
        {
            rigidbody.linearVelocity = Random.insideUnitSphere * maxLinearSpeed;
            rigidbody.angularVelocity = Random.insideUnitSphere * (maxAngularSpeedDegrees * Mathf.Deg2Rad);
        }

        [ContextMenu("Scatter")]
        private void Scatter()
        {
            Clear();

            if (furniturePrefabs == null || furniturePrefabs.Length == 0)
            {
                Debug.LogWarning("ShowcaseFurnitureScatterer: no furniture prefabs assigned.");
                return;
            }

            for (var i = 0; i < count; i++)
            {
                var prefab = furniturePrefabs[Random.Range(0, furniturePrefabs.Length)];
                var position = transform.position + new Vector3(
                    Random.Range(-areaSize.x * 0.5f, areaSize.x * 0.5f),
                    dropHeight,
                    Random.Range(-areaSize.y * 0.5f, areaSize.y * 0.5f));
                var rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);

#if UNITY_EDITOR
                var instance = UnityEditor.PrefabUtility.InstantiatePrefab(prefab, transform) as GameObject;
                instance.transform.SetPositionAndRotation(position, rotation);
#else
                var instance = Instantiate(prefab, position, rotation, transform);
#endif

                var rigidbody = instance.GetComponent<Rigidbody>();
                if (rigidbody != null)
                {
                    spawnedFurniture.Add(rigidbody);
                }
            }
        }

        [ContextMenu("Clear")]
        private void Clear()
        {
            for (var i = transform.childCount - 1; i >= 0; i--)
            {
                DestroyImmediate(transform.GetChild(i).gameObject);
            }

            spawnedFurniture.Clear();
        }
    }
}

using System.Collections.Generic;
using UnityEngine;

public class MapInterfaceManager : MonoBehaviour
{
    [Header("Map Components")]
    [SerializeField] private RectTransform mapArea;
    [SerializeField] private GameObject errorPrefab;

    private readonly List<GameObject> _spawnedErrors = new List<GameObject>();

    public void ClearErrors()
    {
        for (int i = 0; i < _spawnedErrors.Count; i++)
        {
            if (_spawnedErrors[i] != null)
            {
                Destroy(_spawnedErrors[i]);
            }
        }
        _spawnedErrors.Clear();
    }
    
    public GameObject SpawnErrorInMap()
    {
        GameObject spawned = SpawnErrorInMap(mapArea, errorPrefab);
        if (spawned != null)
        {
            _spawnedErrors.Add(spawned);
        }
        return spawned;
    }

    private GameObject SpawnErrorInMap(RectTransform targetArea, GameObject prefabToSpawn)
    {
        if (targetArea == null || prefabToSpawn == null) return null;

        GameObject instance = Instantiate(prefabToSpawn, targetArea);

        if (!instance.TryGetComponent(out RectTransform itemRect))
        {
            Debug.LogError("Error prefab needs a RectTransform.");
            Destroy(instance);
            return null;
        }

        itemRect.anchorMin = itemRect.anchorMax = itemRect.pivot = new Vector2(0.5f, 0.5f);

        Vector2 size = itemRect.rect.size;
        itemRect.anchoredPosition = FindFreePosition(targetArea.rect.size, size);

        return instance;
    }

    private Vector2 FindFreePosition(Vector2 areaSize, Vector2 itemSize)
    {
        Vector2 range = Vector2.Max((areaSize - itemSize) * 0.5f, Vector2.zero);
        Vector2 best = Vector2.zero;
        float bestScore = -1f;

        for (int attempt = 0; attempt < 100; attempt++)
        {
            Vector2 candidate = new Vector2(
                Random.Range(-range.x, range.x),
                Random.Range(-range.y, range.y)
            );

            // A score of 1 or more means no overlap with any other error
            float score = float.MaxValue;
            foreach (GameObject other in _spawnedErrors)
            {
                if (other == null) continue;

                Vector2 delta = candidate - ((RectTransform)other.transform).anchoredPosition;
                float separation = Mathf.Max(
                    Mathf.Abs(delta.x) / Mathf.Max(itemSize.x, 1f),
                    Mathf.Abs(delta.y) / Mathf.Max(itemSize.y, 1f)
                );
                score = Mathf.Min(score, separation);
            }

            if (score >= 1f) return candidate;

            if (score > bestScore)
            {
                best = candidate;
                bestScore = score;
            }
        }

        return best; // least overlapping spot found
    }
}
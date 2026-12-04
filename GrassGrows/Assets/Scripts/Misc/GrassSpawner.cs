
using System.Collections.Generic;
using UnityEngine;

public class GrassSpawner : MonoBehaviour
{
    [Header("References")]
    public BoardGrid board;
    public PlayerController player;
    public Transform grassParent;

    [Header("Grass Prefabs")]
    public GameObject[] grassPrefabs;

    [Range(0f, 1f)]
    [Tooltip("Chance that each grid square receives grass. 1 = every square, 0.5 = half on average.")]
    public float density = 0.5f;

    [Header("Spawning")]
    public bool spawnOnStart = true;
    public bool randomRotation = false;

    private readonly Dictionary<Vector2Int, Grass> grassTiles =
        new Dictionary<Vector2Int, Grass>();

    private readonly List<GameObject> spawnedGrass =
        new List<GameObject>();

    private void Start()
    {
        if (!board)
            board = FindAnyObjectByType<BoardGrid>();

        if (!player)
            player = FindAnyObjectByType<PlayerController>();

        if (spawnOnStart)
            SpawnGrass();

        SubscribeToPlayer();
    }

    private void OnDestroy()
    {
        UnsubscribeFromPlayer();
    }

    private void SubscribeToPlayer()
    {
        if (!player) return;

        player.onAttackCellHit += CutGrassAt;
        player.onDashCellPassed += CutGrassAt;
    }

    private void UnsubscribeFromPlayer()
    {
        if (!player) return;

        player.onAttackCellHit -= CutGrassAt;
        player.onDashCellPassed -= CutGrassAt;
    }

    public void SpawnGrass()
    {
        if (!board)
        {
            Debug.LogWarning("GrassSpawner: No BoardGrid assigned!");
            return;
        }

        if (grassPrefabs == null || grassPrefabs.Length == 0)
        {
            Debug.LogWarning("GrassSpawner: No grass prefabs assigned!");
            return;
        }

        ClearGrass();

        density = Mathf.Clamp01(density);

        for (int x = 0; x < board.size.x; x++)
        {
            for (int y = 0; y < board.size.y; y++)
            {
                if (Random.value > density)
                    continue;

                Vector2Int cell = new Vector2Int(x, y);

                GameObject prefab = grassPrefabs[
                    Random.Range(0, grassPrefabs.Length)
                ];

                if (!prefab) continue;

                Vector3 position = board.CellToWorld(
                    cell,
                    prefab.transform.position.z
                );

                Quaternion rotation = randomRotation
                    ? Quaternion.Euler(0f, 0f, Random.Range(0, 4) * 90f)
                    : Quaternion.identity;

                GameObject instance = Instantiate(
                    prefab,
                    position,
                    rotation,
                    grassParent ? grassParent : transform
                );

                instance.name = $"Grass_{x}_{y}";

                Grass grass = instance.GetComponent<Grass>();

                if (!grass)
                    grass = instance.AddComponent<Grass>();

                grass.Init();

                grassTiles[cell] = grass;
                spawnedGrass.Add(instance);
            }
        }
    }

    private void CutGrassAt(Vector2Int cell)
    {
        if (!grassTiles.TryGetValue(cell, out Grass grass))
            return;

        if (!grass) return;

        grass.Cut();
        grassTiles.Remove(cell);
    }

    public void ClearGrass()
    {
        foreach (GameObject grass in spawnedGrass)
        {
            if (grass)
                Destroy(grass);
        }

        spawnedGrass.Clear();
        grassTiles.Clear();
    }
}

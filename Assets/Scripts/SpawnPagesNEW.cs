
using UnityEngine;

public class SpawnPagesNEW : MonoBehaviour
{
    private const int PageCount = 8;

    [Header("Pages")]
    [SerializeField] private GameObject[] pages = new GameObject[PageCount];

    [Header("Spawn Points")]
    [SerializeField] private GameObject[] page1SpawnPoints;
    [SerializeField] private GameObject[] page2SpawnPoints;
    [SerializeField] private GameObject[] page3SpawnPoints;
    [SerializeField] private GameObject[] page4SpawnPoints;
    [SerializeField] private GameObject[] page5SpawnPoints;
    [SerializeField] private GameObject[] page6SpawnPoints;
    [SerializeField] private GameObject[] page7SpawnPoints;
    [SerializeField] private GameObject[] page8SpawnPoints;

    [Header("Seed")]
    [SerializeField] private bool useFixedSeed = false;

    [SerializeField, Range(1, 4)] private int a = 1;
    [SerializeField, Range(1, 4)] private int b = 1;
    [SerializeField, Range(1, 4)] private int c = 1;
    [SerializeField, Range(1, 4)] private int d = 1;
    [SerializeField, Range(1, 4)] private int e = 1;
    [SerializeField, Range(1, 4)] private int f = 1;
    [SerializeField, Range(1, 4)] private int g = 1;
    [SerializeField, Range(1, 4)] private int h = 1;

    private GameObject[][] spawnPoints;

    private void Start()
    {
        InitializeSpawnPoints();

        if (!useFixedSeed)
            GenerateSeed();

        MovePagesToSeed();
    }

    private void InitializeSpawnPoints()
    {
        spawnPoints = new GameObject[][]
        {
            page1SpawnPoints,
            page2SpawnPoints,
            page3SpawnPoints,
            page4SpawnPoints,
            page5SpawnPoints,
            page6SpawnPoints,
            page7SpawnPoints,
            page8SpawnPoints
        };
    }

    [ContextMenu("Regenerate Seed")]
    private void RegenerateSeed()
    {
        InitializeSpawnPoints();

        if (!useFixedSeed)
            GenerateSeed();

        MovePagesToSeed();
    }

    private void GenerateSeed()
    {
        a = Random.Range(1, 5);
        b = Random.Range(1, 5);
        c = Random.Range(1, 5);
        d = Random.Range(1, 5);
        e = Random.Range(1, 5);
        f = Random.Range(1, 5);
        g = Random.Range(1, 5);
        h = Random.Range(1, 5);

        Debug.Log($"Generated Pages Seed: {a}{b}{c}{d}{e}{f}{g}{h}");
    }

    private void MovePagesToSeed()
    {
        int[] seed = { a, b, c, d, e, f, g, h };

        Debug.Log("Start moving pages to their seeds");

        for (int i = 0; i < PageCount; i++)
        {
            if (pages == null || i >= pages.Length || pages[i] == null)
            {
                Debug.LogWarning($"Page {i + 1} is missing.", this);
                continue;
            }

            if (spawnPoints[i] == null)
            {
                Debug.LogWarning($"Spawn points for page {i + 1} are missing.", this);
                continue;
            }

            int spawnIndex = seed[i] - 1;

            if (spawnIndex < 0 || spawnIndex >= spawnPoints[i].Length)
            {
                Debug.LogWarning($"Invalid spawn index for page {i + 1}.", this);
                continue;
            }

            GameObject spawnPoint = spawnPoints[i][spawnIndex];

            if (spawnPoint == null)
            {
                Debug.LogWarning($"Spawn point {spawnIndex + 1} for page {i + 1} is missing.", this);
                continue;
            }

            pages[i].transform.SetPositionAndRotation(
                spawnPoint.transform.position,
                spawnPoint.transform.rotation
            );
        }
    }
}

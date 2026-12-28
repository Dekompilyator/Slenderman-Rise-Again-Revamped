using UnityEngine;

public class SpawnPages : MonoBehaviour
{
    [SerializeField] private GameObject[] pages;
    [SerializeField] private GameObject[] page1SpawnPoints, page2SpawnPoints, page3SpawnPoints, page4SpawnPoints, page5SpawnPoints, page6SpawnPoints, page7SpawnPoints, page8SpawnPoints;

    private int a, b, c, d, e, f, g, h;

    private void Start()
    {
        GenerateSeed();
        MovePagesToSeed();
    }
	
    [ContextMenu("Regenerate Seed")]
    private void RegenerateSeed()
    {
        GenerateSeed();
        MovePagesToSeed();
    }

    private void GenerateSeed()
    {
        a = Random.RandomRange(1, 5);
        b = Random.RandomRange(1, 5);
        c = Random.RandomRange(1, 5);
        d = Random.RandomRange(1, 5);
        e = Random.RandomRange(1, 5);
        f = Random.RandomRange(1, 5);
        g = Random.RandomRange(1, 5);
        h = Random.RandomRange(1, 5);

        Debug.Log($"Generated Pages Seed: {a}{b}{c}{d}{e}{f}{g}{h}");
    }

    private void MovePagesToSeed()
    {
        //Debug.Log("Start moving pages to their seeds");

        // Page 1
        pages[0].transform.SetPositionAndRotation(page1SpawnPoints[a - 1].transform.position, page1SpawnPoints[a - 1].transform.rotation);

        // Page 2
        pages[1].transform.SetPositionAndRotation(page2SpawnPoints[b - 1].transform.position, page2SpawnPoints[b - 1].transform.rotation);
    }

}

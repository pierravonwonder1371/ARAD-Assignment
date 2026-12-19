using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;

//Script writing assisted by ChatGPT.
//ChatGPT was asked to refine certain aspects of the script,
//this was done for debugging the plate and donuts spawning in (sometimes they would not show up, or they would show up in the wrong orientation).
public class PrefabCreator : MonoBehaviour
{
    [SerializeField] private GameObject platePrefab;
    [SerializeField] private Vector3 prefabOffset;
    [SerializeField] private Vector3 prefabRotation;
    [SerializeField] private GameManager gameManager;
    [SerializeField] private GameObject[] donutPrefabs;
    [SerializeField] private int totalDonuts = 10;

    private GameObject plate;
    private List<GameObject> donuts = new List<GameObject>();
    private ARTrackedImageManager aRTrackedImageManager;
    public Transform PlateTransform => plate != null ? plate.transform : null;

    private void OnEnable()
    {
        aRTrackedImageManager = gameObject.GetComponent<ARTrackedImageManager>();
        if (aRTrackedImageManager != null)
        {
            aRTrackedImageManager.enabled = true;
            aRTrackedImageManager.trackablesChanged.AddListener(OnImageChanged);
        }
    }

    private void OnDisable()
    {
        if (aRTrackedImageManager != null)
        {
            aRTrackedImageManager.trackablesChanged.RemoveListener(OnImageChanged);
        }
    }

    public void SpawnDonuts()
    {
        donuts.RemoveAll(donut => donut == null);
        while (donuts.Count < totalDonuts)
        {
            SpawnDonut();
        }
    }

    //Donuts are spawned at random locations and are rotated randomly.
    //The prefab used is randomly chosen from a predetermined list.
    private void SpawnDonut()
    {
        float radius = 3.0f;

        if (plate == null || donutPrefabs.Length == 0)
            return;

        float angle = Random.Range(0f, Mathf.PI * 2f);
        float randomRadius = Random.Range(0.3f, radius);

        float x = Mathf.Cos(angle) * randomRadius;
        float z = Mathf.Sin(angle) * randomRadius;
        float y = Random.Range(0f, 2.5f);

        float rotateX = Random.Range(0f, 180f);
        float rotateY = Random.Range(0f, 180f);
        float rotateZ = Random.Range(0f, 180f);

        Vector3 donutPosition = new Vector3(x, y, z);

        int randomIndex = Random.Range(0, donutPrefabs.Length);

        GameObject selectedDonut = donutPrefabs[randomIndex];
        GameObject donut = Instantiate(selectedDonut, plate.transform);
            
        donut.transform.localPosition = donutPosition;
        donut.transform.localRotation = Quaternion.Euler(rotateX, rotateY, rotateZ);

        donuts.Add(donut);
    }

    //For every donut that is collected, a copy is made to place on the plate, while the original is removed.
    public void RemoveDonut(GameObject donut)
    {
        if (donut == null)
            return;

        donuts.Remove(donut);
        Destroy(donut);
        SpawnDonuts();
    }
    
    //When the tracked image (Donut Girl) is detected, the donut plate and donuts are spawned in.
    //This also triggers StartGame() in GameManager, and the game will start tracking the values for time and score.
    private void OnImageChanged(ARTrackablesChangedEventArgs<ARTrackedImage> obj)
    {
        foreach (ARTrackedImage image in obj.added)
        {
            Debug.Log("Tracked image detected: " + image.referenceImage.name);
            if (image.referenceImage.name == "DonutGirl" && plate == null)
            {
                plate = Instantiate(platePrefab);
                plate.transform.position = image.transform.position + prefabOffset;
                Quaternion rotationOffset = Quaternion.Euler(90f, 0f, 0f);
                plate.transform.rotation = image.transform.rotation * rotationOffset;
                Debug.Log("Your plate has been placed down. Get stacking!");
                SpawnDonuts();

                if (gameManager != null)
                {
                    gameManager.StartGame();
                }
            }
        }
    }
}

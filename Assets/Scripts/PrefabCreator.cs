using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
public class PrefabCreator : MonoBehaviour
{
    [SerializeField] private GameObject platePrefab;
    [SerializeField] private Vector3 prefabOffset;
    [SerializeField] private Vector3 prefabRotation;
    [SerializeField] private GameObject instructionsPanel;

    private GameObject plate;
    private ARTrackedImageManager aRTrackedImageManager;
    public Transform PlateTransform => plate != null ? plate.transform : null;

    [SerializeField] private GameManager gameManager;
    [SerializeField] private GameObject[] donutPrefabs;
    [SerializeField] private int totalDonuts = 10;

    private List<GameObject> donuts = new List<GameObject>();

    private void OnEnable()
    {
        aRTrackedImageManager = gameObject.GetComponent<ARTrackedImageManager>();
        if (aRTrackedImageManager != null)
        {
            aRTrackedImageManager.enabled = false;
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

    private void Update()
    {
        if (instructionsPanel != null &&
            instructionsPanel.activeInHierarchy)
        {
            if (aRTrackedImageManager != null &&
                aRTrackedImageManager.enabled)
            {
                aRTrackedImageManager.enabled = false;
            }
        }
        else
        {
            if (aRTrackedImageManager != null &&
                !aRTrackedImageManager.enabled)
            {
                aRTrackedImageManager.enabled = true;
            }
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

    public void RemoveDonut(GameObject donut)
    {
        if (donut == null)
            return;

        donuts.Remove(donut);
        Destroy(donut);
        SpawnDonuts();
    }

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

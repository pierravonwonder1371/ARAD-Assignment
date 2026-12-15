using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
public class PrefabCreator : MonoBehaviour
{
    [SerializeField] private GameObject Prefab;
    [SerializeField] private Vector3 prefabOffset;
    private GameObject plate;
    private ARTrackedImageManager aRTrackedImageManager;
    private void OnEnable()
    {
        aRTrackedImageManager = gameObject.GetComponent<ARTrackedImageManager>();
        aRTrackedImageManager.trackablesChanged.AddListener(OnImageChanged);
    }
    private void OnDisable()
    {
        if (aRTrackedImageManager != null)
        {
            aRTrackedImageManager.trackablesChanged.RemoveListener(OnImageChanged);
        }
    }
    private void OnImageChanged(ARTrackablesChangedEventArgs<ARTrackedImage> obj)
    {
        foreach (ARTrackedImage image in obj.added)
        {
            Debug.Log("Tracked image detected: " + image.referenceImage.name);
            plate = Instantiate(Prefab, image.transform);
            plate.transform.position += prefabOffset;
            Debug.Log("Your plate has been placed down. Get stacking!");
        }
    }
}

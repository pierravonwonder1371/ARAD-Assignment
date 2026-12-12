using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
public class PrefabCreator : MonoBehaviour
{
    [SerializeField] private GameObject dragonPrefab;
    [SerializeField] private Vector3 prefabOffset;
    private GameObject dragon;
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
            dragon = Instantiate(dragonPrefab, image.transform);
            dragon.transform.position += prefabOffset;
            Debug.Log("Dragon created!");
        }
    }
}

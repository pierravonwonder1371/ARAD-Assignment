using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class DonutInteraction : MonoBehaviour
{
    [SerializeField] private Camera arCamera;
    [SerializeField] private PrefabCreator prefabCreator;
    [SerializeField] private GameManager gameManager;
    [SerializeField] private float stackHeight = 0.14f;
    [SerializeField] private GameObject instructionsPanel;
    [SerializeField] private float animationDuration = 0.35f;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip stackSound;

    private int donutsStacked = 0;

    private void Update()
    {
        if (instructionsPanel != null && instructionsPanel.activeInHierarchy)
            return;

        if (gameManager == null || !gameManager.IsGameActive)
            return;

        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            Vector2 touchPosition = Touchscreen.current.primaryTouch.position.ReadValue();
            HandleDonutSelection(touchPosition);
        }
        else if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            Vector2 mousePosition = Mouse.current.position.ReadValue();
            HandleDonutSelection(mousePosition);
        }
    }

    private void HandleDonutSelection(Vector2 screenPosition)
    {
        if (arCamera == null || prefabCreator == null)
            return;

        Ray ray = arCamera.ScreenPointToRay(screenPosition);

        RaycastHit hit;

        if (Physics.Raycast(ray, out hit))
        {
            Transform current = hit.collider.transform;

            while (current != null)
            {
                if (current.CompareTag("Regular") || current.CompareTag("Choco") || current.CompareTag("Rainbow"))
                {
                    StackDonut(current.gameObject);
                    return;
                }

                current = current.parent;
            }
        }
    }

    private IEnumerator AnimateDonut(Transform donut, Vector3 startPosition, Vector3 targetPosition)
    {
        float elapsedTime = 0f;

        while (elapsedTime < animationDuration)
        {
            elapsedTime += Time.deltaTime;

            float t = elapsedTime / animationDuration;

            donut.localPosition = Vector3.Lerp(startPosition, targetPosition, t);

            yield return null;
        }

        donut.localPosition = targetPosition;
    }

    private void StackDonut(GameObject donut)
    {
        if (!gameManager.IsGameActive)
            return;

        string donutTag = donut.tag;
        Transform plate = prefabCreator.PlateTransform;

        if (plate == null || donut == null)
            return;

        GameObject stackedDonut = Instantiate(donut, plate);
        Vector3 startPosition = stackedDonut.transform.localPosition;
        Vector3 targetPosition = new Vector3(0, donutsStacked * stackHeight + 0.1f, 0);

        //stackedDonut.transform.localPosition = new Vector3(0, donutsStacked * stackHeight + 0.1f, 0);
        stackedDonut.transform.localRotation = Quaternion.identity;
        stackedDonut.tag = "Untagged";
        StartCoroutine(AnimateDonut(stackedDonut.transform, startPosition, targetPosition));
        prefabCreator.RemoveDonut(donut);

        if (audioSource != null && stackSound != null)
        {
            audioSource.PlayOneShot(stackSound);
        }

        donutsStacked++;
        GameManager.Instance.AddPoint(donutTag);
        Debug.Log("Donut stacked! Total: " + donutsStacked);
    }
}

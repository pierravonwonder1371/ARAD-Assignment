using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

//Script writing assisted by ChatGPT.
//ChatGPT was asked to refine certain aspects of the script,
//this was mainly done for animating and UI adjustments.
public class DonutInteraction : MonoBehaviour
{
    [SerializeField] private Camera arCamera;
    [SerializeField] private PrefabCreator prefabCreator;
    [SerializeField] private GameManager gameManager;
    [SerializeField] private float stackHeight = 0.14f;
    [SerializeField] private float animationDuration = 0.35f;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip stackSound;
    [SerializeField] private GameObject floatingScorePrefab;
    [SerializeField] private RectTransform canvasRect;
    [SerializeField] private float fadeDuration = 1f;
    [SerializeField] private float floatHeight = 50f;

    private int donutsStacked = 0;

    //Every update, inputs are checked.
    //On mobile, this is done by tapping the screen.
    //For testing purposes, the mouse can also be used to click.
    private void Update()
    {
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

    //When the player taps on a donut, a ray is cast.
    //If it detects a collision with a donut (tagged with one of the three tags below), StackDonut() is triggered.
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

    //Interpolation is used to animate the donut stacking.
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

    //When a donut is clicked, its tag will determine the number of points received.
    //PointsEarned (TextMesh) is changed to reflect this.
    private IEnumerator ShowFloatingScore(GameObject donut, int points)
    {
        GameObject scoreObject = Instantiate(floatingScorePrefab, canvasRect);

        RectTransform scoreRect = scoreObject.GetComponent<RectTransform>();

        TMP_Text scoreText = scoreObject.GetComponentInChildren<TMP_Text>();
        CanvasGroup canvasGroup = scoreObject.GetComponent<CanvasGroup>();

        scoreText.text = "+" + points;

        //The location of the clicked donut is used to determine where this text shows up on the screen.
        Vector2 screenPosition = RectTransformUtility.WorldToScreenPoint(arCamera, donut.transform.position);

        RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, screenPosition, null, out Vector2 localPosition);

        scoreRect.anchoredPosition = localPosition;

        Vector2 startPosition = localPosition;
        Vector2 targetPosition = startPosition + Vector2.up * floatHeight;

        float elapsedTime = 0f;

        //PointsEarned fades out a few moments later.
        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;

            float t = elapsedTime / fadeDuration;

            scoreRect.anchoredPosition = Vector2.Lerp(startPosition, targetPosition, t);

            canvasGroup.alpha = 1f - t;

            yield return null;
        }

        Destroy(scoreObject);
    }

    //StackDonut is triggered when a donut is tapped.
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

        //When a donut neds to be stacked, its rotation is reset and it is given a new targetPosition.
        //targetPosition is determined by the position of the last donut that was added to the stack.
        //Interpolation is used to animate the donut stacking atop the previous one.
        stackedDonut.transform.localRotation = Quaternion.identity;
        stackedDonut.tag = "Untagged";
        StartCoroutine(AnimateDonut(stackedDonut.transform, startPosition, targetPosition));
        prefabCreator.RemoveDonut(donut);

        //A sound is also triggered whenever a donut is tapped/stacked.
        if (audioSource != null && stackSound != null)
        {
            audioSource.PlayOneShot(stackSound);
        }

        donutsStacked++;
        //The score value is updated depending on the value associated with each donut's tag (refer to GameManager).
        //PointsEarned is also triggered here.
        int points = GameManager.Instance.GetPoints(donutTag);
        GameManager.Instance.AddPoint(donutTag);
        StartCoroutine(ShowFloatingScore(donut, points));
        Debug.Log("Donut stacked! Total: " + donutsStacked);
    }
}
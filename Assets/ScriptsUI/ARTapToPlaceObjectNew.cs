using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using UnityEngine.EventSystems;

[RequireComponent(typeof(ARRaycastManager))]
public class ARTapToPlaceObjectNew : MonoBehaviour
{
    [SerializeField]
    private GameObject gameObjectToInstantiate;

    [SerializeField]
    private AnimalDisplayManager animalDisplayManager;

    private GameObject spawnedObject;

    private ARRaycastManager arRaycastManager;
    private Camera arCamera;

    private static readonly List<ARRaycastHit> arHits = new();

    private bool isDragging = false;

    // Nach dem Platzieren wird die Position gesperrt
    public bool placementLocked = false;

    private void Awake()
    {
        arRaycastManager = GetComponent<ARRaycastManager>();
        arCamera = Camera.main;
    }

    private void Update()
    {
        // Platzierung vollständig deaktivieren
        if (placementLocked)
            return;

        if (Touchscreen.current == null)
            return;

        var touch = Touchscreen.current.primaryTouch;

        Vector2 touchPosition = touch.position.ReadValue();

        // UI-Touches ignorieren
        if (IsTouchOverUI(touchPosition))
            return;

        //--------------------------------------------------
        // TOUCH BEGIN
        //--------------------------------------------------

        if (touch.press.wasPressedThisFrame)
        {
            // Prüfen, ob auf das Tier getippt wurde
            if (spawnedObject != null)
            {
                Ray ray = arCamera.ScreenPointToRay(touchPosition);

                if (Physics.Raycast(ray, out RaycastHit hit))
                {
                    if (hit.collider.gameObject == spawnedObject)
                    {
                        isDragging = true;
                        return;
                    }
                }
            }

            // Plane treffen
            if (arRaycastManager.Raycast(
                touchPosition,
                arHits,
                TrackableType.PlaneWithinPolygon))
            {
                Pose hitPose = arHits[0].pose;

                if (spawnedObject == null)
                {
                    // Tier platzieren
                    spawnedObject = Instantiate(
                        gameObjectToInstantiate,
                        hitPose.position,
                        hitPose.rotation);

                    // Quiz starten
                    QuizManager.Instance.ShowQuestion(
                        AnimalSelectionManager.SelectedAnimal);

                    // Platzierung sperren
                    placementLocked = true;
                }
                else
                {
                    // Tier verschieben
                    spawnedObject.transform.SetPositionAndRotation(
                        hitPose.position,
                        hitPose.rotation);
                }
            }
        }

        //--------------------------------------------------
        // DRAGGING
        //--------------------------------------------------

        if (isDragging && touch.press.isPressed)
        {
            if (arRaycastManager.Raycast(
                touchPosition,
                arHits,
                TrackableType.PlaneWithinPolygon))
            {
                Pose hitPose = arHits[0].pose;

                spawnedObject.transform.position =
                    hitPose.position;
            }
        }

        //--------------------------------------------------
        // TOUCH END
        //--------------------------------------------------

        if (touch.press.wasReleasedThisFrame)
        {
            isDragging = false;
        }
    }

    private bool IsTouchOverUI(Vector2 touchPosition)
    {
        if (EventSystem.current == null)
            return false;

        PointerEventData pointerData =
            new PointerEventData(EventSystem.current);

        pointerData.position = touchPosition;

        List<RaycastResult> results =
            new List<RaycastResult>();

        EventSystem.current.RaycastAll(pointerData, results);

        return results.Count > 0;
    }

    public void ResetPlacement()
    {
        placementLocked = false;
        isDragging = false;

        if (spawnedObject != null)
        {
            Destroy(spawnedObject);
            spawnedObject = null;
        }

        animalDisplayManager.ResetAnimals();
    }

}
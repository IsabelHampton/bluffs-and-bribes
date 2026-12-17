using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;
public class AR_Raycasting : MonoBehaviour
{
    ARRaycastManager raycastManager;
    ARPlaneManager planeManager;
    List<ARRaycastHit> hitObjects = new List<ARRaycastHit>();
    public GameObject ARTable;
    bool tableSpawned = false;

    private void Awake()
    {
        raycastManager = GetComponent<ARRaycastManager>();
        planeManager = GetComponent<ARPlaneManager>();
    }

    private void Update()
    {
        bool planeHit = false;
        hitObjects.Clear(); // Remove objects touched last frame

        // Iterate throug touches to find taps
        foreach(Touch touch in Touch.activeTouches)
        {
            if (touch.isTap)
            {
                planeHit = raycastManager.Raycast(touch.screenPosition, hitObjects, UnityEngine.XR.ARSubsystems.TrackableType.PlaneWithinPolygon);

            }
        }

        // If plane has been tapped spawn table
        if (planeHit && !tableSpawned)
        { 
            Debug.Log($"Planes hit: {hitObjects.Count}, {planeHit}");
            foreach(ARRaycastHit hit in hitObjects)
            {
                var plane = planeManager.GetPlane(hit.trackableId);

                // Go to next hit until plane is found
                if (plane == null)
                    continue;

                // Plane found - spawn table
                Instantiate(ARTable, plane.transform.position, plane.transform.rotation);

                // Disable AR components to stop more planes being found
                raycastManager.SetTrackablesActive(false);
                planeManager.SetTrackablesActive(false);

                tableSpawned = true;
                break; // Iterating can stop - found plane to spawn table
            }
        }

        // Disable AR components if table already spawned
        if (tableSpawned && raycastManager.enabled)
            raycastManager.enabled = false;
        if (tableSpawned && planeManager.enabled)
            planeManager.enabled = false;

    }
}

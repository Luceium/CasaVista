using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Oculus.Interaction;

public class ModelComponentUtils : MonoBehaviour
{
    public static void SetTransform(GameObject model)
    {
        // Get the main camera's transform
        Transform cameraTransform = Camera.main.transform;

        // Calculate the spawn position (a certain distance in front of the camera)
        Vector3 spawnPosition = cameraTransform.position + cameraTransform.forward; // 1.5 units in front of the camera
        model.transform.position = spawnPosition;

        // Orient the model to face the camera
        model.transform.rotation = Quaternion.LookRotation(-cameraTransform.forward, Vector3.up);

        // Dynamically scale the model based on its bounds or external decision
        Bounds modelBounds = GetModelBounds(model);
        float desiredSize = 1.0f; // Example: desired size of the largest dimension (LLM or user-defined)
        float maxDimension = Mathf.Max(modelBounds.size.x, modelBounds.size.y, modelBounds.size.z);

        if (maxDimension > 0)
        {
            float scaleFactor = desiredSize / maxDimension; // Calculate scale factor
            model.transform.localScale *= scaleFactor; // Apply uniform scaling
        }

        Debug.Log($"Model placed at {spawnPosition} with scale adjusted to fit desired size.");
    }

    public static void AddXRGrabInteraction(GameObject model)
    {
        // Add OVR Grabbable component
        OVRGrabbable grabbable = model.AddComponent<OVRGrabbable>();

        // Ensure Collider exists
        if (model.GetComponent<Collider>() == null)
        {
            BoxCollider boxCollider = model.AddComponent<BoxCollider>();
            boxCollider.size = GetModelBounds(model).size;
        }

        // Disable gravity (no physics interaction)
        Rigidbody rigidbody = model.AddComponent<Rigidbody>();
        rigidbody.useGravity = false;
        rigidbody.isKinematic = true;

        Debug.Log("Grab interaction added to model.");
    }

    private static Bounds GetModelBounds(GameObject model)
    {
        // Calculate the bounds of the entire model
        Bounds bounds = new Bounds(model.transform.position, Vector3.zero);
        foreach (Renderer renderer in model.GetComponentsInChildren<Renderer>())
        {
            bounds.Encapsulate(renderer.bounds);
        }
        return bounds;
    }
}

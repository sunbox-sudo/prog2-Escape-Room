using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteract : MonoBehaviour
{
    [Header("Config")]
    [SerializeField] private float maxRange = 3f;
    [SerializeField] private Transform cameraTransform;

    [Header("Ref")]
    [SerializeField] private InputActionReference controls;

    private void Update()
    {
        if (controls.action.WasPressedThisFrame())
        {
            Debug.Log("Plyer presed button");
            TryInteract();
        }
    }

    private void TryInteract()
    {
        Ray ray = new Ray(cameraTransform.position, cameraTransform.forward);

        if (!Physics.Raycast(ray, out RaycastHit hitInfo, maxRange))
        {
            Debug.Log("Way hit nothing");
            return;
        }

        Debug.Log("ray hit: " + hitInfo.collider.name);
        objectInteract interact = hitInfo.transform.GetComponentInParent<objectInteract>();
        if (interact == null)
        {
            Debug.Log("No obejctInteract on " + hitInfo.collider.name);
            return;
        }

        interact.action.Invoke();
        Debug.Log("Object interacted");
    }

    private void OnDrawGizmos()
    {
        if (cameraTransform == null) return;

        Gizmos.color = Color.red;
        Gizmos.DrawLine(
            cameraTransform.position,
            cameraTransform.position + cameraTransform.forward * maxRange);
    }
}
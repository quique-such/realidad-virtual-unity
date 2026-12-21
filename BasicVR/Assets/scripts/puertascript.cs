using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class CastleGate : MonoBehaviour
{
    public float openHeight = 5f;
    public float openSpeed = 2f;

    private bool isOpen = false;
    private bool isMoving = false;
    private Vector3 closedPosition;
    private Vector3 openPosition;

    void Start()
    {
        closedPosition = transform.position;
        openPosition = closedPosition + Vector3.up * openHeight;

        var interactable = GetComponent<XRBaseInteractable>();
        if (interactable != null)
        {
            interactable.selectEntered.AddListener(OpenFromInteract);
        }
    }

    private void OpenFromInteract(SelectEnterEventArgs args)
    {
        OpenDoor();
    }

    public void OpenDoor()
    {
        if (!isOpen && !isMoving)
        {
            StartCoroutine(OpenRoutine());
        }
    }

    private System.Collections.IEnumerator OpenRoutine()
    {
        isMoving = true;
        float elapsed = 0f;
        Vector3 start = transform.position;

        while (elapsed < 1f)
        {
            transform.position = Vector3.Lerp(start, openPosition, elapsed);
            elapsed += Time.deltaTime * openSpeed;
            yield return null;
        }

        transform.position = openPosition;
        isOpen = true;
        isMoving = false;
    }
}

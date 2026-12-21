using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class LeverTriggerSimple : MonoBehaviour
{
    public CastleGate puerta; // arrástrala en el inspector

    void Start()
    {
        var interactable = GetComponent<XRBaseInteractable>();
        if (interactable != null)
        {
            interactable.selectEntered.AddListener(OnPalancaTocada);
        }
    }

    private void OnPalancaTocada(SelectEnterEventArgs args)
    {
        Debug.Log("¡Palanca tocada!");
        if (puerta != null)
        {
            puerta.OpenDoor();
        }
    }
}

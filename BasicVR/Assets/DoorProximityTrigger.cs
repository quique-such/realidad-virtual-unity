using UnityEngine;

public class DoorProximityTrigger : MonoBehaviour
{
    public Animator animator;
    public string tagJugador = "Player";
    private int contadorJugadoresDentro = 0;

    private void Start()
    {
        if (animator != null)
        {
            animator.SetBool("isNear", false);
            Debug.Log("Inicio: isNear = false");
        }
        else
        {
            Debug.LogError("Animator no asignado al script DoorProximityTrigger.");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(tagJugador))
        {
            contadorJugadoresDentro++;
            Debug.Log($"OnTriggerEnter con {other.name} | Total dentro = {contadorJugadoresDentro}");

            if (contadorJugadoresDentro == 1)
            {
                if (animator != null)
                {
                    animator.SetBool("isNear", true);
                    Debug.Log("Parámetro isNear cambiado a: TRUE");
                }
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(tagJugador))
        {
            contadorJugadoresDentro--;
            Debug.Log($"OnTriggerExit con {other.name} | Total dentro = {contadorJugadoresDentro}");

            if (contadorJugadoresDentro <= 0)
            {
                contadorJugadoresDentro = 0; // Seguridad para que no baje de 0
                if (animator != null)
                {
                    animator.SetBool("isNear", false);
                    Debug.Log("Parámetro isNear cambiado a: FALSE");
                }
            }
        }
    }
}

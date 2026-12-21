using UnityEngine;

public class AutoDoorAnimator : MonoBehaviour
{
    public Animator animator;
    public string parameterName = "PlayerProximity"; // Debe coincidir con el parámetro bool del Animator

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (animator != null)
                animator.SetBool(parameterName, true);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (animator != null)
                animator.SetBool(parameterName, false);
        }
    }
}

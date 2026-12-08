using UnityEngine;

public class DeathZone : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController player = other.GetComponentInParent<PlayerController>();

        ShortstuffRagdoll ragdoll = other.GetComponentInParent<ShortstuffRagdoll>();

        if (player != null || ragdoll != null)
        {
            GameManager.Instance.PlayerDied();
        }
    }
}

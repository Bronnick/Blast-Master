using UnityEngine;

public class Explosion : MonoBehaviour
{
    [SerializeField] float radius = 3f;
    [SerializeField] float maxDamage = 50f;
    [SerializeField] LayerMask interactionLayers;

    void Start()
    {
        Explode();
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, radius);
    }

    void Explode()
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position, radius, interactionLayers, QueryTriggerInteraction.Ignore);
        foreach(Collider c in colliders)
        {
            Debug.Log(c.gameObject);
            PlayerHealth playerHealth;
            if(c.gameObject.TryGetComponent<PlayerHealth>(out playerHealth))
            {
                playerHealth.TakeDamage((int) maxDamage);
                break;
            }
        }
        //PlayerHealth playerHealth = colliders[1].gameObject.GetComponent<PlayerHealth>();
        
    }
}

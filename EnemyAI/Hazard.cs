using Components;
using UnityEngine;

public class Hazard : MonoBehaviour
{

    [SerializeField] private bool destoryOnDamage;

    private void OnCollisionEnter2D(UnityEngine.Collision2D collision) {
        if(collision.gameObject.TryGetComponent<PlayerController>(out PlayerController player)) {
            player.TakeDamage();

        }

        if(destoryOnDamage)
            Destroy(gameObject);
    }
}

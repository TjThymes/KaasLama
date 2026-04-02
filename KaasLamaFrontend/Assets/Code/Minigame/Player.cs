using UnityEngine;

public class Player : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private MiniganeManager manager;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.collider.tag == "Enemy")
        {
            manager.GameOver();
        }
    }
}

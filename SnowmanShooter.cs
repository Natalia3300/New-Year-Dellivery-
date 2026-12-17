using UnityEngine;

public class SnowmanShooter : MonoBehaviour
{
    [SerializeField] private GameObject snowballPrefab;
    [SerializeField] private Transform player;
    [SerializeField] private float shootDistance = 12f;
    [SerializeField] private float shootInterval = 2f;

    private float timer;

    private void Update()
    {
        if (player == null) return;

        float distance = Vector2.Distance(transform.position, player.position);
        if (distance <= shootDistance)
        {
            timer += Time.deltaTime;
            if (timer >= shootInterval)
            {
                Shoot();
                timer = 0f;
            }
        }
    }

    private void Shoot()
    {
        if (snowballPrefab == null) return;

        GameObject ball = Instantiate(snowballPrefab, transform.position, Quaternion.identity);
        Vector2 direction = (player.position - transform.position).normalized;
        Snowball snowballScript = ball.GetComponent<Snowball>();
        if (snowballScript != null)
        {
            snowballScript.SetDirection(direction);
        }
    }
}


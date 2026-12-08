
using UnityEngine;
using UnityEngine.SceneManagement;

public class Bumper : MonoBehaviour
{
    public float bounceForce = 15f;
    public int scoreValue = 100;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ball"))
        {
            Rigidbody ball = other.GetComponent<Rigidbody>();

            if (ball != null)
            {
                Vector3 direction = (ball.position - transform.position).normalized;

                ball.AddForce(direction * bounceForce, ForceMode.Impulse);

                ScoreManager scoreManager = FindFirstObjectByType<ScoreManager>();

                if (scoreManager != null)
                {
                    scoreManager.AddScore(scoreValue);
                }
            }
        }
    }
}

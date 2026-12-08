
using UnityEngine;

public class SpringLauncher : MonoBehaviour
{
    public float launchForce = 90f;

    private Rigidbody ball;

    void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Ball"))
        {
            ball = other.GetComponent<Rigidbody>();
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Ball"))
        {
            ball = null;
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Debug.Log("SPACE PRESSED!");

            if (ball != null)
            {
                Debug.Log("LAUNCHING BALL!");

                ball.AddForce(
                    (transform.forward + transform.up * 2f).normalized * launchForce,
                    ForceMode.Impulse
                );

                ball = null;
            }
            else
            {
                Debug.Log("NO BALL INSIDE SPRING!");
            }
        }
    }
}
using UnityEngine;

public class Teleport : MonoBehaviour
{
    public Transform TeleportPoint;

    void OnTriggerEnter(Collider hit)
    {

        if (hit.gameObject.name == "Ball")
        {
            hit.transform.position = TeleportPoint.position;
        }
    }
}
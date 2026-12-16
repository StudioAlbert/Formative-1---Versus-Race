using System;
using UnityEngine;

public class Banana : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.TryGetComponent(out PhysicMovement car))
        {
            Destroy(gameObject);   
        }
    }
}

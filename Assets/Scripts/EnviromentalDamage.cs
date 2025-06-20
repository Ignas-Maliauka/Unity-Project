using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnviromentalDamage : MonoBehaviour
{

    void Update()
    {
        
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.name == "Player")
        {
            //collision.gameObject.GetComponent<PlayerController>().health -= 20;

            //push player away... fix this
            Rigidbody rb = collision.gameObject.GetComponent<Rigidbody>();
            Vector3 veloc = -rb.linearVelocity;
            rb.AddForce(veloc * 3, ForceMode.Impulse);
        }
    }
}

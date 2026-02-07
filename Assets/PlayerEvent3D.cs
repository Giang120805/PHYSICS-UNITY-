using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerEvent3D : MonoBehaviour
{
    void OnCollisionEnter(Collision collision)
    {
        Debug.Log("OnCollisionEnter: Va chạm với " + collision.gameObject.name);
    }

    void OnTriggerEnter(Collider other)
    {
        Debug.Log("OnTriggerEnter: Đi vào vùng trigger " + other.gameObject.name);
    }
}
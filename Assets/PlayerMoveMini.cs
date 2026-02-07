using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMoveMini : MonoBehaviour
{
    public float speed = 5f;
    public float gravity = -9.8f;

    CharacterController cc;
    Vector3 velocity;

    void Start()
    {
        cc = GetComponent<CharacterController>();
    }

    void Update()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 move = transform.right * h + transform.forward * v;

        if (cc.isGrounded)
            velocity.y = -2f;

        velocity.y += gravity * Time.deltaTime;

        cc.Move((move * speed + velocity) * Time.deltaTime);
    }
}
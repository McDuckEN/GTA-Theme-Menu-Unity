using UnityEngine;
using System.Collections;

public class MoveCar : MonoBehaviour {

    public float moveForce = 1500f;   // قدرت حرکت
    public float turnSpeed = 80f;     // سرعت چرخش
    public float maxSpeed = 20f;      // حداکثر سرعت

    private Rigidbody rb;
    private float moveInput;
    private float turnInput;

    public Camera playCamera;
    private CharacterController controller;

    public Vector3 velocity;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.centerOfMass = new Vector3(0, -0.5f, 0); // ثبات ماشین
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        // جلوگیری از واژگونی یا پرواز
    }

    void Move()
    {
        moveInput = Input.GetAxis("Vertical");   // W/S
        turnInput = Input.GetAxis("Horizontal"); // A/D

        // جهت جلو روی زمین (Y=0 → جلوگیری از پرواز)
        Vector3 forwardDir = transform.forward;
        forwardDir.y = 0f;
        forwardDir.Normalize();

        // حرکت روی زمین
        if (rb.velocity.magnitude < maxSpeed)
        {
            rb.AddForce(forwardDir * moveInput * moveForce * Time.fixedDeltaTime, ForceMode.Force);
        }

        // چرخش در جهت حرکت
        if (Mathf.Abs(moveInput) > 0.1f)
        {
            float turn = turnInput * turnSpeed * Time.fixedDeltaTime * Mathf.Sign(moveInput);
            Quaternion turnRotation = Quaternion.Euler(0f, turn, 0f);
            rb.MoveRotation(rb.rotation * turnRotation);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.blue;
        Vector3 forwardDir = transform.forward;
        forwardDir.y = 0f;
        Gizmos.DrawLine(transform.position, transform.position + forwardDir * 3);
    }


    void Update()
    {
        Move();
    }
}

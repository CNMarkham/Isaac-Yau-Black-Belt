using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using Cinemachine;

public class PlayerMovement : MonoBehaviour
{
    public GameObject cam;
    private Vector3 prevCamPos;
    private Quaternion prevCamRot;
    public int speed = 10;
    public int speedBack = 5;
    [SerializeField]
    private float timeInJump = 0f;
    public int jumpCounter = 1;
    public bool isOnWall = false;
    public bool isOnGround = true;
    public bool rightCollision;
    public bool leftCollision;
    public bool wallJumping = false;

    private float yRotation = 0f;

    public Rigidbody rb;
    public float mouseSensitivity = 100f;
    public Transform playerBody; // Assign your Player capsule/object here
    public Cameraupanddown camY;
    public CinemachineBrain camBrain;
    public CinemachineFreeLook freeCam;
    

    // Start is called before the first frame update
    void Start()
    {
        rb = gameObject.GetComponent<Rigidbody>();
    }

    // Update is called once per framew
    void Update()
    {
        //transform.Rotate(0, Mathf.MoveTowards(transform.rotation.y, cam.transform.rotation.y*-1, 1),0);

        if (wallJumping)
        {
            timeInJump += Time.deltaTime;
            if (timeInJump > 1f)
            {
                wallJumping = false;    
                timeInJump = 0f;
            }
            return;
        }

        Vector3 direction = transform.forward;
        Vector3 directionRight = transform.right;
        

        if (isOnGround)
        {
            rb.velocity = new Vector3(0, rb.velocity.y, 0);
            if (Input.GetKey("w"))
            {
                Vector3 move = direction * speed;
                rb.velocity = new Vector3(move.x, rb.velocity.y, move.z);
            }
            if (Input.GetKey("s"))
            {
                Vector3 move = direction * -speedBack; // Negative forward goes backward
                rb.velocity = new Vector3(move.x, rb.velocity.y, move.z);
            }
            if (Input.GetKey("d"))
            {
                Vector3 move = directionRight * speed; // Use directionRight for both X and Z
                rb.velocity = new Vector3(move.x, rb.velocity.y, move.z);
            }
            if (Input.GetKey("a"))
            {
                Vector3 move = directionRight * -speed; // Negative right goes left
                rb.velocity = new Vector3(move.x, rb.velocity.y, move.z);
            }
            if (Input.GetKeyDown("q"))
            {
                
            }
        }
        if (Input.GetKeyDown("space")&& (jumpCounter >= 1))
        {
            if (isOnWall)
            {
                if (Input.GetKey("a"))
                {
                    rb.AddForce(Vector3.up * speed, ForceMode.Impulse);
                    Debug.Log("R WJ");
                    Vector3 move = (directionRight + direction) * speed; // Negative right goes left
                    rb.velocity = new Vector3(move.x, rb.velocity.y, move.z);
                    StartCoroutine(DelayedAction());
                    wallJumping = true;
                }
                if (Input.GetKey("d"))
                {
                    rb.AddForce(Vector3.up * speed, ForceMode.Impulse);
                    Debug.Log("L WJ");
                    Vector3 move = (-directionRight + direction) * speed; // Use directionRight for both X and Z
                    rb.velocity = new Vector3(move.x, rb.velocity.y, move.z);
                    //rb.velocity = new Vector3(move.x, rb.velocity.y, Mathf.Abs(move.z) * transform.forward.z);
                    StartCoroutine(DelayedAction());
                    wallJumping = true;
                }
            }
            else if (isOnGround)
            {
                Debug.Log("jump");
                //transform.Translate(Vector3.up * speed * Time.deltaTime);
                rb.AddForce(Vector3.up * speed, ForceMode.Impulse);
                rb.velocity += new Vector3(0,1,0);
                StartCoroutine(DelayedAction());
            }

        }


        // pre-cinemachine
        // Get how much the mouse moved this frame, multiplied by sensitivity
        if (Input.GetMouseButtonDown(1))
        {
            camY.enabled = false;
            freeCam.ForceCameraPosition(camY.transform.position, camY.transform.rotation);
            camBrain.enabled = true;            
            prevCamPos = cam.transform.localPosition;
            prevCamRot = cam.transform.localRotation;
        }
        else if (Input.GetMouseButtonUp(1))
        {

            camBrain.enabled = false;
            camY.enabled = true;
            cam.transform.localPosition = prevCamPos;
            cam.transform.localRotation = prevCamRot;
        }
        else
        {

            float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;

            yRotation += mouseX;

            // Get how much the mouse moved this frame, multiplied by sensitivity

            // 2. Look LEFT and RIGHT (Rotates the entire player body on the Y axis)
            gameObject.transform.localRotation = Quaternion.Euler(0f, yRotation, 0f);
        }
        
        
    }
    IEnumerator DelayedAction()
    {
        // 1. Code BEFORE the delay
        jumpCounter -= 1;
        isOnGround = false;

        // 2. The Delay (pauses here for 2 seconds without freezing the game)
        yield return new WaitForSeconds(2f);

        // 3. Code AFTER the delay
        jumpCounter += 1;
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Floor"))
        {
            isOnGround = true;
        }
    }
    private void OnCollisionStay(Collision collision)
    {

        if (collision.gameObject.CompareTag("Wall") )
        {
            isOnWall = true;
        }
    }
    private void OnCollisionExit(Collision collision)
    {

        if (collision.gameObject.CompareTag("Wall"))
        {
            isOnWall = false;
        }
    }
}

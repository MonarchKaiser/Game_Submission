using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.Collections.Generic;
using TMPro;

public class playerinput : MonoBehaviour
{

    public TMP_Text countText;
    public TMP_Text wintext;

    private float speed = 10.0f;
    private Rigidbody rb;

    private int count;

    private float movementX;
    private float movementY;

    private void Start()
    {
        count = 0;
        SetCountText();
        rb = GetComponent<Rigidbody>();
        wintext.gameObject.SetActive(false);
        
    }

    void OnMove(InputValue movementValue) { 
    
        Vector2 movementVector = movementValue.Get<Vector2>();
        movementX = movementVector.x;
        movementY = movementVector.y;
    }

    void FixedUpdate() {

        Vector3 movement = new Vector3(movementX, 0.0f, movementY);
        rb.AddForce(movement * speed);
    
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Point")) 
        {
            other.gameObject.SetActive(false);

            count++;
            SetCountText() ;
        }
    }

    void SetCountText() 
    {
        countText.text = "Points: " + count.ToString() ;

        if (count >= 10) { 
        wintext.gameObject.SetActive(true);
         wintext.text = "You Win with " + count.ToString() + " Points";
        }

    }
}


using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Rotate_Point : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
   
    // Update is called once per frame
    void Update()
    {
        transform.Rotate(new Vector3(15, 30, 35) * Time.deltaTime);
    }
}

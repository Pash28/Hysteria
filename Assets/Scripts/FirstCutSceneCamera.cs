using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.ProBuilder;

public class FirstCutSceneCamera : MonoBehaviour
{
    private float cameramovespeed = 200f;
    public Transform playerbody;
    float xrotation = 0f;
    float yrotation = 0f;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X") * cameramovespeed * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * cameramovespeed * Time.deltaTime;
        xrotation -= mouseY;
        xrotation = Mathf.Clamp(xrotation, -90f, 45f);
        transform.localRotation = Quaternion.Euler(xrotation, 0f, 0f);
        yrotation += mouseX;
        yrotation = Mathf.Clamp(yrotation, -90f, 90f);
        playerbody.localRotation = Quaternion.Euler(0f , yrotation, 0f);
        


    }
}

using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class GroundChecker : MonoBehaviour
{
    public bool isGround;

    public void OnTriggerEnter(Collider other)
    {
        isGround = true;
    }
    public void OnTriggerExit(Collider other)
    {
        isGround = false;
    }
}
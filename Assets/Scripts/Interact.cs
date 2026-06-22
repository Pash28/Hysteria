using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Interact : MonoBehaviour
{    
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
            if (Physics.Raycast(ray, out hit, 3f))
            {
                IUse useable = hit.collider.GetComponent<IUse>();
                if (useable != null)
                {
                    useable.Use();
                }
            }
        }
    }
}

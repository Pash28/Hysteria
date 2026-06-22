using UnityEngine;

[RequireComponent(typeof(Collider))]
public class MouseHoverOutlineDistance_DEBUG : MonoBehaviour
{
    public float maxDistance = 3f;

    private Outline outline;

    void Awake()
    {
        outline = GetComponent<Outline>();
        outline.enabled = false;

        
    }

    void OnMouseOver()
    {
        

        if (Camera.main == null)
        {
            
            return;
        }

        float dist = Vector3.Distance(
            Camera.main.transform.position,
            transform.position
        );

        

        outline.enabled = dist <= maxDistance;
    }

    void OnMouseExit()
    {
        
        outline.enabled = false;
    }

    void OnDisable()
    {
        
        outline.enabled = false;
    }
}

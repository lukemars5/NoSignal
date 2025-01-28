using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerRaycast : MonoBehaviour
{
    public GameObject openText;
    public GameObject closeText;
    public float interactionDistance;
    public LayerMask layers;

    void Update()
    {
        RaycastHit hit;
        if (Physics.Raycast(transform.position, transform.forward, out hit, interactionDistance, layers))
        {
            if (hit.collider.gameObject.GetComponent<Door>())
            {
                openText.SetActive(true);
                if (Input.GetKeyDown(KeyCode.E))
                {
                    hit.collider.gameObject.GetComponent<Door>().openClose();
                }
            }
            else
            {
                openText.SetActive(false);
            }
        }
        else
        {
            openText.SetActive(false);
        }
    }
}

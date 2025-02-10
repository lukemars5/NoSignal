using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class GeneralInteractable : MonoBehaviour
{
    public bool toggle;
    public GameObject item;

    public void interact()
    {
        toggle = !toggle;
        if(toggle == false)
        {
            item.SetActive(true);
        }
        if (toggle == true)
        {
            item.SetActive(false);
        }
    }
}

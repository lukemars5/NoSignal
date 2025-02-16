using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class GeneralInteractable : MonoBehaviour
{
    public bool interactedWith;
    public GameObject item;
    public Player player;

    public void interact()
    {
        interactedWith = !interactedWith;
        if(interactedWith == false)
        {
            item.SetActive(true);
            player.canMove = false;
        }
        if (interactedWith == true)
        {
            item.SetActive(false);
            player.canMove = true;
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Door : MonoBehaviour
{
    //public float interactionDistance;
    //public GameObject intText;
    //public string doorOpenAnimation;
    //public string doorCloseAnimation;
    //
    //void Update()
    //{
    //    Ray ray = new Ray(transform.position, transform.forward);
    //    RaycastHit hit;
    //
    //    if(Physics.Raycast(ray, out hit, interactionDistance))
    //    {
    //        if(hit.collider.gameObject.tag == "Door")
    //        {
    //            GameObject doorBase = hit.collider.transform.root.gameObject;
    //            Animator doorAnimator = doorBase.GetComponent<Animator>();
    //            intText.SetActive(true);
    //            if(Input.GetKeyDown(KeyCode.E))
    //            {
    //                if(doorAnimator.GetCurrentAnimatorStateInfo(0).IsName(doorOpenAnimation))
    //                {
    //                    //doorAnimator.ResetTrigger("open");
    //                    doorAnimator.SetTrigger("Close");
    //                }
    //                if (doorAnimator.GetCurrentAnimatorStateInfo(0).IsName(doorCloseAnimation))
    //                {
    //                    //doorAnimator.ResetTrigger("close");
    //                    doorAnimator.SetTrigger("Open");
    //                }
    //            }
    //        }
    //    }
    //    else
    //    {
    //        intText.SetActive(false);
    //    }
    //}

  bool toggle;
  public Animator animator;
 
  public void openClose()
  {
      toggle = !toggle;
      if(toggle == false)
      {
          animator.ResetTrigger("Open");
          animator.SetTrigger("Close");
      }
      if (toggle == true)
      {
            animator.ResetTrigger("Close");
            animator.SetTrigger("Open");
      }
  }
}

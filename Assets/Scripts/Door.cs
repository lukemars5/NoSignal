using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Door : MonoBehaviour
{   
  public bool toggle;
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

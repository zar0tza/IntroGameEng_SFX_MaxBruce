using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RedButtonSFX : MonoBehaviour
{
   public AudioSource audio;

   private void OnTriggerEnter(Collider other)
   {
       if (other.CompareTag("Player"))
          audio.Pause();
         
   }
   private void OnTriggerExit(Collider other)
   {
       if (other.CompareTag("Player"))
          audio.Play();
   }
}

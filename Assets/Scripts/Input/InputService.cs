using UnityEngine;

namespace ShootEmUp
{
   public class InputService : MonoBehaviour
   {
       public bool OnShoot()
       {
           return Input.GetKeyDown(KeyCode.Space);
       }

       public float GetHorizontalAxis()
       {
           return Input.GetAxisRaw("Horizontal");
       }
   }
}
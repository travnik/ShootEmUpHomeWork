using UnityEngine;

namespace ShootEmUp
{
   public class InputService : MonoBehaviour, IInputService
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
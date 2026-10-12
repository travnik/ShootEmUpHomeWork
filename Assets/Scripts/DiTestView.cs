using ShootEmUp;
using UnityEngine;
using Zenject;

public class DiTestView : MonoBehaviour
{
    [Inject]
    public void Construct(
        IBulletSystem bulletSystem,
        IInputService inputService
    )
    {
        Debug.Log("DiTestView construct");
        //_bulletSystem = bulletSystem;
        //_inputService = inputService;
    }
    
}

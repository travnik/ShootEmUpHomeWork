using ShootEmUp;
using UnityEngine;
using Zenject;

namespace ShootEmUp
{
    public class ProjectInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            var inputService = GameObject.FindAnyObjectByType<InputService>();
            Container.Bind<IInputService>().FromInstance(inputService).AsSingle();

            var levelBounds = GameObject.FindAnyObjectByType<LevelBounds>();
            Container.Bind<LevelBounds>().FromInstance(levelBounds).AsSingle();

            var bulletFactory = GameObject.FindAnyObjectByType<BulletFactory>();
            Container.Bind<BulletFactory>().FromInstance(bulletFactory).AsSingle();

            //Container.Bind<LevelBounds>().FromComponentInHierarchy().AsSingle();
            //Container.Bind<BulletFactory>().FromComponentInHierarchy().AsSingle();

            //Container.Bind<Character>().FromComponentInHierarchy().AsSingle();
            //Container.Bind<PlayerAttack>().FromComponentInHierarchy().AsSingle();
            Container.Bind<IBulletSystem>().To<BulletSystem>().AsSingle();
        }
    }
}
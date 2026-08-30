using UnityEngine;
using Zenject;

namespace HippoLib.CommandPattern
{
    public class CommandPatternInstaller : MonoInstaller
    {
        [Header("Configuration")]
        public LevelConfig levelConfig;

        public override void InstallBindings()
        {
            BindConfiguration();
            BindCore();
            BindControllers();
            BindViews();
        }

        private void BindConfiguration()
        {
            Container.Bind<LevelConfig>().FromInstance(levelConfig).AsSingle();
        }

        private void BindCore()
        {
            Container.Bind<CommandInvoker>().FromComponentInHierarchy().AsSingle();
        }

        private void BindControllers()
        {
            Container.Bind<LevelController>().FromComponentInHierarchy().AsSingle();
            Container.Bind<InputHandler>().FromComponentInHierarchy().AsSingle();
        }

        private void BindViews()
        {
            Container.Bind<GameView>().FromComponentInHierarchy().AsSingle();
            Container.Bind<HistoryView>().FromComponentInHierarchy().AsSingle();
        }
    }
}

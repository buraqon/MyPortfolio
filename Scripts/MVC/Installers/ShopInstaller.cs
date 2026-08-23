using UnityEngine;
using Zenject;

namespace HippoLib.MVC
{
    public class ShopInstaller : MonoInstaller
    {
        [Header("Configuration")] public ShopConfig Config;

        public override void InstallBindings()
        {
            BindConfiguration();
            BindModel();
            BindController();
            BindViews();
        }

        private void BindConfiguration()
        {
            Container.Bind<ShopConfig>().FromInstance(Config).AsSingle();
        }

        private void BindModel()
        {
            Container.Bind<ShopModel>().FromMethod(CreateShopModel).AsSingle();
        }

        private ShopModel CreateShopModel(InjectContext context)
        {
            var config = context.Container.Resolve<ShopConfig>();
            var model = new ShopModel(config.StartingGold, config.MinimumPriceRatio);

            if (config.Items != null)
            {
                foreach (var itemData in config.Items)
                {
                    if (itemData != null)
                    {
                        model.AddItem(new Item(itemData));
                    }
                }
            }

            return model;
        }

        private void BindController()
        {
            Container.Bind<ShopController>().FromComponentInHierarchy().AsSingle();
        }

        // Not used currently except CustomerView & HaggleMinigameView
        private void BindViews()
        {
            Container.Bind<ShopView>().FromComponentInHierarchy().AsSingle();
            Container.Bind<CustomerView>().FromComponentInHierarchy().AsSingle();
            Container.Bind<CustomerWorldView>().FromComponentInHierarchy().AsSingle();
            Container.Bind<ResponseButtonsView>().FromComponentInHierarchy().AsSingle();
            Container.Bind<DailyProfitView>().FromComponentInHierarchy().AsSingle();
            Container.Bind<StockWarningView>().FromComponentInHierarchy().AsSingle();
            Container.Bind<HaggleMinigameView>().FromComponentInHierarchy().AsSingle();
        }
    }
}
using UnityEngine;
using VContainer;
using VContainer.Unity;

public class TitleLifeTimeScope : LifetimeScope
{
    [SerializeField] private StartMenuView _startMenuView;
    [SerializeField] private MenuView _menuView;

    protected override void Configure(IContainerBuilder builder)
    {
        //エントリー
        builder.RegisterEntryPoint<TitleManager>();

        //Model
        builder.Register<StartMenuModel>(Lifetime.Singleton);
        builder.Register<MenuModel>(Lifetime.Singleton);

        //View
        builder.RegisterComponent(_startMenuView);
        builder.RegisterComponent(_menuView);

        //Presenter
        builder.Register<StartMenuPresenter>(Lifetime.Singleton)
            .WithParameter(_startMenuView);
        builder.Register<MenuPresenter>(Lifetime.Singleton)
            .WithParameter(_menuView);
    }
}

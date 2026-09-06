using UnityEngine;
using UnityEngine.InputSystem;
using VContainer;
using VContainer.Unity;

public class ResultLifeTimeScope : LifetimeScope
{
    [SerializeField] private ResultView _resultView;

    protected override void Configure(IContainerBuilder builder)
    {
        //エントリー
        builder.RegisterEntryPoint<ResultPresenter>();

        //Model
        builder.Register<ResultModel>(Lifetime.Singleton);

        //View
        builder.RegisterComponent(_resultView);
    }
}

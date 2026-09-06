using UniRx;
using UnityEngine;
using UnityEngine.InputSystem;

public interface ITitleInput
{
    public IReadOnlyReactiveProperty<Vector2> Input { get; }

    public IReadOnlyReactiveProperty<bool> Select { get; }

    public void Initialize();

    public void RemoveInputActionEvent();
}

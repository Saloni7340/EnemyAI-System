using UnityEngine;

namespace SpaceAttack{
public interface IState
{
    void Tick();
    void OnEnter();
    void OnExit();
    Color GizmoColor();
}
}

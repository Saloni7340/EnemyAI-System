using System;
using TMPro;
using UnityEngine;
namespace SpaceAttack{
public class Cover_State : IState
{
    private EnemyReferences enemyReferences;
    private StateMachine stateMachine;

    public Cover_State(EnemyReferences enemyReferences)
        {
            this.enemyReferences = enemyReferences;

            stateMachine = new StateMachine();

            var enemyShoot = new Shoot_State(enemyReferences);
            var enemyDelay = new Delay_State(1f);
            var enemyReload = new Reload_State(enemyReferences);

            At(enemyShoot, enemyReload, () => enemyReferences.shooter.ShouldReload());
            At(enemyReload, enemyDelay, () => !enemyReferences.shooter.ShouldReload());
            At(enemyDelay, enemyShoot, () => enemyDelay.IsDone());

            stateMachine.SetState(enemyShoot);

            void At(IState from, IState to, Func<bool> condition) => stateMachine.AddTransition(from, to, condition);
            void Any(IState to, Func<bool> condition) => stateMachine.AddAnyTransition(to, condition);


        }
        
    public void OnEnter()
        {
            enemyReferences.animator.SetBool("Combat", true);
        }
    
    public void OnExit()
        {
            enemyReferences.animator.SetBool("Combat", false);
        }

    public void Tick()
        {
            stateMachine.Tick();
        }

    public Color GizmoColor()
        {
            return stateMachine.GetGizmoColor();
        }
}
}
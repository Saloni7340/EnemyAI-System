using System;
using Unity.VisualScripting;
using UnityEngine;
namespace SpaceAttack{
public class Smart_Enemy : MonoBehaviour
    {
        private EnemyReferences enemyReferences;
        private StateMachine stateMachine;

        void Start()
        {
            enemyReferences = GetComponent<EnemyReferences>();
            stateMachine = new StateMachine();

            CoverArea coverArea = FindAnyObjectByType<CoverArea>();
            var runToCover = new RunToCover_Enemy(enemyReferences, coverArea);
            var delayAfterRun = new Delay_State(0.2f);
            var cover = new Cover_State(enemyReferences);

            At(runToCover, delayAfterRun, () => runToCover.HasArrivedAtDestinatin());
            At(delayAfterRun, cover, () => delayAfterRun.IsDone());

            stateMachine.SetState(runToCover);

            void At(IState from, IState to, Func<bool> condition) => stateMachine.AddTransition(from, to, condition);
            void Any(IState to, Func<bool> condition) => stateMachine.AddAnyTransition(to, condition);
        }

        void Update()
        {
            stateMachine.Tick();
        }

        private void OnDrawGizmos()
        {
            if(stateMachine != null)
            {
                Gizmos.color = stateMachine.CurrentState.GizmoColor();
                Gizmos.DrawSphere(transform.position + Vector3.up * 3, 0.4f);
            }
        }
    }
}

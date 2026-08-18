using UnityEngine;
namespace SpaceAttack{
public class RunToCover_Enemy : IState
{
    private EnemyReferences enemyReferences;
    private CoverArea coverArea;

    public RunToCover_Enemy(EnemyReferences enemyReferences, CoverArea coverArea)
        {
            this.enemyReferences = enemyReferences;
            this.coverArea = coverArea;
        }
        
    public void OnEnter()
        {
            Cover nextCover = this.coverArea.GetRandomCover(enemyReferences.transform.position);
            enemyReferences.navMeshAgent.SetDestination(nextCover.transform.position);
        }
    
    public void OnExit()
        {
            enemyReferences.animator.SetFloat("Speed", 0f);
        }

    public void Tick()
        {
            enemyReferences.animator.SetFloat("Speed", enemyReferences.navMeshAgent.desiredVelocity.sqrMagnitude);
        }

    public Color GizmoColor()
        {
            return Color.black;
        }

    public bool HasArrivedAtDestinatin()
        {
            return enemyReferences.navMeshAgent.remainingDistance < 0.1f;
        }
}
}

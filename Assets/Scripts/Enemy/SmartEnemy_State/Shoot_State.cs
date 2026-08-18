using UnityEngine;
namespace SpaceAttack{
public class Shoot_State : IState
{
    private EnemyReferences enemyReferences;
    private Transform target;

    public Shoot_State(EnemyReferences enemyReferences)
        {
            this.enemyReferences = enemyReferences;
        }

    public void OnEnter()
        {
            Debug.Log("Start Shooting");
            target = GameObject.FindWithTag("Player").transform;
        }

    public void OnExit()
        {
            Debug.Log("Stop Shooting");
            enemyReferences.animator.SetBool("Shooting", false);
            target = null;
        }

    public void Tick()
        {
            if(target != null)
            {
                Vector3 lookPosition = target.position - enemyReferences.transform.position;
                lookPosition.y = 0;
                Quaternion rotation = Quaternion.LookRotation(lookPosition);
                enemyReferences.transform.rotation = Quaternion.Slerp(enemyReferences.transform.rotation, rotation, 0.2f);

            }
            enemyReferences.animator.SetBool("Shooting", true);
        }

    public Color GizmoColor()
        {
            return Color.yellow;
        }
}
}
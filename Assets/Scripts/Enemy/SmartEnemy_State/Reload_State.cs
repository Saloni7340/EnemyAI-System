using UnityEngine;
namespace SpaceAttack{
public class Reload_State : IState
{
    private EnemyReferences enemyReferences;

    public Reload_State(EnemyReferences enemyReferences)
        {
            this.enemyReferences = enemyReferences;
        }

    public void OnEnter()
        {
            Debug.Log("Start Reload");
            enemyReferences.animator.SetFloat("Cover", 1);
            enemyReferences.animator.SetTrigger("Reload");
        }

    public void OnExit()
        {
            Debug.Log("Stop Reload");
            enemyReferences.animator.SetFloat("Cover", 0);
        }

    public void Tick()
        {
        }

    public Color GizmoColor()
        {
            return Color.green;
        }
}
}
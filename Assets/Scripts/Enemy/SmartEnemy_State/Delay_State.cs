using UnityEngine;
namespace SpaceAttack{
public class Delay_State : IState
{
    private float waitForSeconds;
    private float deadline;

    public Delay_State(float waitForSeconds)
        {
            this.waitForSeconds = waitForSeconds;
        }
        
    public void OnEnter()
        {
            deadline = Time.time + waitForSeconds;
        }
    
    public void OnExit()
        {
            Debug.Log("Enemy Delay");
        }

    public void Tick()
        {
        }

    public Color GizmoColor()
        {
            return Color.white;
        }
    
    public bool IsDone()
        {
            return Time.time >= deadline;
        }
}
}
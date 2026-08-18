using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.AI;
using Unity.VisualScripting;

namespace SpaceAttack
{
    [DisallowMultipleComponent]
    public class EnemyReferences : MonoBehaviour
    {

        [HideInInspector] public NavMeshAgent navMeshAgent;
        [HideInInspector] public Animator animator;

        [HideInInspector] public Enemy_Shooter shooter;

        [Header("Stats")]
        public float pathUpdateDelay = 0.2f;

        private void Awake()
        {
            navMeshAgent = GetComponent<NavMeshAgent>();
            animator = GetComponent<Animator>();
            shooter = GetComponent<Enemy_Shooter>();
        }
    }
}
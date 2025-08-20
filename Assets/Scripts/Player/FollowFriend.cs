using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace Buddyco
{
    public class FollowFriend : MonoBehaviour
    {
        public Transform player;  // 플레이어 오브젝트
        public float followDistance = 1f;  // 플레이어와 AI 간의 최소 거리
        public float moveSpeed = 3f;  // AI의 이동 속도
        public float maxDistance = 12f; // 플레이어와의 최대 거리

        private NavMeshAgent agent;  // NavMeshAgent 컴포넌트
        private Animator animator;   // Animator 컴포넌트

        void Start()
        {
            // NavMeshAgent와 Animator 컴포넌트를 가져옵니다.
            agent = GetComponent<NavMeshAgent>();
            animator = GetComponentInChildren<Animator>();

            // NavMeshAgent의 속도 설정
            agent.speed = moveSpeed;
        }

        void Update()
        {
            // 플레이어와 AI의 거리 계산
            float distance = Vector3.Distance(transform.position, player.position);

            // 플레이어와 AI의 거리가 followDistance보다 멀면 이동
            if (distance > maxDistance)
            {
                Vector3 directionBehindPlayer = player.position - player.forward * followDistance;

                if (NavMesh.SamplePosition(directionBehindPlayer, out NavMeshHit hit, 2f, NavMesh.AllAreas))
                {
                    agent.Warp(hit.position);
                }
                else
                {
                    transform.position = directionBehindPlayer;
                }
            }

            // 이동
            if (distance > followDistance && agent.isOnNavMesh)
            {
                agent.SetDestination(player.position);
                animator.SetBool("Move", true);
                animator.ResetTrigger("Idle");
            }
            else if (agent.isOnNavMesh)
            {
                agent.SetDestination(transform.position);
                animator.SetBool("Move", false);
                animator.SetTrigger("Idle");
            }
        }
    }
}
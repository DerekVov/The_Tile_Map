using System.Collections.Generic;
using System.Linq;
using Unity.U2D.Physics;
using UnityEngine;


public class EnemyMovement : MonoBehaviour
{
    public Transform DetectionPoint;
    public LayerMask PlayerLayerMask;
    private EnemyState currentState;
    public Animator Animator;
    private Transform playerTransform;
    public Rigidbody2D Rigidbody2D;
    
    public void Update()
    {
        CheckForPlayer();
        //look for player
        HandleCurrentState();
    }

    private void HandleCurrentState()
    {
        if (currentState == EnemyState.Chasing)
        {
            Chase();
        }
        else if(currentState == EnemyState.Attacking)
        {
            StopMoving();
        }
    }

    private void StopMoving()
    {
        Rigidbody2D.linearVelocity = Vector2.zero;
    }

    private void Chase()
    {
        FacePlayer();
        MoveTowardTarget(playerTransform);
    }
    
    private void MoveTowardTarget(Transform target)
    {
        Vector2 direction = (playerTransform.position - transform.position).normalized;
        Rigidbody2D.linearVelocity = direction * GameParameters.EnemyMoveSpeed;
    }

    private void FacePlayer()
    {
        bool isPlayerToTheRight = playerTransform.position.x > transform.position.x;
        bool isFacingLeft = false;
        if (transform.localScale.x == -1)
        {
            isFacingLeft = true;
        }

        if (isPlayerToTheRight && isFacingLeft)
        {
            Flip();
        }
        else if (!isPlayerToTheRight && !isFacingLeft)
        {
            Flip();
        }
    }

    private void Flip()
    {
        Vector3 scale = transform.localScale;
        scale.x = scale.x * -1;
        transform.localScale = scale;
    }

    private void CheckForPlayer()
    {
        // look for player
        List<Collider2D> hits = Physics2D.OverlapCircleAll(DetectionPoint.position, GameParameters.EnemyDetectRange, PlayerLayerMask).ToList();

        if (hits.Count == 0)
        {
            //do nothing
            ChangeState(EnemyState.Idle);
            return;
        }
        playerTransform = hits[0].transform;
        float distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);

        bool isInAttackRange = false;
        if (distanceToPlayer <= GameParameters.EnemyAttackRange)
        {
            isInAttackRange = true;
        }

        bool isAttackCooldownReady = true;
       
        if (isInAttackRange && isAttackCooldownReady)
        {
            ChangeState(EnemyState.Attacking);
            
        }
        else if (!isInAttackRange)
        {
            ChangeState(EnemyState.Chasing);
        }

    }

    private void ChangeState(EnemyState state)
    {
        ExitCurrentAnimationState();
        currentState = state;
        StartNewAnimation();
    }

    private void ExitCurrentAnimationState()
    {
        SetAnimationState(false);
    }

    private void StartNewAnimation()
    {
        SetAnimationState(true);
    }

    private void SetAnimationState(bool isOn)
    {
        if (currentState == EnemyState.Idle)
        {
            Animator.SetBool(GameParameters.EnemyAnimationIdle, isOn);
        }
        if (currentState == EnemyState.Chasing)
        {
            Animator.SetBool(GameParameters.EnemyAnimationChasing, isOn);
        }
        if (currentState == EnemyState.Attacking)
        {
            Animator.SetBool(GameParameters.EnemyAnimationAttackingString, isOn);
        }
    }
}

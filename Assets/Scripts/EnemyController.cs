using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;


public class EnemyController : MonoBehaviour {


    [SerializeField] private Transform[] patrolPointTransformArray;
    [SerializeField] private float jumpHeight;
    [SerializeField] private float jumpDuration;


    private NavMeshAgent agent;
    private int currentIndex = 0;
    private float changePatrolPointDistance = 0.1f;


    private void Awake() {
        agent = GetComponent<NavMeshAgent>();
        agent.SetDestination(patrolPointTransformArray[currentIndex].position);
        agent.autoTraverseOffMeshLink = false;
    }

    private void Update() {
        // Click to Move
        //if (Mouse.current.leftButton.wasPressedThisFrame) {
        //    Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
        //    if (Physics.Raycast(ray, out RaycastHit hit)) {
        //        agent.SetDestination(hit.point);
        //    }
        //}

        // Patrol Route
        if (Vector3.Distance(transform.position, patrolPointTransformArray[currentIndex].position) < changePatrolPointDistance) {
            // Set to zero if at last index OR increment
            currentIndex = (currentIndex == patrolPointTransformArray.Length - 1) ? 0 : currentIndex + 1;
            agent.SetDestination(patrolPointTransformArray[currentIndex].position);
        }

        if (agent.isOnOffMeshLink) {
            OffMeshLinkData offMeshLinkData = agent.currentOffMeshLinkData;
            StartCoroutine(ParabolicJump(offMeshLinkData.startPos, offMeshLinkData.endPos, jumpHeight, jumpDuration));
            agent.CompleteOffMeshLink();
        }
    }

    private IEnumerator ParabolicJump(Vector3 startPosition, Vector3 endPosition, float jumpHeight, float jumpDuration) {
        float normalizedTime = 0f;
        while (normalizedTime < 1f) {
            normalizedTime += Time.deltaTime / jumpDuration;

            float height = 4f * jumpHeight * normalizedTime * (1f - normalizedTime);
            Vector3 positionLerp = Vector3.Lerp(startPosition, endPosition, normalizedTime);
            transform.position = new(positionLerp.x, positionLerp.y + height, positionLerp.z);

            yield return null;
        }
    }


}
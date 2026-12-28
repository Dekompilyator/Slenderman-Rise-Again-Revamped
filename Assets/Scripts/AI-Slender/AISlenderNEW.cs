
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

[RequireComponent(typeof(NavMeshAgent))]
public class AISlenderNEW : MonoBehaviour
{
    public enum AIState
    {
        Idle,
        Roaming,
        Stalking
    }

    [Header("Core References")]
    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private Transform player;
    [SerializeField] private Transform playerCameraHolder;
    [SerializeField] private Camera playerCamera;
    [SerializeField] private LayerMask obstacleMask;

    [Header("Sanity")]
    [SerializeField] private float maxSanity = 100f;
    [SerializeField] private float sanityDrainRate = 15f;

    [Header("Vision Lock Effect")]
    [SerializeField] private float bodyPullStrength = 3f;
    [SerializeField] private float bodySnapStrength = 8f;

    [Header("Roaming Settings")]
    [SerializeField] private float roamSpeed = 2f;
    [SerializeField] private Transform[] waypoints;
    [SerializeField] private float timeBeforeStalking = 45f;
    [SerializeField] private float roamDetectionRadius = 15f;

    [Header("Stalking Settings")]
    [SerializeField] private float stalkSpeed = 6f;
    [SerializeField] private float stalkDistance = 8f;
    [SerializeField] private float maxSightDistance = 40f;
    [SerializeField] private float maxDistanceBeforeTeleport = 25f;
    [SerializeField] private float teleportDistanceBehindPlayer = 10f;
    [SerializeField] private float teleportCooldown = 5f;
    [SerializeField] private float audioFarAwayDistance = 15f;

    [Header("Performance")]
    [SerializeField] private float destinationUpdateInterval = 0.25f;
    [SerializeField] private float destinationUpdateThreshold = 1f;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip seeSlenderNearby;
    [SerializeField] private AudioClip seeSlenderFar;

    [Header("Screen Effect")]
    [SerializeField] private Image screenEffect;

    [Header("Debug")]
    [SerializeField] private bool debugEnabled;

    // State
    private AIState currentState;

    // Runtime values
    private float currentSanity;
    private float roamTimer;
    private float teleportTimer;
    private float destinationTimer;

    private float distanceToPlayerSqr;

    private bool hasBeenSeen;
    private bool playedAudio;
    private bool checkedDistance;
    private bool farAway;
    private bool snappedPlayer;
    private bool extendedSightRange;

    private Vector3 lastDestination;
    private bool hasDestination;

    private float MaxEffectiveSightDistance =>
        maxSightDistance * (extendedSightRange ? 2f : 1f);

    private void Awake()
    {
        currentSanity = maxSanity;
    }

    private void Start()
    {

        ChangeState(AIState.Roaming);
    }

    private void Update()
    {
        if (currentState == AIState.Idle)
            return;

        distanceToPlayerSqr = (transform.position - player.position).sqrMagnitude;

        switch (currentState)
        {
            case AIState.Roaming:
                HandleRoaming();
                break;

            case AIState.Stalking:
                HandleStalking();
                break;
        }
    }

    // --------------------------------------------------
    // STATE MANAGEMENT
    // --------------------------------------------------

    private void ChangeState(AIState newState)
    {
        if (currentState == newState)
            return;

        currentState = newState;

        Log($"State changed to: {newState}");

        switch (currentState)
        {
            case AIState.Idle:
                agent.isStopped = true;
                break;

            case AIState.Roaming:
                agent.isStopped = false;
                agent.speed = roamSpeed;

                roamTimer = timeBeforeStalking;

                hasBeenSeen = false;
                playedAudio = false;
                checkedDistance = false;
                snappedPlayer = false;
                extendedSightRange = false;

                InvalidateDestination();
                break;

            case AIState.Stalking:
                agent.isStopped = false;
                agent.speed = stalkSpeed;

                teleportTimer = 0f;

                InvalidateDestination();
                break;
        }
    }

    // --------------------------------------------------
    // ROAMING
    // --------------------------------------------------

    private void HandleRoaming()
    {
        roamTimer -= Time.deltaTime;

        // Detect player or start stalking after timeout.
        if (roamTimer <= 0f || CanDetectPlayer() || IsPlayerLookingAtMe())
        {
            ChangeState(AIState.Stalking);
            return;
        }

        UpdateAgentDestination(player.position);
    }

    private bool CanDetectPlayer()
    {
        float detectionRadiusSqr = roamDetectionRadius * roamDetectionRadius;

        if (distanceToPlayerSqr > detectionRadiusSqr)
            return false;

        Vector3 direction = player.position - transform.position;

        float distance = direction.magnitude;

        if (distance <= 0.001f)
            return true;

        direction /= distance;

        bool blocked = Physics.Raycast(transform.position, direction, distance, obstacleMask, QueryTriggerInteraction.Ignore);

        if (blocked)
            return false;

        Log("Player detected during roaming.");

        return true;
    }

    // --------------------------------------------------
    // STALKING
    // --------------------------------------------------

    private void HandleStalking()
    {
        bool isBeingWatched = IsPlayerLookingAtMe();

        if (isBeingWatched)
        {
            HandleBeingWatched();
            return;
        }

        HandleNotBeingWatched();
    }

    private void HandleBeingWatched()
    {
        agent.isStopped = true;

        StareAtPlayer();

        hasBeenSeen = true;

        if (!checkedDistance)
        {
            farAway = distanceToPlayerSqr >=
                      audioFarAwayDistance * audioFarAwayDistance;

            checkedDistance = true;
        }

        ForcePlayerLookAt();

        float distanceMultiplier =
            distanceToPlayerSqr < 225f ? 2f : 1f;

        currentSanity -=
            sanityDrainRate * distanceMultiplier * Time.deltaTime;

        currentSanity = Mathf.Max(0f, currentSanity);

        if (!playedAudio)
        {
            PlayAudio();
            playedAudio = true;
        }

        if (currentSanity <= 0f)
        {
            TriggerJumpscare("You lost your sanity!");
        }
    }

    private void HandleNotBeingWatched()
    {
        // If Slender was already seen, disappear immediately
        // when the player looks away.
        if (hasBeenSeen)
        {
            VanishIntoTheWoods();
            return;
        }

        // Recover sanity while Slender is not being watched.
        if (currentSanity < maxSanity)
        {
            currentSanity = Mathf.MoveTowards(currentSanity, maxSanity, sanityDrainRate * 0.5f * Time.deltaTime);
        }

        teleportTimer -= Time.deltaTime;

        // Teleport if Slender gets too far away.
        if (teleportTimer <= 0f &&
            distanceToPlayerSqr >
            maxDistanceBeforeTeleport * maxDistanceBeforeTeleport)
        {
            TeleportBehindPlayer();
            teleportTimer = teleportCooldown;
            return;
        }

        float stalkDistanceSqr = stalkDistance * stalkDistance;

        if (distanceToPlayerSqr > stalkDistanceSqr)
        {
            agent.isStopped = false;
            UpdateAgentDestination(player.position);
        }
        else
        {
            agent.isStopped = true;
            StareAtPlayer();
        }
    }

    // --------------------------------------------------
    // PLAYER VISION
    // --------------------------------------------------

    private bool IsPlayerLookingAtMe()
    {
        Vector3 cameraPosition = playerCamera.transform.position;

        Vector3 direction = transform.position - cameraPosition;

        float distanceSqr = direction.sqrMagnitude;

        if (distanceSqr > MaxEffectiveSightDistance * MaxEffectiveSightDistance)
        {
            return false;
        }

        float distance = Mathf.Sqrt(distanceSqr);

        if (distance <= 0.001f)
            return true;

        direction /= distance;

        float dot = Vector3.Dot(playerCamera.transform.forward, direction);

        // Approximately a 65-degree vision cone.
        if (dot <= 0.55f)
            return false;

        bool blocked = Physics.Raycast(cameraPosition, direction, distance, obstacleMask, QueryTriggerInteraction.Ignore);

        if (blocked)
            return false;

        Log("Player is looking at Slender.");

        return true;
    }

    private void ForcePlayerLookAt()
    {
        Vector3 direction = transform.position - player.position;
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f)
            return;

        Quaternion targetRotation = Quaternion.LookRotation(direction);

        if (!snappedPlayer)
        {
            player.rotation = Quaternion.RotateTowards(
                player.rotation,
                targetRotation,
                bodySnapStrength * Time.deltaTime
            );

            if (Quaternion.Angle(player.rotation, targetRotation) < 2f)
            {
                snappedPlayer = true;
                extendedSightRange = true;
            }
        }
        else
        {
            player.rotation = Quaternion.Slerp(player.rotation, targetRotation, bodyPullStrength * Time.deltaTime);
        }
    }

    // --------------------------------------------------
    // NAVMESH MOVEMENT
    // --------------------------------------------------

    private void UpdateAgentDestination(Vector3 destination)
    {
        if (!agent.isOnNavMesh || agent.isStopped)
            return;

        destinationTimer -= Time.deltaTime;

        if (destinationTimer > 0f && hasDestination)
        {
            float changeSqr = (destination - lastDestination).sqrMagnitude;

            if (changeSqr < destinationUpdateThreshold * destinationUpdateThreshold)
            {
                return;
            }
        }

        destinationTimer = destinationUpdateInterval;

        if (agent.SetDestination(destination))
        {
            lastDestination = destination;
            hasDestination = true;
        }
    }

    private void InvalidateDestination()
    {
        hasDestination = false;
        destinationTimer = 0f;
    }

    // --------------------------------------------------
    // TELEPORTATION
    // --------------------------------------------------

    private void TeleportBehindPlayer()
    {
        Vector3 targetPosition = player.position - player.forward * teleportDistanceBehindPlayer;

        if (!TryWarpToPosition(targetPosition))
        {
            Log("Teleport failed: No NavMesh position found.");
            return;
        }

        StareAtPlayer();

        InvalidateDestination();

        Log("Teleported behind player.");
    }

    private void VanishIntoTheWoods()
    {
        if (waypoints == null || waypoints.Length == 0)
        {
            Log("Cannot vanish: No waypoints assigned.");
            return;
        }

        int waypointIndex = Random.Range(0, waypoints.Length);

        Transform waypoint = waypoints[waypointIndex];

        if (!TryWarpToPosition(waypoint.position))
        {
            Log("Cannot vanish: Waypoint is not near a NavMesh.");
            return;
        }

        // Reset encounter effects.
        playedAudio = false;
        checkedDistance = false;
        snappedPlayer = false;
        extendedSightRange = false;

        ChangeState(AIState.Roaming);

        Log($"Vanished to waypoint {waypointIndex}.");
    }

    private bool TryWarpToPosition(Vector3 targetPosition)
    {
        if (!agent.isOnNavMesh)
            return false;

        if (!NavMesh.SamplePosition(
            targetPosition,
            out NavMeshHit hit,
            5f,
            NavMesh.AllAreas))
        {
            return false;
        }

        agent.isStopped = true;

        bool success = agent.Warp(hit.position);

        if (success)
        {
            InvalidateDestination();
            agent.isStopped = false;
        }

        return success;
    }

    // --------------------------------------------------
    // ROTATION
    // --------------------------------------------------

    private void StareAtPlayer()
    {
        Vector3 direction = player.position - transform.position; direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f)
            return;

        transform.rotation = Quaternion.LookRotation(direction);
    }

    // --------------------------------------------------
    // AUDIO
    // --------------------------------------------------

    private void PlayAudio()
    {
        AudioClip clip = farAway ? seeSlenderFar : seeSlenderNearby;

        audioSource.PlayOneShot(clip);
    }

    // --------------------------------------------------
    // GAME OVER
    // --------------------------------------------------

    private void TriggerJumpscare(string deathReason)
    {
        ChangeState(AIState.Idle);

        Log($"GAME OVER: {deathReason}");
    }

    // --------------------------------------------------
    // VALIDATION & DEBUG
    // --------------------------------------------------

    private void Log(string message)
    {
        if (debugEnabled)
        {
            Debug.Log($"[Slender AI] {message}", this);
        }
    }
}

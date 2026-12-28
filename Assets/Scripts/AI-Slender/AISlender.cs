using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

// Slender starts game from random point defined as "waypoints". Slender starts moving towards player with defined speed variable.
// If player see him moving from the fog, he starts attacking, if Slender is nearby player in his "Roaming" mode, and player doesn`t notices him, Slender 
// teleports behind player and starts stalking him.
// If Slender is searching player long enough ("timeBeforeStalking" float defines it), Slender force pushed behind player and starts stalking him.
// Slender wanishes into waypoints after looking away from him.

[RequireComponent(typeof(NavMeshAgent))]
public class AISlender : MonoBehaviour
{
    public enum AIState { Idle, Roaming, Stalking }

    [Header("Core References")]
    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private Transform player;
    [SerializeField] private Transform playerCameraHolder;
    [SerializeField] private Camera playerCamera;
    [SerializeField] private GameObject playerCameraObject;
    [SerializeField] private LayerMask obstacleMask;

    [Header("Sanity & Attack")]
    [SerializeField] private float maxSanity = 100f;
    [SerializeField] private float sanityDrainRate = 15f;
    [SerializeField] private float catchDistance = 2f;

    [Header("Vision Lock Effect")]
    [SerializeField] private float bodyPullStrength = 3f;
    [SerializeField] private float bodySnapStrength = 8f;

    [Header("Roaming Settings")]
    [SerializeField] private float roamSpeed = 2f;
    [SerializeField] private Transform[] waypoints;
    [SerializeField] private float timeBeforeStalking = 45f;
    [SerializeField] private float roamDetectionRadius = 15f;

    [Header("Stalking & Teleport Settings")]
    [SerializeField] private float stalkSpeed = 6f;
    [SerializeField] private float stalkDistance = 8f;
    [SerializeField] private float maxSightDistance = 40f;
    [SerializeField] private float maxDistanceBeforeTeleport = 25f;
    [SerializeField] private float teleportDistanceBehindPlayer = 10f;
    [SerializeField] private float teleportCooldown = 5f;
    [SerializeField] private float audioFarAwayDistance = 15f;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip seeSlenderNearby, seeSlenderFar;

    [Header("Screen Effect")]
    [SerializeField] private Image screenEffect;

    [Header("Debug")]
    [SerializeField] bool _debugEnabled = false;

    // Values
    private AIState _currentState;
    private float _roamTimer;
    private float _teleportTimer;
    private float _currentSanity;
    private float distToPlayer;
    private float _BeforeChange_maxSightDistance;
    private bool _hasBeenSeen;
    private bool _playedAudio;
    private bool _checkedIfFar;
    public bool _farAway;
    private bool _snappedPlayer;
    private int randomIndex;



    private void Start()
    {
        _currentSanity = maxSanity;
        _BeforeChange_maxSightDistance = maxSightDistance;
        ChangeState(AIState.Roaming);

        // Teleport Slender to random point in the map
        //int randomStartPoint = Random.Range(0, waypoints.Length);
        //this.transform.position = waypoints[randomStartPoint].transform.position;
    }

    private void Update()
    {
        switch (_currentState)
        {
            case AIState.Roaming:
                HandleRoaming();
                break;
            case AIState.Stalking:
                HandleStalking();
                break;
        }
    }

    private void ChangeState(AIState newState)
    {
        _currentState = newState;

        switch (_currentState)
        {
            case AIState.Idle:
                agent.isStopped = true;
                break;

            case AIState.Roaming:
                agent.isStopped = false;
                agent.speed = roamSpeed;
                _roamTimer = timeBeforeStalking;
                _hasBeenSeen = false;
                //PickRandomWaypoint();
                break;

            case AIState.Stalking:
                agent.speed = stalkSpeed;
                _teleportTimer = 0f;
                break;
        }
    }


    private void HandleRoaming()
    {
        //CheckIfFarAway();
        _roamTimer -= Time.deltaTime;

        if (_roamTimer <= 0f || CanDetectPlayer() || IsPlayerLookingAtMe())
        {
            ChangeState(AIState.Stalking);
            return;
        }

        // Far Away bool Logic
        distToPlayer = Vector3.Distance(transform.position, player.position);

        //
        if (!agent.pathPending)
        {
            agent.SetDestination(player.transform.position);
            //Debug.Log("Slender Roam: Following Player");
        }
        //PickRandomWaypoint();
    }

    private void HandleStalking()
    {
        distToPlayer = Vector3.Distance(transform.position, player.position);

        bool isBeingWatched = IsPlayerLookingAtMe();

        //Debug.Log("Stalking");


        if (isBeingWatched)
        {
            Debug.Log("Slender Actions: Staring at player");

            agent.isStopped = true;
            StareAtPlayer();
            _hasBeenSeen = true;

            if (!_checkedIfFar)
            {
                CheckIfFarAway();
                _checkedIfFar = true;
            }

            // Smoothly pull the player's body and camera
            ForcePlayerLookAt();

            float distanceMultiplier = (distToPlayer < 15f) ? 2f : 1f;
            _currentSanity -= (sanityDrainRate * distanceMultiplier) * Time.deltaTime;

            // Play audio
            if (!_playedAudio)
            {
                PlayAudio();
                _playedAudio = true;
            }

            if (_currentSanity <= 0)
            {
                TriggerJumpscare("You lost your sanity!");
            }
        }
        else
        {
            if (_hasBeenSeen)
            {
                VanishIntoTheWoods();
                return;
            }

            if (_currentSanity < maxSanity)
            {
                _currentSanity += (sanityDrainRate * 0.5f) * Time.deltaTime;
            }

            _teleportTimer -= Time.deltaTime;
            if (_teleportTimer <= 0f && distToPlayer > maxDistanceBeforeTeleport)
            {
                TeleportBehindPlayer();
                _teleportTimer = teleportCooldown;
            }
            else
            {
                if (distToPlayer > stalkDistance)
                {
                    agent.isStopped = false;
                    agent.SetDestination(player.position);
                }
                else
                {
                    agent.isStopped = true;
                    StareAtPlayer();
                }
            }
        }
    }

    /// <summary>
    /// Smoothly forces the player's body to turn toward Slenderman, 
    /// and tilts the camera up to look at his face.
    /// </summary>
    private void ForcePlayerLookAt()
    {
        Vector3 playerBodyTarget = transform.position - player.position;
        playerBodyTarget.y = 0;

        Quaternion targetBodyRotation = Quaternion.LookRotation(playerBodyTarget);

        if (!_snappedPlayer)
        {
            // Fast initial turn
            player.rotation = Quaternion.RotateTowards(player.rotation, targetBodyRotation, bodySnapStrength * Time.deltaTime);

            //if (playerCameraObject.transform.eulerAngles.x >= 17f)
            //{
            //    playerCameraHolder.localRotation = Quaternion.Euler(-10f, 0f, 0f);
//
 //               Debug.Log("Player camera is looking down");
 //           }

            // When we're almost facing Slender, switch to smooth follow
            if (Quaternion.Angle(player.rotation, targetBodyRotation) < 2f)
            {
                _snappedPlayer = true;



                // Here we change max sight distance to prevent slender despawning when we walk back and looking at him
                maxSightDistance = maxSightDistance * 2;
            }
        }
        else
        {
            // Smooth follow
            player.rotation = Quaternion.Slerp(player.rotation, targetBodyRotation, Time.deltaTime * bodyPullStrength);

        }
    }

    private void VanishIntoTheWoods()
    {
        Debug.Log("Player camera reset");
        //playerCameraHolder.localRotation = Quaternion.Euler(0f, 0f, 0f);

        _playedAudio = false;
        _checkedIfFar = false;
        //_farAway = false;
        _snappedPlayer = false;
        maxSightDistance = _BeforeChange_maxSightDistance;

        randomIndex = Random.Range(0, waypoints.Length);
        agent.Warp(waypoints[randomIndex].position);
        ChangeState(AIState.Roaming);
        Debug.Log("Slender Actions: Wanished to: " + randomIndex);
    }

    private void TriggerJumpscare(string deathReason)
    {
        ChangeState(AIState.Idle);
        Debug.LogWarning("GAME OVER: " + deathReason);
    }

    private bool CanDetectPlayer()
    {
        distToPlayer = Vector3.Distance(transform.position, player.position);

        if (distToPlayer <= roamDetectionRadius)
        {
            Debug.Log("Slender Move: Detected player in roaming radius");
            Vector3 dirToPlayer = (player.position - transform.position).normalized;
            if (!Physics.Raycast(transform.position, dirToPlayer, distToPlayer, obstacleMask))
            {
                return true;
            }
        }
        return false;
    }

    private void TeleportBehindPlayer()
    {
        Debug.Log("Slender Move: Teleported behind the player");
        Vector3 pointBehindPlayer = player.position - (player.forward * teleportDistanceBehindPlayer);

        if (NavMesh.SamplePosition(pointBehindPlayer, out NavMeshHit hit, 5f, NavMesh.AllAreas))
        {
            agent.Warp(hit.position);
            StareAtPlayer();
        }
    }

    private bool IsPlayerLookingAtMe()
    {
        float distanceToPlayer = Vector3.Distance(transform.position, playerCamera.transform.position);
        if (distanceToPlayer > maxSightDistance) return false;

        Vector3 dirToSlender = (transform.position - playerCamera.transform.position).normalized;
        float dotProduct = Vector3.Dot(playerCamera.transform.forward, dirToSlender);

        if (dotProduct > 0.5f)
        {
            if (Physics.Raycast(playerCamera.transform.position, dirToSlender, out RaycastHit hit, distanceToPlayer, obstacleMask))
            {
                return false;
            }
            Debug.Log("Slender Actions: Player is looking at me");
            //Debug.Log
            return true;
        }
        return false;
    }

    // private void PickRandomWaypoint()
    // {
    //     //* Dekomp 17.12.26: This code is obsolete, Slender should always SetDestination to player pos, this function is soon will be moved out, but for now
    //     //* it just sits here

    //     // if (waypoints.Length == 0) return;
    //     // randomIndex = Random.Range(0, waypoints.Length);
    //     // agent.SetDestination(waypoints[randomIndex].position);
    // 	// Debug.Log("generated waypoint :" + randomIndex);
    // }

    private void StareAtPlayer()
    {
        Vector3 direction = (player.position - transform.position).normalized;
        direction.y = 0;
        if (direction != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(direction);
        }
    }

    private void CheckIfFarAway()
    {
        Debug.Log("Slender: Checking if Far Away");
        _farAway = distToPlayer >= audioFarAwayDistance;
    }

    private void PlayAudio()
    {
        if (_farAway)
        {
            Debug.Log("Slender Audio: Player Far");
            audioSource.PlayOneShot(seeSlenderFar);
        }
        else
        {
            Debug.Log("Slender Audio: Player Near");
            audioSource.PlayOneShot(seeSlenderNearby);
        }
    }
}
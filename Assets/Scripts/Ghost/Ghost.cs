using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ghost : MonoBehaviour
{
    [SerializeField] private Animator ghostAnimator;
    [SerializeField] private float moveSpeed;
    [Range(.01f, 0.5f)]
    [SerializeField] private float distanceWaypointCheck;

    [SerializeField] private int damageAmount;

    private Vector2 currentWaypoint;
    private int currentWaypointIndex;

    [SerializeField] private Vector2 moveDirection;
    private int lastWaypointIndex;
    [SerializeField] private WaypointEvent waypointEvent;
    [SerializeField] private GhostEvent ghostEvent;
    [SerializeField] private GameState gameplayState;

    [SerializeField] private int deathCoins;
    [SerializeField] private intEvent rewardEvent;

    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private float flashTime;
    [SerializeField] private int feedbackFlashCount;
    [SerializeField] private Color feedbackColor;
    private Color orginalColor;
    private Coroutine feedbackFlash;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        SetWaypoint();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (collision.TryGetComponent<IDamageable>(out IDamageable damageable))
            {
                damageable.TakeDamage(damageAmount);
                DestroySelf();
            }
        }
    }

    private void HandleMovement()
    {
        if (Vector2.Distance(transform.position, currentWaypoint) < distanceWaypointCheck)
        {
            SetWaypoint();
        }
        else
        {
            moveDirection = (currentWaypoint - (Vector2)transform.position).normalized;

            transform.position = Vector2.MoveTowards(transform.position,currentWaypoint,moveSpeed * Time.deltaTime);
        }
    }

    private void SetWaypoint()
    {
        currentWaypoint = waypointEvent.GetWaypoint(currentWaypointIndex);

        // Vector zero is the *null* return so reset or count up
        if (currentWaypoint != Vector2.zero)
        {
            lastWaypointIndex = currentWaypointIndex;
            currentWaypointIndex++;
        }
        else
        {
            // Reached the end of the path so maybe kill ghost or disable
            currentWaypointIndex = 0;
        }
    }

    private void HandleAnimation()
    {
        if (ghostAnimator != null)
        {
            ghostAnimator.SetFloat("x", moveDirection.x);
            ghostAnimator.SetFloat("y", moveDirection.y);
        }
    }

    public void SetIndex(int newIndex)
    {
        currentWaypointIndex = newIndex;
    }

    public void DestroySelf()
    {
        Destroy(gameObject);
    }

    public void Reward()
    {
        rewardEvent.RaiseEvent(deathCoins);
    }

    public void Rebirth(Ghost ghost)
    {
        Ghost newGhost = Instantiate(ghost,transform.position,Quaternion.identity);
        newGhost.SetIndex(lastWaypointIndex);
        newGhost.transform.position = transform.position;
        DestroySelf();
    }

    public void HitFeedback()
    {

    }
    /*
    private IEnumerator SpriteFeedback()
    {
        //yield return new WaitForSeconds(waveInterval);

    }
    */

    private void OnEnable()
    {
        gameplayState.onUpdateState += HandleMovement;
        gameplayState.onUpdateState += HandleAnimation;
        ghostEvent.RegisterGhost(this);
    }

    private void OnDisable()
    {
        gameplayState.onUpdateState -= HandleMovement;
        gameplayState.onUpdateState -= HandleAnimation;
        ghostEvent.UnregisterGhost(this);
    }

}

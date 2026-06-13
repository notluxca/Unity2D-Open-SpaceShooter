using System;
using UnityEngine;

public class PlayerController : Damageable
{
    [SerializeField] private float velocity = 5f;
    [SerializeField] private float swipeSensitivity = 1.0f;

    private Vector2 screenBounds;
    private float dirX;
    private float playerHalfWidth;
    private ShootController shootController;
    private bool isSwiping; 

    public static Action PlayerDied;

    protected override void Awake()
    {
        base.Awake();
        playerHalfWidth = GetComponent<SpriteRenderer>().bounds.extents.x;
        shootController = GetComponent<ShootController>();
    }

    private void Start()
    {
        Vector3 screenTopRight = Camera.main.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, 0));
        screenBounds = new Vector2(screenTopRight.x, screenTopRight.y);
    }

    void Update()
    {
        HandleInput();
    }

    private void FixedUpdate()
    {
        HandleMovement();
    }

    private void HandleMovement()
    {
        Vector3 nextPos = transform.position + new Vector3(dirX * velocity * Time.fixedDeltaTime, 0, 0);

        if (nextPos.x - playerHalfWidth < -screenBounds.x || nextPos.x + playerHalfWidth > screenBounds.x) return;

        transform.position = nextPos;
    }

    private void HandleInput()
    {
        dirX = Input.acceleration.x;

        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Began)
            {
                isSwiping = false; 
            }
            else if (touch.phase == TouchPhase.Moved && Mathf.Abs(touch.deltaPosition.x) > swipeSensitivity)
            {
                isSwiping = true; 
                dirX = Mathf.Sign(touch.deltaPosition.x);
            }
            else if (touch.phase == TouchPhase.Ended)
            {
                if (!isSwiping)
                {
                    Shoot();
                }
            }
        }
    }

    private void Shoot()
    {
        shootController.Shoot();
    }

    protected override void Die()
    {
        Debug.Log("Player Died");
        PlayerDied?.Invoke();
        base.Die();
    }
}
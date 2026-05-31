using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Tilemaps;

//porque vez mi codigo capo?

public class LupinMainScript : MonoBehaviour
{

    //-------------------------------------------------Variables and parameters--------------------------------------------------//

    //Main Player Components values
    [Header("Referencees")]
    [Space(5)]
    [SerializeField] private Rigidbody2D LupinBody;
    [SerializeField] private Animator LupinAnimator;
    [SerializeField] private SpriteRenderer LupinSprite;
    [SerializeField] private BoxCollider2D PlayerMainHitbox;

    [Space(4)]
    [SerializeField] private GameObject LupinRope;
    [SerializeField] private Animator LupinRopeAnim;
    [SerializeField] private BoxCollider2D LupinRopeCollider;

    [Header("Editable Parameters")]
    [Space(5)]
    [SerializeField] public float PlayerDefaultGravity = 4f;
    [SerializeField] public float PlayerSpeed = 5f;
    [SerializeField] public float PlayerJumpForce = 500f;
    [SerializeField] public float PlayerAttackCooldown;



    [Header("Collision Setting")]
    [Space(5)]
    private Vector2 GroundCheckColliderSize = new Vector2(0.38f, 0.05f);
    private float EdgeRayLength = 0.1f; //These rays check if the player is on a ledge

    //------Collision parameters------

    //Player Main Hitbox
    private Vector2 OriginalBoxSize = new Vector2(0.4f, 0.8f);
    private Vector2 OriginalBoxOffset = new Vector2(0.05f, 0.4f);
    private Vector2 CrouchBoxSize = new Vector2(0.4f, 0.4f);
    private Vector2 CrouchBoxOffset = new Vector2(0.05f, 0.2f);

    //-----Ground Box collider--------
    [SerializeField] private LayerMask LayerToCheck;
    [SerializeField] private GameObject GroundBoxPosition;

    //Edges Rays 
    private GameObject CenterRay; 
    private GameObject leftEdge;
    private GameObject rightEdge;
    private GameObject grabRay;

    //------Private variables-------
    [Header("Checks - Main")]
    [Space(5)]
    //Private Checks
    [SerializeField] private bool InputsEnable = true;
    [Space(5)]
    [SerializeField] private bool CanChangeLookDirection = true;
    [SerializeField] private bool IsLoockingRightSide = true;
    [SerializeField] private bool IsLoockingUp = true;
    [SerializeField] public bool OnExitDoor = false;
    [SerializeField] private float HorizontalInputAxis = 0f;

    [Header("Checks - Action/Attack")]
    //Action
    [SerializeField] private bool CanAttack = true;
    [SerializeField] private bool IsAttacking = false;
    [SerializeField] private string AttackAnimationTrigger = "Attack";
    [Space(5)]
    [SerializeField] private bool AttackBuffered = false;
    [SerializeField] private float AttackTimer = 0;
    [SerializeField] private float ActionCooldown = 0.5f;

    [Header("Checks - Player Values/Inputs")]
    //Jump
    [SerializeField] private float Jumps = 0;
    [SerializeField] private bool CanJump;
    [Space(5)]
    //Run
    [SerializeField] private bool IsRunning;
    [SerializeField] private bool CanRun;
    [Space(5)]
    //Crouch
    [SerializeField] private bool CanCrouch;
    [SerializeField] private bool Crouching;
    [SerializeField] private bool IsHanging = false;
    [SerializeField] private float HangCooldown = 0;
    [SerializeField] private Vector2 LastHangedTilePosition;
    [Space(5)]
    //Colliders
    [SerializeField] private bool isGrounded;
    [SerializeField] private bool CenterRayBool;
    [SerializeField] private bool isLeftOnGround;
    [SerializeField] private bool isRightOnGround;
    [SerializeField] private bool isTouchingTile;
    
    [Space(5)]
    //Public Checks
    [SerializeField] public bool UsingObject = false;
    [SerializeField] private float MaxJumps = 0;

    [Header("Checks - Extras")]
    [Space(5)]
    //Time
    [SerializeField] private float WinkTime;
    [SerializeField] private float WinkMaxTime = 10f;
    [SerializeField] private float hangCooldownMaxTime = 0.3f;


    //-------------------------------------------------Unity--------------------------------------------------//
    void Start()
    {
        InitializeConponents();
    }

    void Update()
    {
        if (InputsEnable)
        {
            PlayerDetections();
            PlayerInputActions();
            AnimatorAndTimeValues();
        }
    }
    void FixedUpdate()
    {
        LupinBody.linearVelocity = new Vector2(HorizontalInputAxis * PlayerSpeed, LupinBody.linearVelocity.y);
    }


    //----------------------------------------------------Funtions----------------------------------------------------//
    private void InitializeConponents()
    {
        LupinSprite = GetComponent<SpriteRenderer>();
        LupinBody = GetComponent<Rigidbody2D>();
        LupinAnimator = GetComponent<Animator>();
        LupinAnimator.updateMode = AnimatorUpdateMode.Fixed;
        PlayerMainHitbox = GetComponent<BoxCollider2D>();

        LupinRope = transform.Find("LupinRope").gameObject;
        LupinRope.SetActive(false);
        LupinRopeAnim = LupinRope.GetComponent<Animator>();
        LupinRopeCollider = LupinRope.GetComponent<BoxCollider2D>();

        LayerToCheck = LayerMask.GetMask("Floor");
        GroundBoxPosition = transform.Find("GroundBox").gameObject;
        leftEdge = transform.Find("LeftFoot").gameObject;
        rightEdge = transform.Find("RightFoot").gameObject;
        grabRay = transform.Find("GrabPoint").gameObject;
        CenterRay = GroundBoxPosition;

        LupinBody.gravityScale = PlayerDefaultGravity;
        Jumps = MaxJumps;
    }
    void PlayerDetections()
    {
        isLeftOnGround = false;
        isRightOnGround = false;
        pd_CheckIfIsHanging();
        if (!IsHanging)
        {
            pd_CheckIfIsOnGround();
            pd_CheckIfisCrouching();
            pd_CheckIfIsRunning();
            pd_CheckIfIsAttacking();  
        }
        pd_GetPlayerLookDirection();
    }
    void PlayerInputActions()
    {
        HorizontalInputAxis = 0f;

        if (!IsHanging)
        {
            pia_MovementInputs();
            pia_CrouchInputs();
            pia_ActionInput();
            pia_ExtraInputs();
        }
        
        pia_JumpInput();
    }
    void AnimatorAndTimeValues()
    {
        //Update Animator Values
        SetAnimatorMovementValues();

        //Update wink Timer
        UpdateWinkTimer();

        //Update HangTime
        UpdateHangCooldown();
    }
    void ViolentAction()
    {
        CanAttack = false;
        IsAttacking = true;
        AttackBuffered = false;
        AttackTimer = 0;

        LupinRope.SetActive(true);
        LupinRopeAnim.SetTrigger("Attack");
        LupinAnimator.SetTrigger(AttackAnimationTrigger);

        Invoke(nameof(ActivateRopeCollision), 0.25f);
        Invoke(nameof(EndAttack), ActionCooldown);
    }
    void EndAttack()
    {
        IsAttacking = false;
        CanChangeLookDirection = true;

        if (AttackBuffered)
        {
            AttackBuffered = false;
            ViolentAction();
            return;
        }

        CanAttack = true;
        LupinRope.SetActive(false);
        UnableRopeCollision();
    }
    void ActivateRopeCollision()
    {
        LupinRopeCollider.offset = new Vector2(1f, 0.45f);
        LupinRopeCollider.size = new Vector2(1.2f, 0.4f);
        LupinRopeCollider.enabled = true;
    }
    void UnableRopeCollision()
    {
        LupinRopeCollider.enabled = false;
    }
  
    //Player check statesus fuctions -------------------------------
    void pd_CheckIfIsAttacking()
    {
        //-----------Check if the player is atacking------------
        if (IsAttacking == true)
        {
            CanChangeLookDirection = false;
            AttackTimer += Time.deltaTime;
        }
    }  
    void pd_GetPlayerLookDirection()
    {
        //-----------Check where the player is looking----------
        if (!IsLoockingRightSide)
        {
            LupinSprite.flipX = true;
            LupinRope.transform.localScale = new Vector3(-1f, 1f, 1f);
        }
        else
        {
            LupinSprite.flipX = false;
            LupinRope.transform.localScale = new Vector3(1f, 1f, 1f);
        }
    }
    void pd_CheckIfIsRunning()
    {
        //-----------Checks if the player is running-----------
        if (HorizontalInputAxis < -1 || HorizontalInputAxis > 1)
        {
            IsRunning = true;
            if (!IsAttacking) LupinAnimator.speed = 2f;
            else { LupinAnimator.speed = 1f; }
        }
        else
        {
            IsRunning = false;
            LupinAnimator.speed = 1f;
        }
    }
    void pd_CheckIfisCrouching()
    {
        //---------Checks if the player is crouching-----------
        if (IsHanging) return;

        if (Crouching)
        {
            CanRun = false;
            CanJump = false;
            CanAttack = false;
            if (!CenterRayBool)
            {
                pd_CheckIfItCanHang();
            }
        }
    }
    void pd_CheckIfIsOnGround()
    {
        //---------Checks if the player is on the ground-----------
        isGrounded = Physics2D.OverlapBox(GroundBoxPosition.transform.position, GroundCheckColliderSize, 0f, LayerToCheck);

        if (isGrounded)
        {
            // REFACTOR: centralizamos raycasts de bordes
            isLeftOnGround  = CastGroundEdge(leftEdge.transform.position);
            isRightOnGround = CastGroundEdge(rightEdge.transform.position);
            CenterRayBool   = CastDown(CenterRay.transform.position, EdgeRayLength);

            CanRun = true;
            CanCrouch = true;
            CanJump = true;
            Jumps = MaxJumps;
        }

        if (!isGrounded)
        {
            if (Jumps <= 0) CanJump = false;
            CanCrouch = false;

            if (!IsHanging && HangCooldown <= 0) pd_CheckIfItCanHang();
        }
    }
    void pd_CheckIfItCanHang()
    {
        // REFACTOR: obtenemos params de ray según estado actual
        var prms = GetGrabRayParams(IsLoockingRightSide, isGrounded, grabRay.transform.position, CenterRay.transform.position);

        // choque primario al frente (o hacia abajo si está en suelo mirando borde)
        RaycastHit2D hit = Physics2D.Raycast(prms.primaryOrigin, prms.primaryDir, prms.primaryDist, LayerToCheck);
        isTouchingTile = hit.collider != null;

        if (isTouchingTile)
        {
            // segundo rayito un poco más arriba/adelante para comprobar espacio libre
            bool canHang = !Physics2D.Raycast(prms.clearCheckOrigin, prms.clearCheckDir, prms.clearCheckDist, LayerToCheck);
            int mode = prms.mode; // 0 = aire, 1 = desde suelo
            if ((mode == 0 && canHang) || (mode == 1))
            {
                JustHang(prms.faceDir, hit, mode);
            }
        }

        // --------- helpers locales (se mantienen nombres lógicos del flujo) ----------
        Vector3? GetTileWorldPosition(RaycastHit2D hitInfo)
        {
            if (hitInfo.collider == null) return null;

            Tilemap tilemap = hitInfo.collider.GetComponent<Tilemap>();
            if (tilemap == null) return null;

            Vector3 puntoDentro = hitInfo.point - (Vector2)hitInfo.normal * 0.01f;
            Vector3Int celda = tilemap.WorldToCell(puntoDentro);
            Vector3 centro = tilemap.GetCellCenterWorld(celda);
            return centro;
        }

        void JustHang(Vector2 Direction, RaycastHit2D hitInfo, int mode)
        {
            Vector3? tilePos = GetTileWorldPosition(hitInfo);
            bool AirHang = mode == 0 ? true : false;

            if (tilePos.HasValue)
            {
                LastHangedTilePosition = new Vector2(tilePos.Value.x, tilePos.Value.y - 0.5f);
                pd_HangOnEdge(AirHang, Direction);
            }
        }
    }
    void pd_CheckIfIsHanging()
    {
        if (IsHanging)
        {
            CanJump = true;
            Jumps = MaxJumps;
        }
    }
    void pd_HangOnEdge(bool fromAir, Vector2 dir)
    {
        SetHangedValues(true);
        IsHanging = true;

        if (fromAir)
        {
            LupinBody.position = LastHangedTilePosition - dir;
            Jumps = MaxJumps;
            Debug.Log("Enganche tipo 1");
        }
        else
        {
            LupinBody.position = LastHangedTilePosition + dir;
            if (IsLoockingRightSide)
            {
                IsLoockingRightSide = false;
            }
            else if (!IsLoockingRightSide)
            {
                IsLoockingRightSide = true;
            }
            LupinAnimator.SetTrigger("SpecialHang");
            Jumps = MaxJumps;
            Debug.Log("Enganche tipo 2");
        }
    }

    //Player Inputs fuctions
    private void pia_ActionInput()
    {
        //---------------------Action----------------------
        if (Input.GetKeyDown(KeyCode.X))
        {
            if (CanAttack)
            {
                if (UsingObject)
                {

                }
                else
                {
                    ViolentAction(); //Lanzar ataque de cuerda
                }

            }
            else if (IsAttacking && AttackTimer > 0.4f && !UsingObject)
            {
                AttackBuffered = true; // guarda el botón para hacer otro golpe después
            }
            if (Crouching)
            {

            }
        }
    }
    private void pia_ExtraInputs()
    {
        //-----------------------Look Up----------------------------
        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            if (OnExitDoor) Debug.Log("You Won :D");

            if (isGrounded && LupinBody.linearVelocity.magnitude < 0.3)
            {
                IsLoockingUp = true;
            }
        }
        if (!Input.GetKey(KeyCode.UpArrow)) IsLoockingUp = false;
    }
    private void pia_JumpInput()
    {
        //-----------------------Jump-------------------------
        if (Input.GetKeyDown(KeyCode.Z) && CanJump)
        {
            LupinBody.linearVelocityY = 0f;
            LupinBody.AddForceY(PlayerJumpForce);

            if (!isGrounded && !IsHanging)
            {
                Jumps -= 1;
            }
            if (IsHanging)
            {
                IsHanging = false;
                SetHangedValues(false);
            }
        }
    }
    private void pia_CrouchInputs()
    {
        //-----------------------Crouch-----------------------------
        if (Input.GetKey(KeyCode.DownArrow) && CanCrouch)
        {
            PlayerMainHitbox.size = CrouchBoxSize;
            PlayerMainHitbox.offset = CrouchBoxOffset;
            Crouching = true;
        }
        if (Input.GetKeyUp(KeyCode.DownArrow) && Crouching)
        {
            PlayerMainHitbox.size = OriginalBoxSize;
            PlayerMainHitbox.offset = OriginalBoxOffset;
            Crouching = false;
            CanAttack = true;
        }
    }
    private void pia_MovementInputs()
    {
        //-------------------------Movement-------------------------//
        if (Input.GetKey(KeyCode.LeftArrow))
        {
            HorizontalInputAxis = -1f;
            if (Crouching) HorizontalInputAxis *= 0.5f;
            if (CanChangeLookDirection) IsLoockingRightSide = false;
        }
        if (Input.GetKey(KeyCode.RightArrow))
        {
            HorizontalInputAxis = 1f;
            if (Crouching) HorizontalInputAxis *= 0.5f;
            if (CanChangeLookDirection) IsLoockingRightSide = true;
        }
        //-----------------------Run----------------------
        if (Input.GetKey(KeyCode.LeftShift) && !Crouching && CanRun)
        {
            HorizontalInputAxis *= 2f;
        }
    }
    private void SetHangedValues(bool active)
    {
        if (active)
        {
            Crouching = false;
            PlayerMainHitbox.size = OriginalBoxSize;
            PlayerMainHitbox.offset = OriginalBoxOffset;
            CanJump = true;
            LupinBody.linearVelocityY = 0;
            LupinBody.gravityScale = 0;

            ToggleGroundHelpers(false);
        }
        else
        {
            LupinBody.gravityScale = PlayerDefaultGravity;
            ToggleGroundHelpers(true);
            HangCooldown = hangCooldownMaxTime;
        }
    }
   
    // ========================== REUSABLE HELPERS (nuevos, sin romper nombres existentes) ==========================

    // Animator + timers
    private void SetAnimatorMovementValues()
    {
        LupinAnimator.SetFloat("Movement", HorizontalInputAxis * PlayerSpeed);
        LupinAnimator.SetBool("IsGrounded", isGrounded);
        LupinAnimator.SetBool("Crouching", Crouching);
        LupinAnimator.SetBool("Running", IsRunning);
        LupinAnimator.SetBool("IsLookingRightSide", IsLoockingRightSide);
        LupinAnimator.SetBool("LeftEdge", !isLeftOnGround);
        LupinAnimator.SetBool("RightEdge", !isRightOnGround);
        LupinAnimator.SetBool("IsHanging", IsHanging);
        LupinAnimator.SetBool("IsLookingUp", IsLoockingUp);
    }
    private void UpdateWinkTimer()
    {
        WinkTime += Time.deltaTime;

        if (!isGrounded || LupinBody.linearVelocity.magnitude != 0 || IsAttacking)
        {
            WinkTime = 0;
        }

        if (WinkTime >= WinkMaxTime)
        {
            LupinAnimator.SetTrigger("Wink");
            WinkTime = 0;
        }
    }
    private void UpdateHangCooldown()
    {
        if (HangCooldown > 0)
        {
            HangCooldown -= Time.deltaTime;
        }
    }

    // Colliders/ground helpers toggle
    private void ToggleGroundHelpers(bool enable)
    {
        GroundBoxPosition.SetActive(enable);
        CenterRay.SetActive(enable);
        leftEdge.SetActive(enable);
        rightEdge.SetActive(enable);
    }

    // Raycasts utilitarios
    private bool CastDown(Vector3 origin, float distance)
        => Physics2D.Raycast(origin, Vector2.down, distance, LayerToCheck);
    private bool CastGroundEdge(Vector3 footOrigin)
        => Physics2D.Raycast(footOrigin, Vector2.down, EdgeRayLength, LayerToCheck);

    // Variables y parametros para el enganche
    private (
        Vector3 primaryOrigin,
        Vector2 primaryDir,
        float primaryDist,
        Vector3 clearCheckOrigin,
        Vector2 clearCheckDir,
        float clearCheckDist,
        int mode,
        Vector2 faceDir
    ) 
    GetGrabRayParams(bool lookRight, bool grounded, Vector3 grabPos, Vector3 centerPos)
    {
        // mode: 0 (aire) = ray lateral; 1 (desde suelo) = ray vertical para detectar borde
        const float sideLen = 0.2f;
        const float upBump = 0.2f;
        Vector3 xOffset = new Vector3(0.2f, 0f, 0f);

        if (!grounded)
        {
            if (lookRight)
            {
                // Primario: hacia derecha desde un poco adelatado
                var primaryOrigin = grabPos + xOffset;
                var primaryDir = Vector2.right;
                // Limpieza: un poco más arriba para comprobar que haya hueco
                var clearOrigin = grabPos + new Vector3(xOffset.x, upBump, 0f);
                return (primaryOrigin, primaryDir, sideLen, clearOrigin, Vector2.right, sideLen, 0, Vector2.right);
            }
            else
            {
                var primaryOrigin = grabPos - xOffset;
                var primaryDir = Vector2.left;
                var clearOrigin = grabPos + new Vector3(-xOffset.x, upBump, 0f);
                return (primaryOrigin, primaryDir, sideLen, clearOrigin, Vector2.left, sideLen, 0, Vector2.left);
            }
        }
        else
        {
            // Desde suelo: buscamos borde con rayo hacia abajo en el centro adelantado/atrasado
            if (lookRight)
            {
                var primaryOrigin = centerPos - xOffset;
                var primaryDir = Vector2.down;
                var clearOrigin = centerPos; // no se usa realmente para decidir en suelo
                return (primaryOrigin, primaryDir, sideLen, clearOrigin, Vector2.right, 0f, 1, Vector2.right);
            }
            else
            {
                var primaryOrigin = centerPos + xOffset;
                var primaryDir = Vector2.down;
                var clearOrigin = centerPos;
                return (primaryOrigin, primaryDir, sideLen, clearOrigin, Vector2.left, 0f, 1, Vector2.left);
            }
        }
    }
    
    //Debug Fuctions 00000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000
    void OnDrawGizmosSelected()
    {
        if (GroundBoxPosition != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(GroundBoxPosition.transform.position, GroundCheckColliderSize);
        }

        if (leftEdge != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(leftEdge.transform.position, leftEdge.transform.position + Vector3.down * EdgeRayLength);
        }

        if (rightEdge != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(rightEdge.transform.position, rightEdge.transform.position + Vector3.down * EdgeRayLength);
        }

        if (CenterRay != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(CenterRay.transform.position, CenterRay.transform.position + Vector3.down * EdgeRayLength);
        }
        
        if (grabRay != null)
        {
            Vector3 offsetpos = new Vector3 (0.2f, 0f, 0f);
            Gizmos.color = Color.yellow;
            if (IsLoockingRightSide)
            {
                Gizmos.DrawLine(grabRay.transform.position + offsetpos, grabRay.transform.position + offsetpos + Vector3.right * 0.25f);
            }
            else
            {
                Gizmos.DrawLine(grabRay.transform.position - offsetpos, grabRay.transform.position - offsetpos - Vector3.right * 0.25f);
            }
        }

    }

}
using UnityEngine;
using System.Collections;

public class InputManager : MonoBehaviour // input 시스템 관련 관리.
{
    public PlayerControls playerControls;
    PlayerLocomotion playerLocomotion;
    AnimatorManager animatorManager;

    public Vector2 movementInput;
    public Vector2 cameraInput;

    public float moveAmount;

    public float cameraInputX; //카메라 x축 입력
    public float cameraInputY; //카메라 y축 입력

    public float verticalInput;   //카메라 수직회전
    public float horizontalInput; //카메라 수평회전

    public bool b_Input;          //달리기 액션 맵 "B"
    public bool attackInput;

    public bool rollInput;  // 구르기 입력 여부
    private bool blockRollInput = false;
    private float blockTimer = 0f;
    private const float blockDuration = 0.25f;  // 0.25초 입력 무시

    public bool comboInput; // 우클릭 입력

    public bool attackAllowed = true;
    public bool comboAllowed = true;
    public bool isTitleActive = true; // 기본은 타이틀이 활성 상태라고 가정

    // 구르기 입력 차단 메서드 (외부 호출용)
    public void BlockRollInput()
    {
        rollInput = false;              // 즉시 false
        blockRollInput = true;
        blockTimer = blockDuration;
    }


    private PlayerStamina playerStamina;
    private PlayerDamaged playerDamaged;

    private void Awake()
    {

        animatorManager = GetComponent<AnimatorManager>(); //필수로 넣어야됨. 컴포넌트 가져오기
        playerLocomotion = GetComponent<PlayerLocomotion>();
        playerStamina = GetComponent<PlayerStamina>();
        playerDamaged = GetComponent<PlayerDamaged>();

}

    private void OnEnable()
    {
        if (playerControls == null)
        {
            playerControls = new PlayerControls();

            playerControls.PlayerMovement.Movement.performed += i => movementInput = i.ReadValue<Vector2>(); //컴포넌트 화면에 표시
            playerControls.PlayerMovement.Camera.performed += i => cameraInput = i.ReadValue<Vector2>();

            playerControls.PlayerActions.B.performed += i => b_Input = true;  //달리기 실행
            playerControls.PlayerActions.B.canceled += i => b_Input = false;  //달리기 정지

            // 좌클릭 입력 (마우스 좌클릭 또는 조작키 매핑)
            playerControls.PlayerActions.Attack.performed += i => attackInput = true;

            // 구르기 입력 (예: 스페이스바)
            playerControls.PlayerActions.Roll.performed += ctx => rollInput = true;

            // OnEnable() 안에 우클릭 입력 연결 추가
            playerControls.PlayerActions.Combo.performed += i => comboInput = true;

        }
        playerControls.Enable();
        
    }

    private void OnDisable()
    {
        playerControls.Disable();
    }

    public float GetHorizontalInput()
    {
        return horizontalInput;
    }

    public float GetVerticalInput()
    {
        return verticalInput;
    }

    public void HandleAllInputs()
    {
        // 카메라 입력은 항상 허용
        cameraInputY = cameraInput.y;
        cameraInputX = cameraInput.x;
        if (animatorManager.IsAttacking)
        {
            // 공격 중에는 이동, 공격만 차단
            return;
        }
        if (animatorManager.isComboing)
        {
            return;
        }

        HandleMovementInput();
        HandleSprintingInput();
        HandleAttackInput();
        HandleComboInput();
        HandleRollingInput();   // 구르기 입력 처리 추가
        if (blockRollInput)
        {
            blockTimer -= Time.deltaTime;
            if (blockTimer <= 0f)
            {
                blockRollInput = false;
            }
        }

        

     

    }

    private void HandleMovementInput()
    {
        verticalInput = movementInput.y;
        horizontalInput = movementInput.x;

        cameraInputY = cameraInput.y;
        cameraInputX = cameraInput.x;

        moveAmount = Mathf.Clamp01(Mathf.Abs(horizontalInput) + Mathf.Abs(verticalInput));

        // PlayerStamina의 강제 걷기 플래그
        bool staminaForceWalk = playerStamina != null && playerStamina.isForcedWalk;

        // PlayerDamaged의 회복 중 강제 걷기 플래그
        bool healingForceWalk = playerDamaged != null && playerDamaged.isHealing;

        // 둘 중 하나라도 true면 강제 걷기 상태로 간주
        bool forceWalk = staminaForceWalk || healingForceWalk;

        float animMoveAmount = forceWalk
            ? (moveAmount > 0f ? 0.3f : 0f)  // 걷기(0.3), 없으면 idle(0)
            : moveAmount;

        
        bool sprinting = forceWalk ? false : playerLocomotion.isSprinting;

        animatorManager.UpdateAnimatorValues(0, animMoveAmount, sprinting, forceWalk);
    }

    private void HandleSprintingInput()
    {
        if (animatorManager != null && animatorManager.IsAttacking)
        {
            playerLocomotion.isSprinting = false;
            return;
        }

        if (playerStamina != null && playerStamina.isForcedWalk)
        {
            playerLocomotion.isSprinting = false;
            return;
        }

        if (b_Input && moveAmount > 0.5f)
        {
            playerLocomotion.isSprinting = true;
        }
        else
        {
            playerLocomotion.isSprinting = false;
        }
    }

    private void HandleAttackInput()
    {
        if (!attackInput)
            return;
       

        attackInput = false;
        // 타이틀 화면 활성화 시 공격 입력 무시
        if (isTitleActive)
        {
            return;
        }

        if (!attackAllowed || animatorManager.IsAttacking)
            return;

        if (playerLocomotion.isRolling)
            return;

        animatorManager.PlayAttackAnimation();
        attackAllowed = false; // 입력 차단
    }

    private void HandleComboInput()
    {
        if (!comboInput)
            return;

        comboInput = false;

        if (!comboAllowed || animatorManager.IsAttacking || animatorManager.isComboed || animatorManager.isComboing)
            return;

        animatorManager.PlayComboAttack();
        comboAllowed = false;
    }


    private void HandleRollingInput()
    {
        if (blockRollInput)
        {
            return; // 입력 차단 중이므로 무시
        }

        if (rollInput)
        {
            rollInput = false;

            if (playerLocomotion != null)
            {
                playerLocomotion.HandleRollInput();
            }
        }
    }


    public void ClearAllInputs()
    {
        movementInput = Vector2.zero;
        cameraInput = Vector2.zero;
        moveAmount = 0f;

        cameraInputX = 0f;
        cameraInputY = 0f;
        verticalInput = 0f;
        horizontalInput = 0f;

        b_Input = false;
        attackInput = false;
        rollInput = false;
        comboInput = false;
        
        blockRollInput = false;
        blockTimer = 0f;
  
        isTitleActive = false;
    }
    
}
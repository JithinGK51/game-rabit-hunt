using System.Collections;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Player Settings")]
    public float moveSpeed = 5f;
    public float rotationSpeed = 100f;
    public float jumpForce = 5f;
    public bool canMove = true;
    public bool canRotate = true;
    
    [Header("Camera Settings")]
    public Camera playerCamera;
    public float mouseSensitivity = 2f;
    public float maxLookAngle = 80f;
    public float cameraSmoothness = 5f;
    
    [Header("Weapon System")]
    public GameObject bowPrefab;
    public GameObject gunPrefab;
    public Transform weaponHolder;
    public int currentWeaponIndex = 0;
    
    [Header("Mobile Controls")]
    public bool isMobile = false;
    public Joystick moveJoystick;
    public Joystick lookJoystick;
    public Button fireButton;
    public Button aimButton;
    public Button reloadButton;
    
    // Private variables
    private CharacterController characterController;
    private Vector3 moveDirection = Vector3.zero;
    private float verticalRotation = 0f;
    private Vector3 currentRotation;
    private Vector3 smoothVelocity;
    
    // Weapon references
    private GameObject currentWeapon;
    private Weapon weaponScript;
    private Bow bowScript;
    private Gun gunScript;
    
    // Input variables
    private float horizontalInput;
    private float verticalInput;
    private float mouseX;
    private float mouseY;
    private bool isJumping = false;
    private bool isAiming = false;
    
    // Events
    public System.Action<Weapon> OnWeaponChanged;
    public System.Action OnPlayerJumped;
    
    private void Start()
    {
        InitializeComponents();
        SetupWeapons();
        SetupMobileControls();
    }
    
    private void InitializeComponents()
    {
        characterController = GetComponent<CharacterController>();
        if (characterController == null)
            characterController = gameObject.AddComponent<CharacterController>();
            
        if (playerCamera == null)
            playerCamera = Camera.main;
            
        if (playerCamera == null)
            playerCamera = FindObjectOfType<Camera>();
            
        // Lock cursor for PC
        if (!isMobile)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }
    
    private void SetupWeapons()
    {
        if (weaponHolder == null)
        {
            GameObject holder = new GameObject("WeaponHolder");
            holder.transform.SetParent(transform);
            holder.transform.localPosition = new Vector3(0, 1.6f, 0.5f);
            weaponHolder = holder.transform;
        }
        
        // Create weapons
        if (bowPrefab != null)
        {
            GameObject bow = Instantiate(bowPrefab, weaponHolder);
            bow.SetActive(false);
        }
        
        if (gunPrefab != null)
        {
            GameObject gun = Instantiate(gunPrefab, weaponHolder);
            gun.SetActive(false);
        }
        
        // Set initial weapon
        SwitchWeapon(0);
    }
    
    private void SetupMobileControls()
    {
        if (isMobile)
        {
            // Setup joysticks and buttons
            if (moveJoystick != null)
            {
                moveJoystick.OnJoystickMoved.AddListener(OnMoveJoystickMoved);
            }
            
            if (lookJoystick != null)
            {
                lookJoystick.OnJoystickMoved.AddListener(OnLookJoystickMoved);
            }
            
            if (fireButton != null)
            {
                fireButton.onClick.AddListener(OnFireButtonPressed);
            }
            
            if (aimButton != null)
            {
                aimButton.onClick.AddListener(OnAimButtonPressed);
            }
            
            if (reloadButton != null)
            {
                reloadButton.onClick.AddListener(OnReloadButtonPressed);
            }
        }
    }
    
    private void Update()
    {
        if (!canMove)
            return;
            
        HandleInput();
        HandleMovement();
        HandleRotation();
        HandleWeaponInput();
    }
    
    private void HandleInput()
    {
        if (isMobile)
        {
            // Mobile input handled by joysticks
            return;
        }
        
        // PC Input
        horizontalInput = Input.GetAxis("Horizontal");
        verticalInput = Input.GetAxis("Vertical");
        mouseX = Input.GetAxis("Mouse X");
        mouseY = Input.GetAxis("Mouse Y");
        
        // Jump
        if (Input.GetButtonDown("Jump") && characterController.isGrounded)
        {
            Jump();
        }
        
        // Weapon switching
        if (Input.GetKeyDown(KeyCode.Q))
        {
            SwitchWeapon(0); // Bow
        }
        else if (Input.GetKeyDown(KeyCode.E))
        {
            SwitchWeapon(1); // Gun
        }
        
        // Fire
        if (Input.GetMouseButtonDown(0))
        {
            FireWeapon();
        }
        
        // Aim (for bow)
        if (Input.GetMouseButtonDown(1))
        {
            ToggleAim();
        }
        
        // Reload
        if (Input.GetKeyDown(KeyCode.R))
        {
            ReloadWeapon();
        }
        
        // Cursor unlock
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            ToggleCursor();
        }
    }
    
    private void HandleMovement()
    {
        // Calculate movement direction
        Vector3 forward = transform.forward * verticalInput;
        Vector3 right = transform.right * horizontalInput;
        moveDirection = (forward + right).normalized;
        
        // Apply movement
        if (moveDirection.magnitude > 0.1f)
        {
            Vector3 targetVelocity = moveDirection * moveSpeed;
            characterController.Move(targetVelocity * Time.deltaTime);
        }
        
        // Apply gravity
        if (!characterController.isGrounded)
        {
            moveDirection.y -= 9.81f * Time.deltaTime;
        }
        
        // Apply final movement
        characterController.Move(moveDirection * Time.deltaTime);
    }
    
    private void HandleRotation()
    {
        if (!canRotate)
            return;
            
        // Horizontal rotation (player body)
        transform.Rotate(Vector3.up * mouseX * mouseSensitivity);
        
        // Vertical rotation (camera)
        verticalRotation -= mouseY * mouseSensitivity;
        verticalRotation = Mathf.Clamp(verticalRotation, -maxLookAngle, maxLookAngle);
        
        // Smooth camera rotation
        Vector3 targetRotation = new Vector3(verticalRotation, 0, 0);
        currentRotation = Vector3.SmoothDamp(currentRotation, targetRotation, ref smoothVelocity, 1f / cameraSmoothness);
        
        if (playerCamera != null)
        {
            playerCamera.transform.localRotation = Quaternion.Euler(currentRotation);
        }
    }
    
    private void HandleWeaponInput()
    {
        if (weaponScript == null)
            return;
            
        // Auto-aim for bow when aiming
        if (bowScript != null && isAiming)
        {
            // Bow auto-aims when button is held
        }
    }
    
    private void Jump()
    {
        if (characterController.isGrounded)
        {
            moveDirection.y = jumpForce;
            isJumping = true;
            OnPlayerJumped?.Invoke();
            
            StartCoroutine(JumpCooldown());
        }
    }
    
    private IEnumerator JumpCooldown()
    {
        yield return new WaitForSeconds(0.1f);
        isJumping = false;
    }
    
    public void SwitchWeapon(int weaponIndex)
    {
        if (weaponIndex == currentWeaponIndex)
            return;
            
        // Hide current weapon
        if (currentWeapon != null)
        {
            currentWeapon.SetActive(false);
        }
        
        // Show new weapon
        currentWeaponIndex = weaponIndex;
        if (weaponIndex == 0 && bowPrefab != null)
        {
            currentWeapon = bowPrefab;
            weaponScript = currentWeapon.GetComponent<Weapon>();
            bowScript = currentWeapon.GetComponent<Bow>();
            gunScript = null;
        }
        else if (weaponIndex == 1 && gunPrefab != null)
        {
            currentWeapon = gunPrefab;
            weaponScript = currentWeapon.GetComponent<Weapon>();
            gunScript = currentWeapon.GetComponent<Gun>();
            bowScript = null;
        }
        
        if (currentWeapon != null)
        {
            currentWeapon.SetActive(true);
            OnWeaponChanged?.Invoke(weaponScript);
        }
    }
    
    public void FireWeapon()
    {
        if (weaponScript != null && weaponScript.CanFire())
        {
            weaponScript.Fire();
        }
    }
    
    public void ToggleAim()
    {
        if (bowScript != null)
        {
            isAiming = !isAiming;
            bowScript.ToggleAim();
        }
    }
    
    public void ReloadWeapon()
    {
        if (weaponScript != null)
        {
            weaponScript.Reload();
        }
    }
    
    private void ToggleCursor()
    {
        if (Cursor.lockState == CursorLockMode.Locked)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }
    
    // Mobile control methods
    private void OnMoveJoystickMoved(Vector2 direction)
    {
        horizontalInput = direction.x;
        verticalInput = direction.y;
    }
    
    private void OnLookJoystickMoved(Vector2 direction)
    {
        mouseX = direction.x;
        mouseY = direction.y;
    }
    
    private void OnFireButtonPressed()
    {
        FireWeapon();
    }
    
    private void OnAimButtonPressed()
    {
        ToggleAim();
    }
    
    private void OnReloadButtonPressed()
    {
        ReloadWeapon();
    }
    
    // Public methods
    public void SetMoveSpeed(float speed)
    {
        moveSpeed = speed;
    }
    
    public void SetRotationSpeed(float speed)
    {
        rotationSpeed = speed;
    }
    
    public void EnableMovement(bool enable)
    {
        canMove = enable;
    }
    
    public void EnableRotation(bool enable)
    {
        canRotate = enable;
    }
    
    public Weapon GetCurrentWeapon()
    {
        return weaponScript;
    }
    
    public bool IsAiming()
    {
        return isAiming;
    }
    
    public bool IsMoving()
    {
        return moveDirection.magnitude > 0.1f;
    }
    
    public Vector3 GetMoveDirection()
    {
        return moveDirection;
    }
    
    public float GetMoveSpeed()
    {
        return moveSpeed;
    }
    
    public float GetRotationSpeed()
    {
        return rotationSpeed;
    }
}

// Mobile control interfaces
public interface IJoystick
{
    event System.Action<Vector2> OnJoystickMoved;
}

public interface IButton
{
    event System.Action OnClick;
}

// Placeholder implementations
public class Joystick : MonoBehaviour, IJoystick
{
    public event System.Action<Vector2> OnJoystickMoved;
    
    public void SimulateJoystickMove(Vector2 direction)
    {
        OnJoystickMoved?.Invoke(direction);
    }
}

public class Button : MonoBehaviour, IButton
{
    public event System.Action OnClick;
    
    public void SimulateClick()
    {
        OnClick?.Invoke();
    }
}

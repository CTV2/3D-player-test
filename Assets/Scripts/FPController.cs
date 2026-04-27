using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using Unity.Cinemachine;
using System;
using System.Collections;
using TMPro;
using UnityEngine.SceneManagement;



public enum GravityDirection
{
    Down,
    Up,
    Left,
    Right,
    Forward,
    Backward
}

[RequireComponent(typeof(CharacterController))]
public class FPController : MonoBehaviour
{
    public int MaxHealth = 3;

    public int score = 0;
    public TextMeshProUGUI scoreText;
    [SerializeField] private string victorySceneName;
    [Header("Looking Parameters")]
    public Vector2 LookSensitivity = new Vector2(0.1f,0.1f);

    public float PitchLimit = 85f;

    [SerializeField] 
    float currentPitch = 0f;
    public int CurrentHealth = 3;

    public float CurrentPitch
    {
        get => currentPitch;
        set
    {
        currentPitch = Mathf.Clamp(value, -PitchLimit,PitchLimit);
    }
    }

    [Header("Movement Parameters")]

    [SerializeField] float WalkSpeed = 4f;
    [SerializeField] float SprintSpeed = 8f;


    public float MaxSpeed => SprintInput ? SprintSpeed : WalkSpeed;
    public float Acceleration = 15f;
    
    public Vector3 CurrentVelocity{get; private set;}
    public float CurrentSpeed{get; private set;}

   [Header("Input")]
    public Vector2 MoveInput;
    public Vector2 LookInput;

    public bool SprintInput;
    [Header("Components")]

    public GravityDirection gravityDir;
    [SerializeField] CinemachineCamera fpCamera;

    [SerializeField] CharacterController characterController;
    
    #region Unity Methods
    void OnValidate()
    {
        if (characterController == null)
        {
            characterController = GetComponent<CharacterController>();
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        hud.SetActive(true);
    }

    private GravityDirection lastGravityDir;
    public float rotationSpeed = 5f;
    private int lastHealth;
    // Update is called once per frame
    void Update()
    {
        if (gravityDir != lastGravityDir)
        {
            ApplyGravityDirection();
            RotateToGravity();
            lastGravityDir = gravityDir;
        }           

        MoveUpdate();
        LookUpdate();
    }
    #endregion

    #region Controller Methods
    private float Speed;
    private Vector3 gravityVelocity;
    void MoveUpdate()
    {
        Vector3 gravityDir = Physics.gravity.normalized;
        Vector3 up = -gravityDir;

        // Build movement relative to gravity
        Vector3 forward = Vector3.ProjectOnPlane(transform.forward, gravityDir).normalized;
        Vector3 right = Vector3.ProjectOnPlane(transform.right, gravityDir).normalized;

        Vector3 motion = forward * MoveInput.y + right * MoveInput.x;

        if (motion.sqrMagnitude > 1f)
            motion.Normalize();


        if (SprintInput) 
        {
            Speed = SprintSpeed;
        }
        else
        {
            Speed = WalkSpeed;
        }
       
        Vector3 move = motion * Speed;

        // apply gravity separately if needed
        move += Physics.gravity * Time.deltaTime;

        characterController.Move(move * Time.deltaTime);
        // Apply gravity
        gravityVelocity += Physics.gravity * Time.deltaTime;

        // Combine velocities
        Vector3 fullVelocity = CurrentVelocity + gravityVelocity;

        characterController.Move(fullVelocity * Time.deltaTime);

        // Ground handling
        if (characterController.isGrounded)
        {
            gravityVelocity = Vector3.ProjectOnPlane(gravityVelocity, up);
        }

        CurrentSpeed = CurrentVelocity.magnitude;
    }
    
    void LookUpdate()
    {
       Vector2 input = new Vector2(LookInput.x * LookSensitivity.x,LookInput.y * LookSensitivity.y);

       // looking up and down
       CurrentPitch -= input.y;

       fpCamera.transform.localRotation = Quaternion.Euler(CurrentPitch,0f,0f);

       //looking right and left 
        Vector3 gravityUp = -Physics.gravity.normalized;
        transform.Rotate(gravityUp, input.x, Space.World);
    }

    void ApplyGravityDirection()
    {
    switch (gravityDir)
    {
        case GravityDirection.Down:
            Physics.gravity = Vector3.down * 9.81f;
            break;

        case GravityDirection.Up:
            Physics.gravity = Vector3.up * 9.81f;
            break;

        case GravityDirection.Left:
            Physics.gravity = Vector3.left * 9.81f;
            break;

        case GravityDirection.Right:
            Physics.gravity = Vector3.right * 9.81f;
            break;

        case GravityDirection.Forward:
            Physics.gravity = Vector3.forward * 9.81f;
            break;

        case GravityDirection.Backward:
            Physics.gravity = Vector3.back * 9.81f;
            break;
    }

    gravityVelocity = Vector3.zero;
    }

    Quaternion GetGravityAlignedRotation()
    {
        Vector3 currentUp = transform.up;
        Vector3 targetUp = -Physics.gravity.normalized;


        Quaternion alignRotation = Quaternion.FromToRotation(currentUp, targetUp);

        return alignRotation * transform.rotation;
    }
    void RotateToGravity()
    {
        Quaternion targetRotation = GetGravityAlignedRotation();
        print(targetRotation);
        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            Time.deltaTime * rotationSpeed
        );
    }

    public GameObject hud;
    public void TakeDamage(int damage)
    {

        CurrentHealth -= damage;
        if (CurrentHealth <= 0)
        {
            // Handle player death (e.g., reload scene, show game over screen, etc.)
            Debug.Log("Player has died!");
        }

        hud.GetComponent<GameUIHandler>().HealthChanged();

    }

    #endregion

    #region Score Logic
    private void OnTriggerEnter(Collider other)
    {
        // Check if the object we hit has the "ChessPiece" tag
        if (other.gameObject.CompareTag("ChessPiece"))
        {
            // Increase score
            score++;
            
            // Update the UI text
            scoreText.text = "Pieces Collected: " + score + "/3";

            // Delete the piece from the scene
            Destroy(other.gameObject);
            
            Debug.Log("Piece collected! Current score: " + score);
            if (score == 3)
            {
                hud.SetActive(false);
                FadeAndLoad(victorySceneName, 3f);
            }
        }
    }

    [SerializeField] Image image;

    public void FadeAndLoad(string sceneName, float duration)
    {
        StartCoroutine(Fader(sceneName, duration));
    }

    IEnumerator Fader(string sceneName, float duration)
    {
        float t = 0;
        Color c = image.color;
        while (t < duration)
        {
            t += Time.deltaTime;
            c.a = t / duration;
            image.color = c;
            yield return null;
        }
        SceneManager.LoadScene(sceneName);
    }

    #endregion

}
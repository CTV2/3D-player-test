using Unity.VisualScripting;
using UnityEngine;
using Unity.Cinemachine;
using System;

[RequireComponent(typeof(CharacterController))]
public class FPController : MonoBehaviour
{
    [Header("Looking Parameters")]
    public Vector2 LookSensitivity = new Vector2(0.1f,0.1f);

    public float PitchLimit = 85f;

    [SerializeField] 
    float currentPitch = 0f;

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
        
    }

    // Update is called once per frame
    void Update()
    {
        MoveUpdate();
        LookUpdate();
    }
    #endregion

    #region Controller Methods

    void MoveUpdate()
    {
      Vector3 motion = transform.forward * MoveInput.y + transform.right * MoveInput.x;  
      motion.y = 0f;
      motion.Normalize();

      // Inside FPController.cs -> MoveUpdate()
    if(motion.sqrMagnitude >= 0.01f)
    {
        // Multiply motion by MaxSpeed here!
        CurrentVelocity = Vector3.MoveTowards(CurrentVelocity, motion * MaxSpeed, Acceleration * Time.deltaTime); 
    }
    else
    {
        CurrentVelocity = Vector3.MoveTowards(CurrentVelocity, Vector3.zero, Acceleration * Time.deltaTime); 
    }
    if (CurrentVelocity.magnitude > MaxSpeed)
{
    CurrentVelocity = CurrentVelocity.normalized * MaxSpeed;
}

      float verticalVelocity = Physics.gravity.y * 20f * Time.deltaTime;

      Vector3 fullVelocity = new Vector3(CurrentVelocity.x,verticalVelocity,CurrentVelocity.z);

      characterController.Move(fullVelocity * Time.deltaTime);

      // updating speed
      CurrentSpeed = CurrentVelocity.magnitude;
    }
    
    void LookUpdate()
    {
       Vector2 input = new Vector2(LookInput.x * LookSensitivity.x,LookInput.y * LookSensitivity.y);

       // looking up and down
       CurrentPitch -= input.y;

       fpCamera.transform.localRotation = Quaternion.Euler(CurrentPitch,0f,0f);

       //looking right and left 
       transform.Rotate(Vector3.up * input.x);
    }
    #endregion
}
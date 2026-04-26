using System;
using System.Diagnostics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(FPController))]
public class Player : MonoBehaviour
{   
    [Header("Components")]
    [SerializeField] FPController FPController;

    #region Input Handeling
    void OnMove(InputValue value)
    {
        FPController.MoveInput = value.Get<Vector2>();
    }
    void OnSprint(InputValue value)
    {
        FPController.SprintInput = true;
        
    }

    void OnSprintRelease(InputValue value)
    {
        FPController.SprintInput = false;
    }
    void OnLook(InputValue value)
    {
        FPController.LookInput = value.Get<Vector2>();

    }
    #endregion


    #region Unity Methods
    void OnValidate()
    {
        if (FPController == null) FPController = GetComponent<FPController>();
    }
    #endregion
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    // Update is called once per frame
    void Update()
    {
        
    }


}

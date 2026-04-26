using System;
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
        FPController.SprintInput = value.isPressed;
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

    //Reset level if player is caught
    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.gameObject.CompareTag("Enemy"))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}

using System;
using UnityEngine;
using UnityEngine.InputSystem;


public class GameInputManager : MonoBehaviour {


    public event EventHandler OnDroneAimStarted;
    public event EventHandler OnDroneAimCanceled;


    public static GameInputManager Instance;


    private InputActions inputActions;


    private void Awake() {
        Instance = this;

        inputActions = new InputActions();
    }

    private void OnEnable() {
        inputActions.Drone.HorizontalMovement.Enable();
        inputActions.Drone.VerticalMovement.Enable();
        inputActions.Drone.Rotation.Enable();
        inputActions.Drone.Aim.Enable();

        inputActions.Drone.Aim.started += DroneAim_Started;
        inputActions.Drone.Aim.canceled += DroneAim_Canceled;
    }

    private void OnDisable() {
        inputActions.Drone.HorizontalMovement.Disable();
        inputActions.Drone.VerticalMovement.Disable();
        inputActions.Drone.Rotation.Disable();
        inputActions.Drone.Aim.Disable();

        inputActions.Drone.Aim.started -= DroneAim_Started;
        inputActions.Drone.Aim.canceled -= DroneAim_Canceled;
    }

    public Vector2 GetDroneHorizontalMovement() {
        return inputActions.Drone.HorizontalMovement.ReadValue<Vector2>();
    }

    public float GetDroneVerticalMovement() {
        return inputActions.Drone.VerticalMovement.ReadValue<float>();
    }

    public float GetDroneRotation() {
        return inputActions.Drone.Rotation.ReadValue<float>();
    }

    private void DroneAim_Canceled(InputAction.CallbackContext obj) {
        OnDroneAimCanceled?.Invoke(this, EventArgs.Empty);
    }

    private void DroneAim_Started(InputAction.CallbackContext obj) {
        OnDroneAimStarted?.Invoke(this, EventArgs.Empty);
    }


}
using UnityEngine;


public class DroneVisual : MonoBehaviour {


    [SerializeField] private float rotationDamping;
    [SerializeField] private float maxPitch;
    [SerializeField] private float maxRoll;


    private GameInputManager gameInputManager;

    private float pitch;
    private float roll;


    private void Start() {
        gameInputManager = GameInputManager.Instance;
    }

    private void Update() {
        pitch = gameInputManager.GetDroneHorizontalMovement().y * maxPitch;
        roll = -gameInputManager.GetDroneHorizontalMovement().x * maxRoll;

        Quaternion targetRotation = Quaternion.Euler(pitch, 0f, roll);

        transform.localRotation = Quaternion.RotateTowards(transform.localRotation, targetRotation, rotationDamping * Time.deltaTime);
    }


}
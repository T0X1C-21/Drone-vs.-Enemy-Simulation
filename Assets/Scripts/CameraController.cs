using UnityEngine;


public class CameraController : MonoBehaviour {


    [SerializeField] private GameObject thirdPersonCameraGameObject;
    [SerializeField] private GameObject aimCameraGameObject;


    private void Start() {
        thirdPersonCameraGameObject.SetActive(true);
        aimCameraGameObject.SetActive(false);

        GameInputManager.Instance.OnDroneAimStarted += GameInputManager_OnDroneAimStarted;
        GameInputManager.Instance.OnDroneAimCanceled += GameInputManager_OnDroneAimCanceled;
    }

    private void GameInputManager_OnDroneAimStarted(object sender, System.EventArgs e) {
        thirdPersonCameraGameObject.SetActive(false);
        aimCameraGameObject.SetActive(true);
    }

    private void GameInputManager_OnDroneAimCanceled(object sender, System.EventArgs e) {
        thirdPersonCameraGameObject.SetActive(true);
        aimCameraGameObject.SetActive(false);
    }


}
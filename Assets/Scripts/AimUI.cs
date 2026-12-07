using System.Collections;
using UnityEngine;


public class AimUI : MonoBehaviour {


    [SerializeField] private float fadeSpeed;


    private CanvasGroup canvasGroup;


    private void Awake() {
        canvasGroup = GetComponent<CanvasGroup>();

        canvasGroup.alpha = 0f;
    }

    private void Start() {
        GameInputManager.Instance.OnDroneAimStarted += GameInputManager_OnDroneAimStarted;
        GameInputManager.Instance.OnDroneAimCanceled += GameInputManager_OnDroneAimCanceled;
    }

    private void GameInputManager_OnDroneAimStarted(object sender, System.EventArgs e) {
        StopAllCoroutines();
        StartCoroutine(AnimateAimHUDCoroutine(1f));
    }

    private void GameInputManager_OnDroneAimCanceled(object sender, System.EventArgs e) {
        StopAllCoroutines();
        StartCoroutine(AnimateAimHUDCoroutine(0f));
    }

    private IEnumerator AnimateAimHUDCoroutine(float targetValue) {
        while(canvasGroup.alpha != targetValue) {
            canvasGroup.alpha = Mathf.MoveTowards(canvasGroup.alpha, targetValue, fadeSpeed * Time.deltaTime);
            yield return null;
        }
    }


}
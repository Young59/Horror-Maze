using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class HandController : MonoBehaviour
{
    public InputActionReference triggerButton;   // 트리거 입력 액션 참조
    public bool isTrigger;                       // 트리거 입력 상태
    public Text textUI;                          // 안내 텍스트 UI

    void Start()
    {
        // 트리거 버튼 입력 이벤트 등록
        triggerButton.action.started += OnTriggerPressed;
        triggerButton.action.canceled += OnTriggerReleased;

        isTrigger = false;
    }

    void OnTriggerPressed(InputAction.CallbackContext context)
    {
        isTrigger = true;
    }

    void OnTriggerReleased(InputAction.CallbackContext context)
    {
        isTrigger = false;
    }

    // UI 텍스트 설정
    public void SetText(string text)
    {
        textUI.text = text;
    }
}

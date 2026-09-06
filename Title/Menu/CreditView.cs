using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CreditView : MonoBehaviour
{
    [SerializeField] private CanvasGroup _creditCanvasGroup;

    [SerializeField] private ScrollRect _creditScrollRect;
    [SerializeField] private TextMeshProUGUI _creditText;
    [SerializeField] private float _creditSliderMoveSpeed;

    public void Initialize(Func<MenuType, int, MenuInfo> getMenuInfoAction)
    {
        _creditText.text = getMenuInfoAction.Invoke(MenuType.Credit, 0).InfoText;
    }

    public void DisplayCredit(bool isDisplay)
    {
        if (isDisplay)
        {
            ResetCreditScrollValue();
        }
        _creditCanvasGroup.alpha = isDisplay ? 1f : 0f;
    }

    public void ResetCreditScrollValue()
    {
        _creditScrollRect.verticalNormalizedPosition = 1;
    }

    public void MoveCreditSlider(Vector2 input)
    {
        if (Mathf.Abs(input.y) < 0.2f) return;

        _creditScrollRect.verticalNormalizedPosition += input.y * _creditSliderMoveSpeed * Time.deltaTime;
        _creditScrollRect.verticalNormalizedPosition = Mathf.Clamp01(_creditScrollRect.verticalNormalizedPosition);
    }
}

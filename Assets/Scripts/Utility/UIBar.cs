using UnityEngine;
using UnityEngine.UI;

public class UIBar : MonoBehaviour
{
    [SerializeField] private Image fillImage;

    private void Start()
    {
        GetComponentInParent<CritterMotor>().stamina.onStaminaChanged += SetFill;
    }

    public void SetFill(float fill)
    {
        fill = Mathf.Clamp(fill, 0f, 1f);
        fillImage.fillAmount = fill;
    }
}

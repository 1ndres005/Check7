using UnityEngine;

public class HideUIOnButton : MonoBehaviour
{
    [Header("UI que se va a ocultar")]
    public GameObject uiToHide;

    // Llamar desde el Button
    public void HideUI()
    {
        if (uiToHide != null)
        {
            uiToHide.SetActive(false);
        }
        else
        {
            Debug.LogWarning("HideUIOnButton: uiToHide no está asignado.");
        }
    }
}

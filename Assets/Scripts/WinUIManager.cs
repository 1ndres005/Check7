using UnityEngine;

public class WinUIManager : MonoBehaviour
{
    public GameObject winUI;   // Panel "GANASTE"
    public GameObject loseUI;  // Panel "PERDISTE"

    void Start()
    {
        if (winUI) winUI.SetActive(false);
        if (loseUI) loseUI.SetActive(false);
    }

    public void ShowWin()
    {
        if (winUI) winUI.SetActive(true);
    }

    public void ShowLose()
    {
        if (loseUI) loseUI.SetActive(true);
    }
}

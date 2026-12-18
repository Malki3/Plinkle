using UnityEngine;

public class Game : MonoBehaviour
{
    public UI Ui;
    private static bool isGameStarted = false;
    
    void Start()
    {
        Ui.ShowStartScreen();
    }
    
    public void OnStartButtonClicked()
    {
        Ui.HideStartScreen();
        isGameStarted = true;
    }
    
    public static bool  IsGameStarted()
    {
        return isGameStarted;
    }

    public static bool IsGameNotStarted()
    {
        return !isGameStarted;
    }
}

using UnityEngine;
using TMPro;

public class UI : MonoBehaviour
{
    public TMP_Text ScoreText;
    public CanvasGroup CanvasGroup;
    
    public void ShowScore(int score)
    {
        ScoreText.text = score.ToString(); 
    }

    public void ShowStartScreen()
    {
        CanvasGroupDisplayer.Show(CanvasGroup);
    }

    public void HideStartScreen()
    {
        CanvasGroupDisplayer.Hide(CanvasGroup);
    }
}

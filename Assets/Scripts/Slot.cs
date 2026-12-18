using UnityEngine;

public class Slot : MonoBehaviour
{
    public int Points = 10;
    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Ball"))
        {
            OnBallEntered(other);
        }
    }

    private void OnBallEntered(object collider2D)
    {
        ScorePoints();
    }

    private void ScorePoints()
    {
        ScoreKeeper.Add(Points);
    }
}

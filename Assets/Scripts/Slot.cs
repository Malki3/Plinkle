using UnityEngine;

public class Slot : MonoBehaviour
{
    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Ball")
        {
            OnBallEntered(other);
        }
    }

    private void OnBallEntered(object collider2D)
    {
    
    }
}

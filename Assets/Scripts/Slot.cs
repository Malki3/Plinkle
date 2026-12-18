using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class Slot : MonoBehaviour
{
    public GameObject FireworksParticlePrefab;
    public UI Ui;
    public int Points = 10;
    public Sounds Sounds;

    
    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Ball"))
        {
            OnBallEntered(other);
        }
    }

    private void OnBallEntered(Collider2D ball)
    {
        ScorePoints();
        SpawnParticles(ball);
        PlayFireworksSound();
    }

    private void PlayFireworksSound()
    {
        Sounds.PlayFireworksSound();
    }

    private void SpawnParticles(Collider2D ball)
    {
        Vector3 particlePosition = getParticlePosition(ball);
        Instantiate(FireworksParticlePrefab, particlePosition, Quaternion.identity);
    }

    private Vector3 getParticlePosition(Collider2D ball)
    {
        Vector3 ballPosition = ball.transform.position;
        ballPosition.y = ballPosition.y + 0.25f;
        return ballPosition;
    }

    private void ScorePoints()
    {
        ScoreKeeper.Add(Points);
        Ui.ShowScore(ScoreKeeper.GetScore());
    }
}

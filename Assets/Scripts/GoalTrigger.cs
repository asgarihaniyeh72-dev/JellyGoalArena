using UnityEngine;

public class GoalTrigger : MonoBehaviour
{
    public enum GoalSide
    {
        LeftGoalForPlayer2,
        RightGoalForPlayer1
    }

    [SerializeField] private GoalSide goalSide;
    [SerializeField] private MatchManager matchManager;
    [SerializeField] private string ballTag = "Ball";

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag(ballTag) || matchManager == null) return;

        if (goalSide == GoalSide.RightGoalForPlayer1)
            matchManager.AddPlayer1Goal();
        else
            matchManager.AddPlayer2Goal();
    }
}
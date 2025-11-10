using UnityEngine;

public class NextTurnPrompt : MonoBehaviour
{
    public Transform user;
    public Transform[] waypoints;
    private int currentIndex = 0;

    // Called from NavigationManager
    public void ShowNextTurn(Transform[] path)
    {
        waypoints = path;
        currentIndex = 0;

        if (waypoints != null && waypoints.Length > 1)
        {
            Debug.Log("Next turn: move toward " + waypoints[currentIndex + 1].name);
        }
    }

    void Update()
    {
        if (waypoints == null || waypoints.Length == 0 || user == null)
            return;

        float distance = Vector3.Distance(user.position, waypoints[currentIndex].position);
        if (distance < 1f && currentIndex < waypoints.Length - 1)
        {
            currentIndex++;
            Debug.Log("Turn toward " + waypoints[currentIndex].name);
        }
    }
}

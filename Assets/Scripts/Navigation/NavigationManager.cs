using UnityEngine;

public class NavigationManager : MonoBehaviour
{
    [Header("Navigation Type")]
    public bool usePaintedLine = true;  // toggle between experimental/control

    [Header("References")]
    public GroundLineNavigation lineNav;
    public NextTurnPrompt promptNav;

    [Header("Waypoints")]
    public Transform[] waypoints;

    void Start()
    {
        if (usePaintedLine && lineNav != null)
        {
            lineNav.DrawPath(waypoints);
            if (promptNav != null) promptNav.enabled = false;
        }
        else if (promptNav != null)
        {
            promptNav.user = Camera.main.transform;
            promptNav.ShowNextTurn(waypoints);
            if (lineNav != null) lineNav.ClearPath();
        }
    }
}

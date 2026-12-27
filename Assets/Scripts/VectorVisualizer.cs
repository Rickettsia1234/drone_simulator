using UnityEngine;

public class VectorVisualizer : MonoBehaviour
{
    [SerializeField] private RobotTracker tracker;
    [SerializeField] private float lineHeight = 0.08f;
    [SerializeField] private LineRenderer forwardLine;
    [SerializeField] private LineRenderer toTargetLine;
    [SerializeField] private LineRenderer dotProjectionLine;
    [SerializeField] private LineRenderer crossPerpendicularLine;
    [SerializeField] private LineRenderer leftBoundaryLine;
    [SerializeField] private LineRenderer rightBoundaryLine;
    [SerializeField] private LineRenderer laserLine;
    [SerializeField] private GameObject leftTurnMarker;
    [SerializeField] private GameObject rightTurnMarker;

    private void LateUpdate()
    {
        Vector3 robotPos = tracker.transform.position;
        Vector3 baseOrigin = new Vector3(robotPos.x, lineHeight, robotPos.z);
        float scale = tracker.Config.VectorScale;
        Vector3 forward = tracker.ForwardVector;
        Vector3 toTarget = tracker.ToTargetVector;
        float dot = tracker.DotProduct;
        float halfAngle = tracker.Config.FireAngleDegrees * 0.5f;
        float boundaryLength = scale * 1.35f;

        Vector3 boundaryOrigin = baseOrigin;
        Vector3 leftDir = Quaternion.AngleAxis(-halfAngle, Vector3.up) * forward;
        Vector3 rightDir = Quaternion.AngleAxis(halfAngle, Vector3.up) * forward;
        leftBoundaryLine.SetPosition(0, boundaryOrigin);
        leftBoundaryLine.SetPosition(1, boundaryOrigin + leftDir * boundaryLength);
        rightBoundaryLine.SetPosition(0, boundaryOrigin);
        rightBoundaryLine.SetPosition(1, boundaryOrigin + rightDir * boundaryLength);

        Vector3 forwardOrigin = baseOrigin + Vector3.up * 0.01f;
        forwardLine.SetPosition(0, forwardOrigin);
        forwardLine.SetPosition(1, forwardOrigin + forward * scale);

        Vector3 targetOrigin = baseOrigin + Vector3.up * 0.02f;
        toTargetLine.SetPosition(0, targetOrigin);
        toTargetLine.SetPosition(1, targetOrigin + toTarget * scale);

        Vector3 dotOrigin = baseOrigin + Vector3.up * 0.03f;
        Vector3 dotFoot = dotOrigin + forward * (dot * scale);
        Color dotColor = dot >= 0f ? Color.green : Color.red;
        dotProjectionLine.startColor = dotColor;
        dotProjectionLine.endColor = dotColor;
        dotProjectionLine.SetPosition(0, dotOrigin);
        dotProjectionLine.SetPosition(1, dotFoot);

        Vector3 crossTargetTip = baseOrigin + Vector3.up * 0.04f + toTarget * scale;
        Vector3 crossFoot = baseOrigin + Vector3.up * 0.04f + forward * (dot * scale);
        crossPerpendicularLine.SetPosition(0, crossTargetTip);
        crossPerpendicularLine.SetPosition(1, crossFoot);

        laserLine.enabled = tracker.IsLaserActive;
        Vector3 laserStart = baseOrigin + Vector3.up * 0.06f;
        Vector3 targetPos = tracker.Target.transform.position;
        Vector3 laserEnd = new Vector3(targetPos.x, lineHeight + 0.06f, targetPos.z);
        laserLine.SetPosition(0, laserStart);
        laserLine.SetPosition(1, laserEnd);

        leftTurnMarker.SetActive(tracker.TurnDirection < 0f);
        rightTurnMarker.SetActive(tracker.TurnDirection > 0f);
    }
}

using UnityEngine;
using UnityEngine.UI;

public class TrackingHud : MonoBehaviour
{
    [SerializeField] private RobotTracker tracker;
    [SerializeField] private Text statusText;
    [SerializeField] private Text dotText;
    [SerializeField] private Text crossText;
    [SerializeField] private Text angleText;
    [SerializeField] private Text hitCountText;

    private void Awake()
    {
        Font koreanFont = Font.CreateDynamicFontFromOSFont(new[] { "Malgun Gothic", "Arial" }, 24);
        statusText.font = koreanFont;
        dotText.font = koreanFont;
        crossText.font = koreanFont;
        angleText.font = koreanFont;
        hitCountText.font = koreanFont;
    }

    private void LateUpdate()
    {
        string crossDirection = tracker.CrossY > 0.001f ? "우측 (+)" : (tracker.CrossY < -0.001f ? "좌측 (-)" : "정렬 (0)");

        statusText.text = $"현재 상태: {tracker.CurrentStatus}";
        dotText.text = $"내적 (Dot): {tracker.DotProduct:F3} / 발사 임계값: {tracker.FireThreshold:F3}";
        crossText.text = $"외적 Y (Cross.y): {tracker.CrossY:F3} ({crossDirection})";
        angleText.text = $"사이각: {tracker.AngleDegrees:F1}°";
        hitCountText.text = $"명중 횟수: {tracker.HitCount}";
    }
}

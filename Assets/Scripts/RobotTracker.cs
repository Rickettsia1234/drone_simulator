using System;
using UnityEngine;

public class RobotTracker : MonoBehaviour
{
    [SerializeField] private RobotMathConfig config;
    [SerializeField] private TargetController target;

    public event Action LaserFired = delegate { };

    private Vector3 forwardVector;
    private Vector3 toTargetVector;
    private float dotProduct;
    private float crossY;
    private float angleDegrees;
    private float fireThreshold;
    private string currentStatus = string.Empty;
    private int hitCount;
    private float cooldownTimer;
    private float laserTimer;
    private float turnDirection;

    public RobotMathConfig Config => config;
    public TargetController Target => target;
    public Vector3 ForwardVector => forwardVector;
    public Vector3 ToTargetVector => toTargetVector;
    public float DotProduct => dotProduct;
    public float CrossY => crossY;
    public float AngleDegrees => angleDegrees;
    public string CurrentStatus => currentStatus;
    public int HitCount => hitCount;
    public float FireThreshold => fireThreshold;
    public bool IsLaserActive => laserTimer > 0f;
    public float TurnDirection => turnDirection;

    private void Update()
    {
        if (cooldownTimer > 0f)
        {
            cooldownTimer -= Time.deltaTime;
        }

        if (laserTimer > 0f)
        {
            laserTimer -= Time.deltaTime;
        }

        forwardVector = new Vector3(transform.forward.x, 0f, transform.forward.z).normalized;

        Vector3 delta = target.transform.position - transform.position;
        Vector3 planarDelta = new Vector3(delta.x, 0f, delta.z);
        float distance = planarDelta.magnitude;
        toTargetVector = planarDelta.normalized;

        dotProduct = Vector3.Dot(forwardVector, toTargetVector);
        crossY = Vector3.Cross(forwardVector, toTargetVector).y;
        angleDegrees = Mathf.Acos(Mathf.Clamp(dotProduct, -1f, 1f)) * Mathf.Rad2Deg;
        fireThreshold = Mathf.Cos(config.FireAngleDegrees * 0.5f * Mathf.Deg2Rad);

        if (distance > config.AttackRange)
        {
            turnDirection = 0f;
            currentStatus = "사거리 밖 대기";
            return;
        }

        if (dotProduct >= fireThreshold)
        {
            turnDirection = 0f;
            currentStatus = "조준 완료 · 발사";

            if (cooldownTimer <= 0f)
            {
                cooldownTimer = config.FireCooldown;
                laserTimer = config.LaserDuration;
                hitCount++;
                target.TakeHit();
                LaserFired.Invoke();
            }

            return;
        }

        if (dotProduct < 0f && Mathf.Abs(crossY) <= config.RearDeadZoneThreshold)
        {
            turnDirection = 1f;
            currentStatus = "정후면 예외 회전";
        }
        else if (crossY > 0f)
        {
            turnDirection = 1f;
            currentStatus = "우회전 추적";
        }
        else
        {
            turnDirection = -1f;
            currentStatus = "좌회전 추적";
        }

        transform.rotation = Quaternion.AngleAxis(turnDirection * config.RotationSpeed * Time.deltaTime, Vector3.up) * transform.rotation;
    }
}

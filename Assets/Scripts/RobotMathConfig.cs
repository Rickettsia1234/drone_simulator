using UnityEngine;

[CreateAssetMenu(fileName = "RobotMathConfig", menuName = "TopDownMath/RobotMathConfig")]
public class RobotMathConfig : ScriptableObject
{
    [SerializeField] private float rotationSpeed = 45f;
    [SerializeField] private float fireAngleDegrees = 20f;
    [SerializeField] private float rearDeadZoneThreshold = 0.01f;
    [SerializeField] private float attackRange = 12f;
    [SerializeField] private float fireCooldown = 0.5f;
    [SerializeField] private float laserDuration = 0.15f;
    [SerializeField] private float vectorScale = 3f;
    [SerializeField] private float targetMoveSpeed = 11f;

    public float RotationSpeed => rotationSpeed;
    public float FireAngleDegrees => fireAngleDegrees;
    public float RearDeadZoneThreshold => rearDeadZoneThreshold;
    public float AttackRange => attackRange;
    public float FireCooldown => fireCooldown;
    public float LaserDuration => laserDuration;
    public float VectorScale => vectorScale;
    public float TargetMoveSpeed => targetMoveSpeed;
}

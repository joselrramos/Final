using UnityEngine;
using System.Collections;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(AnimationStateChanger))]
[RequireComponent(typeof(Health))]
public class Creature : MonoBehaviour
{
    [Header("Stats")]
    public float rotationSpeed = 100f;

    [Header("Gravity and Ground")]
    public float gravity = -9.81f;
    public float groundedGravity = -2;
    float gravityTracker = 0f;
    public Transform groundReferenceTransform;
    public LayerMask groundLayerMask;



    public float _baseSpeed = 10f;

    [Header("Dash")]
    [SerializeField] private float dashingPower = 20f;
    [SerializeField] private float dashingTime = 0.3f;
    [SerializeField] private float dashingCooldown = 0.75f;
    [SerializeField] private TrailRenderer tr;

    CharacterController characterController;
    AnimationStateChanger animationStateChanger;

    public bool IsDashing { get; private set; } = false;
    bool canDash = true;

    [Header("Animation")]
    public float walkAnimationSpeedMultiplier = 1.5f;
    public float baseWalkSpeed = 10;


    void Awake()
    {
        animationStateChanger = GetComponent<AnimationStateChanger>();
        characterController = GetComponent<CharacterController>();
        if (tr) tr.emitting = false;
    }

    void Update()
    {
        SimulateGravity();

        if (Input.GetKeyDown(KeyCode.LeftShift) && canDash)
            StartCoroutine(Dash());
    }

    void SimulateGravity()
    {
        if (IsOnGround())
            gravityTracker = groundedGravity;

        gravityTracker += gravity * Time.deltaTime;

        characterController.Move(new Vector3(0f, gravityTracker, 0f) * Time.deltaTime);
    }

    bool IsOnGround()
    {
        return Physics.OverlapSphere(groundReferenceTransform.position, 0.25f, groundLayerMask).Length > 0;
    }

    public void Move(Vector3 unitMovement)
    {
        if (IsDashing) return;
        if (unitMovement.sqrMagnitude == 0f)
        {
            animationStateChanger.ChangeAnimationState("Idle");
            return;
        }
        unitMovement = unitMovement.normalized;
        transform.rotation = Quaternion.Lerp(transform.rotation,
            Quaternion.LookRotation(unitMovement),
            rotationSpeed * Time.deltaTime);

        animationStateChanger.ChangeAnimationState("Walk", (_baseSpeed / baseWalkSpeed) * walkAnimationSpeedMultiplier);
        characterController.Move(unitMovement * _baseSpeed * Time.deltaTime);
    }

    IEnumerator Dash()
    {
        canDash = false;
        IsDashing = true;
        if (tr) tr.emitting = true;

        Vector3 dir = transform.forward;

        float t = 0f;
        while (t < dashingTime)
        {
            characterController.Move(dir * dashingPower * Time.deltaTime + Vector3.up * 0.01f);
            t += Time.deltaTime;
            yield return null;
        }

        IsDashing = false;
        if (tr) tr.emitting = false;

        yield return new WaitForSeconds(dashingCooldown);
        canDash = true;
    }
}

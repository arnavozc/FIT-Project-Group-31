using UnityEngine;

[DefaultExecutionOrder(100)]
[DisallowMultipleComponent]
public sealed class PlayerAnimationDriver : MonoBehaviour
{
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private Animator animator;
    [SerializeField, Min(0f)] private float speedDampTime = 0.1f;

    private static readonly int SpeedParameter = Animator.StringToHash("Speed");

    private void Awake()
    {
        if (playerMovement == null)
            playerMovement = GetComponent<PlayerMovement>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>(true);

        if (playerMovement == null || animator == null)
        {
            Debug.LogError("PlayerAnimationDriver requires PlayerMovement and a child Animator.", this);
            enabled = false;
            return;
        }

        animator.applyRootMotion = false;
    }

    private void Update()
    {
        animator.SetFloat(
            SpeedParameter,
            playerMovement.CurrentSpeed,
            speedDampTime,
            Time.deltaTime);
    }
}

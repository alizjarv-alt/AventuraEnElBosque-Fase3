using UnityEngine;

namespace Gamekit2D
{
    /// <summary>
    /// Keeps Leo's backpack attached to his animated pose and facing direction.
    /// </summary>
    public sealed class BackpackAnimationFollower : MonoBehaviour
    {
        private static readonly int HorizontalSpeedHash = Animator.StringToHash("HorizontalSpeed");
        private static readonly int VerticalSpeedHash = Animator.StringToHash("VerticalSpeed");
        private static readonly int GroundedHash = Animator.StringToHash("Grounded");
        private static readonly int CrouchingHash = Animator.StringToHash("Crouching");

        private PlayerCharacter player;
        private Animator playerAnimator;
        private Transform backpackStraps;
        private Vector3 basePosition;
        private Vector3 baseScale;
        private Vector3 baseStrapsPosition;
        private Vector3 baseStrapsScale;

        private void Awake()
        {
            player = GetComponentInParent<PlayerCharacter>();
            if (player != null)
                playerAnimator = player.GetComponent<Animator>();

            backpackStraps = transform.Find("EquippedBackpackStraps");
            basePosition = transform.localPosition;
            baseScale = transform.localScale;

            if (backpackStraps != null)
            {
                baseStrapsPosition = backpackStraps.localPosition;
                baseStrapsScale = backpackStraps.localScale;
            }
        }

        private void LateUpdate()
        {
            if (player == null || playerAnimator == null || player.spriteRenderer == null)
                return;

            bool facingLeft = player.spriteRenderer.flipX != player.spriteOriginallyFacesLeft;
            bool grounded = playerAnimator.GetBool(GroundedHash);
            bool crouching = playerAnimator.GetBool(CrouchingHash);
            float horizontalSpeed = Mathf.Clamp01(Mathf.Abs(playerAnimator.GetFloat(HorizontalSpeedHash)));
            float verticalSpeed = playerAnimator.GetFloat(VerticalSpeedHash);

            Vector3 position = basePosition;
            position.x = Mathf.Abs(basePosition.x) * (facingLeft ? 1f : -1f);

            float runBob = grounded && !crouching
                ? Mathf.Sin(Time.time * 14f) * 0.025f * horizontalSpeed
                : 0f;
            float jumpSway = grounded ? 0f : Mathf.Clamp(-verticalSpeed * 0.003f, -0.06f, 0.06f);
            position.y = basePosition.y - (crouching ? 0.14f : 0f) + runBob + jumpSway;
            transform.localPosition = position;

            Vector3 scale = baseScale;
            scale.x = Mathf.Abs(baseScale.x) * (facingLeft ? 1f : -1f);
            transform.localScale = scale;

            if (backpackStraps != null)
            {
                Vector3 strapsPosition = baseStrapsPosition;
                strapsPosition.x = -position.x / scale.x;
                backpackStraps.localPosition = strapsPosition;

                Vector3 strapsScale = baseStrapsScale;
                strapsScale.x = Mathf.Abs(baseStrapsScale.x) * (facingLeft ? 1f : -1f);
                backpackStraps.localScale = strapsScale;
            }

            float swing = grounded
                ? Mathf.Sin(Time.time * 14f) * 2.5f * horizontalSpeed
                : Mathf.Clamp(-verticalSpeed * 0.12f, -4f, 4f);
            transform.localRotation = Quaternion.Euler(0f, 0f, facingLeft ? -swing : swing);
        }
    }
}

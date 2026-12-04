using UnityEngine;

namespace Gamekit2D
{
    /// <summary>Switches Leo to the backpack-integrated sprite animations when equipped.</summary>
    public sealed class BackpackAnimationFollower : MonoBehaviour
    {
        [SerializeField] private RuntimeAnimatorController backpackAnimatorController;

        private Animator playerAnimator;
        private RuntimeAnimatorController originalAnimatorController;

        private void Awake()
        {
            PlayerCharacter player = GetComponentInParent<PlayerCharacter>();
            if (player != null)
                playerAnimator = player.GetComponent<Animator>();

            if (playerAnimator != null)
                originalAnimatorController = playerAnimator.runtimeAnimatorController;
        }

        private void OnEnable()
        {
            if (playerAnimator != null && backpackAnimatorController != null)
                playerAnimator.runtimeAnimatorController = backpackAnimatorController;
        }

        private void OnDisable()
        {
            if (playerAnimator != null && backpackAnimatorController != null &&
                playerAnimator.runtimeAnimatorController == backpackAnimatorController)
                playerAnimator.runtimeAnimatorController = originalAnimatorController;
        }
    }
}

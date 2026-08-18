using UnityEngine;
namespace SpaceAttack{
public class PlayerManager : MonoBehaviour
{
    PlayerCamera playerCamera;
    InputManager inputManager;
    LocomotionManager playerLocomotionManager;

    void Awake()
    {
        playerCamera = FindFirstObjectByType<PlayerCamera>();
        inputManager = GetComponent<InputManager>();
        playerLocomotionManager = GetComponent<LocomotionManager>();
    }

    void Update()
    {
        inputManager.HandleAllInputs();
    }

    private void FixedUpdate()
    {
        playerLocomotionManager.HandleAllLocomotion();
    }

    private void LateUpdate()
    {
        playerCamera.HandleCameraMovement();
    }
}
}

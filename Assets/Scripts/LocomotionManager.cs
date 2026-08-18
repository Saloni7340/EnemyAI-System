using UnityEngine;
namespace SpaceAttack{
public class LocomotionManager : MonoBehaviour
{

    InputManager inputManager;
   [Header("Camera Transform")]
   public Transform cameraHolderTransform;

   [Header("MOvement Speed")]
   public float rotationSpeed = 5f;

   [Header("Rotation Variables")]
   UnityEngine.Quaternion targetRotation;
   UnityEngine.Quaternion playerRotation;

    private void Awake()
    {
        inputManager = GetComponent<InputManager>();
    }

    public void HandleAllLocomotion()
    {
        HandleRotation();
    }

    private void HandleRotation()
    {
        targetRotation = UnityEngine.Quaternion.Euler(0, cameraHolderTransform.eulerAngles.y, 0);
        playerRotation = UnityEngine.Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);

        if(inputManager.verticalMovementInput != 0 || inputManager.horizontalMovementInput != 0)
        {
            transform.rotation = playerRotation;
        }
    }
}
}
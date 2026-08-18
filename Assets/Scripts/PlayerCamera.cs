using System.Numerics;
using Unity.VisualScripting;
using UnityEngine;
namespace SpaceAttack{
public class PlayerCamera : MonoBehaviour
{
   public InputManager inputManager;
   public Transform cameraPivot;
   public Camera cameraObject;
   public GameObject player;
   UnityEngine.Vector3 targetPosition;
   UnityEngine.Vector3 cameraFollowVelocity = UnityEngine.Vector3.zero;

    [Header("Camera Speeds")]
    public float CameraSmoothTime = 0.2f;

    float lookAmountVertical;
    float lookAmountHorizontal;
    float maximumPivotAngle = 15;
    float minimumPivotAngle = -15;
    UnityEngine.Vector3 cameraRotation;
    UnityEngine.Quaternion targetRotation;


    public void HandleCameraMovement()
    {
        FollowPlayer();
        RotateCamera();
    }

    public void FollowPlayer()
    {
        targetPosition = UnityEngine.Vector3.SmoothDamp(transform.position, player.transform.position, ref cameraFollowVelocity, CameraSmoothTime * Time.deltaTime);
        transform.position = targetPosition;
    }

    private void RotateCamera()
    {
        lookAmountVertical = lookAmountVertical + (inputManager.horizontalCameraInput);
        lookAmountHorizontal = lookAmountHorizontal - (inputManager.verticalCameraInput);
        lookAmountHorizontal = Mathf.Clamp(lookAmountHorizontal, minimumPivotAngle, maximumPivotAngle);

        cameraRotation = UnityEngine.Vector3.zero;
        cameraRotation.y = lookAmountVertical;
        targetRotation = UnityEngine.Quaternion.Euler(cameraRotation);
        targetRotation = UnityEngine.Quaternion.Slerp(transform.rotation, targetRotation,CameraSmoothTime);
        transform.rotation = targetRotation;

        cameraRotation = UnityEngine.Vector3.zero;
        cameraRotation.x = lookAmountHorizontal;
        targetRotation = UnityEngine.Quaternion.Euler(cameraRotation);
        targetRotation = UnityEngine.Quaternion.Slerp(cameraPivot.localRotation, targetRotation, CameraSmoothTime);
        cameraPivot.localRotation = targetRotation;
    }


}
}

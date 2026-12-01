using UnityEngine;

namespace Levo.Player
{
    /// <summary>
    /// Sets the player camera's vertical field of view. Added after a user test found the view too narrow.
    /// It also switches off "Physical Camera" mode, because in that mode the Inspector's field of view is
    /// ignored and the focal length decides the view instead. Put it on the Camera (or its parent).
    /// </summary>
    public class CameraFieldOfView : MonoBehaviour
    {
        [SerializeField] Camera targetCamera;
        [SerializeField] float fieldOfView = FovMath.Default;

        public float FieldOfView
        {
            get => fieldOfView;
            set { fieldOfView = FovMath.Clamp(value); Apply(); }
        }

        void Awake()
        {
            if (targetCamera == null) targetCamera = GetComponentInChildren<Camera>();
            if (targetCamera == null) targetCamera = Camera.main;
            if (targetCamera == null)
            {
                Debug.LogError("CameraFieldOfView needs a Camera on this object, a child, or tagged MainCamera.", this);
                enabled = false;
                return;
            }
            Apply();
        }

        void OnValidate() => fieldOfView = FovMath.Clamp(fieldOfView);

        public void Apply()
        {
            if (targetCamera == null) return;
            targetCamera.usePhysicalProperties = false;
            targetCamera.fieldOfView = FovMath.Clamp(fieldOfView);
        }
    }
}

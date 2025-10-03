using UnityEngine;
using System.Collections;

namespace HausFig.ConfigSystem.Tools
{
    /// <summary>
    /// Controlador de vuelo de cámara para navegación tipo Scene View de Unity.
    /// Permite movimiento libre con WASD, Q/E para vertical, mouse con click derecho, y Shift para sprint.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public class CameraFlyController : MonoBehaviour
    {
        #region Constants
        private const float c_MinSensitivity = 0.1f;
        private const float c_MaxSensitivity = 5.0f;
        private const float c_MinSpeed = 1.0f;
        private const float c_MaxSpeed = 100.0f;
        private const float c_MinSprintMultiplier = 1.5f;
        private const float c_MaxSprintMultiplier = 10.0f;
        #endregion

        #region Movement Settings
        [Header("Movement Settings")]
        [SerializeField, Range(c_MinSpeed, c_MaxSpeed)]
        private float baseSpeed = 10.0f;

        [SerializeField, Range(c_MinSprintMultiplier, c_MaxSprintMultiplier)]
        private float sprintMultiplier = 3.0f;

        [SerializeField, Range(1.0f, 20.0f)]
        private float smoothingFactor = 8.0f;
        #endregion

        #region Mouse Settings
        [Header("Mouse Settings")]
        [SerializeField, Range(c_MinSensitivity, c_MaxSensitivity)]
        private float mouseSensitivity = 2.0f;

        [SerializeField]
        private bool invertY = false;
        #endregion

        #region Control Settings
        [Header("Control Settings")]
        [SerializeField]
        private bool enableOnStart = true;

        [SerializeField]
        private KeyCode toggleKey = KeyCode.F;

        [SerializeField]
        private KeyCode sprintKey = KeyCode.LeftShift;
        #endregion

        #region Private Fields
        private Vector3 m_TargetVelocity;
        private Vector3 m_CurrentVelocity;
        private Vector2 m_MouseDelta;
        private bool m_IsControlEnabled;
        private bool m_IsMouseControlActive;
        private Vector3 m_LastMousePosition;
        private Camera m_CameraComponent;
        #endregion

        #region Events
        public System.Action<bool> OnControlStateChanged;
        #endregion

        #region Unity Lifecycle
        private void Awake()
        {
            m_CameraComponent = GetComponent<Camera>();
            if (m_CameraComponent == null)
            {
                Debug.LogError($"[CameraFlyController] No se encontró componente Camera en {gameObject.name}");
                enabled = false;
                return;
            }
        }

        private void Start()
        {
            m_IsControlEnabled = enableOnStart;
            InitializeCursor();
        }

        private void Update()
        {
            HandleToggleInput();

            // El control siempre está habilitado, se controla por tecla F o click derecho
            HandleMouseInput();
            HandleMovementInput();
            ApplyMovement();
        }

        private void OnDisable()
        {
            ReleaseCursor();
        }
        #endregion

        #region Input Handling
        private void HandleToggleInput()
        {
            // La tecla F ahora se usa para control del mouse, no para toggle
            // Si necesitas toggle, puedes usar otra tecla o combinación
        }

        private void HandleMouseInput()
        {
            // Activar control del mouse con click derecho o tecla F mantenida
            bool shouldActivateMouseControl = Input.GetMouseButton(1) || Input.GetKey(toggleKey);

            if (shouldActivateMouseControl && !m_IsMouseControlActive)
            {
                m_IsMouseControlActive = true;
                m_LastMousePosition = Input.mousePosition;
                LockCursor();
            }
            else if (!shouldActivateMouseControl && m_IsMouseControlActive)
            {
                m_IsMouseControlActive = false;
                ReleaseCursor();
            }

            // Procesar movimiento del mouse solo si está activo
            if (m_IsMouseControlActive)
            {
                Vector2 mouseDelta = new Vector2(
                    Input.GetAxis("Mouse X"),
                    Input.GetAxis("Mouse Y") * (invertY ? 1.0f : -1.0f)
                );

                m_MouseDelta = mouseDelta * mouseSensitivity;
                ApplyMouseRotation();
            }
        }

        private void HandleMovementInput()
        {
            Vector3 inputVector = Vector3.zero;

            // Movimiento horizontal (WASD)
            if (Input.GetKey(KeyCode.W)) inputVector += Vector3.forward;
            if (Input.GetKey(KeyCode.S)) inputVector += Vector3.back;
            if (Input.GetKey(KeyCode.A)) inputVector += Vector3.left;
            if (Input.GetKey(KeyCode.D)) inputVector += Vector3.right;

            // Movimiento vertical global (Q/E)
            if (Input.GetKey(KeyCode.Q)) inputVector += Vector3.down;
            if (Input.GetKey(KeyCode.E)) inputVector += Vector3.up;

            // Aplicar velocidad base
            float currentSpeed = baseSpeed;

            // Aplicar sprint si se mantiene presionado
            if (Input.GetKey(sprintKey))
            {
                currentSpeed *= sprintMultiplier;
            }

            // Convertir input local a movimiento mundial para horizontal, mantener vertical global
            Vector3 horizontalMovement = transform.TransformDirection(new Vector3(inputVector.x, 0, inputVector.z));
            Vector3 verticalMovement = new Vector3(0, inputVector.y, 0); // Siempre global

            m_TargetVelocity = (horizontalMovement + verticalMovement).normalized * currentSpeed;
        }
        #endregion

        #region Movement Application
        private void ApplyMovement()
        {
            // Suavizado del movimiento
            m_CurrentVelocity = Vector3.Lerp(m_CurrentVelocity, m_TargetVelocity, smoothingFactor * Time.deltaTime);

            // Aplicar movimiento
            transform.position += m_CurrentVelocity * Time.deltaTime;
        }

        private void ApplyMouseRotation()
        {
            if (m_MouseDelta.magnitude < 0.01f)
                return;

            // Rotación horizontal (Y-axis) - siempre global
            transform.Rotate(Vector3.up, m_MouseDelta.x, Space.World);

            // Rotación vertical (X-axis) - local para evitar roll
            transform.Rotate(Vector3.right, m_MouseDelta.y, Space.Self);

            // Limitar rotación vertical para evitar gimbal lock
            Vector3 eulerAngles = transform.eulerAngles;
            eulerAngles.x = ClampAngle(eulerAngles.x, -80f, 80f);
            eulerAngles.z = 0f; // Eliminar cualquier roll no deseado
            transform.eulerAngles = eulerAngles;
        }
        #endregion

        #region Cursor Management
        private void LockCursor()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void ReleaseCursor()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        private void InitializeCursor()
        {
            if (m_IsControlEnabled)
            {
                // No bloquear cursor al inicio, solo cuando se use click derecho
                ReleaseCursor();
            }
        }
        #endregion

        #region Utility Methods
        private float ClampAngle(float angle, float min, float max)
        {
            if (angle > 180f)
                angle -= 360f;

            return Mathf.Clamp(angle, min, max);
        }
        #endregion

        #region Public Methods
        /// <summary>
        /// Activa o desactiva el control de vuelo de la cámara
        /// </summary>
        /// <param name="enabled">True para activar, false para desactivar</param>
        public void SetControlEnabled(bool enabled)
        {
            if (m_IsControlEnabled != enabled)
            {
                m_IsControlEnabled = enabled;

                if (!enabled)
                {
                    m_IsMouseControlActive = false;
                    m_CurrentVelocity = Vector3.zero;
                    m_TargetVelocity = Vector3.zero;
                    ReleaseCursor();
                }
                else
                {
                    InitializeCursor();
                }

                OnControlStateChanged?.Invoke(enabled);
            }
        }

        /// <summary>
        /// Alterna el estado de control de la cámara
        /// </summary>
        public void ToggleControl()
        {
            SetControlEnabled(!m_IsControlEnabled);
        }

        /// <summary>
        /// Detiene inmediatamente todo movimiento de la cámara
        /// </summary>
        public void StopMovement()
        {
            m_CurrentVelocity = Vector3.zero;
            m_TargetVelocity = Vector3.zero;
        }

        /// <summary>
        /// Verifica si el control de vuelo está actualmente habilitado
        /// </summary>
        public bool IsControlEnabled => m_IsControlEnabled;

        /// <summary>
        /// Verifica si el control del mouse está actualmente activo
        /// </summary>
        public bool IsMouseControlActive => m_IsMouseControlActive;

        /// <summary>
        /// Establece el campo de visión (FOV) de la cámara.
        /// </summary>
        /// <param name="fov">El nuevo campo de visión a establecer.</param>
        public void SetCameraFOV(float fov)
        {
            if (m_CameraComponent != null)
            {
                m_CameraComponent.fieldOfView = fov;
            }
            else
            {
                Debug.LogError("[CameraFlyController] Componente de cámara no encontrado.");
            }
        }
        #endregion

        #region Context Menu (Editor Only)
#if UNITY_EDITOR
        [ContextMenu("Toggle Camera Fly Control")]
        private void DebugToggleControl()
        {
            ToggleControl();
            Debug.Log($"[CameraFlyController] Control {(m_IsControlEnabled ? "activado" : "desactivado")}");
        }

        [ContextMenu("Reset Camera Position")]
        private void DebugResetPosition()
        {
            transform.position = Vector3.zero;
            transform.rotation = Quaternion.identity;
            StopMovement();
            Debug.Log("[CameraFlyController] Posición y rotación de cámara reiniciadas");
        }

        [ContextMenu("Debug Camera Info")]
        private void DebugCameraInfo()
        {
            Debug.Log($"[CameraFlyController] Estado: {(m_IsControlEnabled ? "Activo" : "Inactivo")}, " +
                     $"Posición: {transform.position}, " +
                     $"Rotación: {transform.eulerAngles}, " +
                     $"Velocidad: {m_CurrentVelocity.magnitude:F2}");
        }
#endif
        #endregion
    }
}
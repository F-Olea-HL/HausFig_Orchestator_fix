using UnityEngine;

namespace HausFig.ConfigSystem.Tools
{
    /// <summary>
    /// Controlador de cámara espejo que imita el movimiento de la MainCamera
    /// reflejada con respecto a un plano espejo rectangular fijo.
    /// Usa transformaciones locales para un reflejo más simple y preciso.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public class MirrorCameraController : MonoBehaviour
    {
        #region Mirror Settings
        [Header("Mirror Configuration")]
        [SerializeField]
        private Transform mirrorPlane;

        [SerializeField]
        private RenderTexture mirrorRenderTexture;
        #endregion

        #region Private Fields
        private Camera m_MainCamera;
        private Camera m_MirrorCamera;
        #endregion

        #region Unity Lifecycle
        private void Awake()
        {
            InitializeComponents();
        }

        private void Start()
        {
            SetupMirrorCamera();
        }

        private void LateUpdate()
        {
            UpdateMirrorCamera();
        }
        #endregion

        #region Initialization
        private void InitializeComponents()
        {
            // Obtener la cámara espejo (este componente)
            m_MirrorCamera = GetComponent<Camera>();
            if (m_MirrorCamera == null)
            {
                Debug.LogError($"[MirrorCameraController] No se encontró componente Camera en {gameObject.name}");
                enabled = false;
                return;
            }

            // Detectar MainCamera automáticamente
            m_MainCamera = Camera.main;
            if (m_MainCamera == null)
            {
                m_MainCamera = FindObjectOfType<Camera>();
            }

            if (m_MainCamera == null)
            {
                Debug.LogError("[MirrorCameraController] No se encontró MainCamera en la escena");
                enabled = false;
                return;
            }

            // Validar plano del espejo
            if (mirrorPlane == null)
            {
                Debug.LogError("[MirrorCameraController] No se ha asignado el plano del espejo");
                enabled = false;
                return;
            }

            Debug.Log($"[MirrorCameraController] Inicializado - MainCamera: {m_MainCamera.name}, Mirror: {mirrorPlane.name}");
        }

        private void SetupMirrorCamera()
        {
            // Configurar RenderTexture si está asignado
            if (mirrorRenderTexture != null)
            {
                m_MirrorCamera.targetTexture = mirrorRenderTexture;
            }

            // Copiar configuración básica de la MainCamera
            m_MirrorCamera.fieldOfView = m_MainCamera.fieldOfView;
            m_MirrorCamera.nearClipPlane = m_MainCamera.nearClipPlane;
            m_MirrorCamera.farClipPlane = m_MainCamera.farClipPlane;
            m_MirrorCamera.aspect = m_MainCamera.aspect;
        }
        #endregion

        #region Mirror Logic
        private void UpdateMirrorCamera()
        {
            if (m_MainCamera == null || mirrorPlane == null)
                return;

            // Convertir posición de la MainCamera a espacio local del espejo
            Vector3 localMainCamera = mirrorPlane.InverseTransformPoint(m_MainCamera.transform.position);

            // Reflejar la posición invirtiendo la coordenada Z local
            Vector3 reflectedLocalPosition = new Vector3(localMainCamera.x, localMainCamera.y, -localMainCamera.z);

            // Convertir de vuelta a espacio mundial
            transform.position = mirrorPlane.TransformPoint(reflectedLocalPosition);

            // Crear punto de mira reflejado para orientar la cámara
            Vector3 lookAtMirror = mirrorPlane.TransformPoint(new Vector3(-localMainCamera.x, localMainCamera.y, localMainCamera.z));

            // Orientar la cámara espejo hacia el punto reflejado
            transform.LookAt(lookAtMirror);

            // Sincronizar propiedades de cámara que pueden cambiar
            m_MirrorCamera.fieldOfView = m_MainCamera.fieldOfView;
        }
        #endregion

        #region Public Methods
        /// <summary>
        /// Establece un nuevo plano espejo
        /// </summary>
        /// <param name="newMirrorPlane">Transform del nuevo plano espejo</param>
        public void SetMirrorPlane(Transform newMirrorPlane)
        {
            mirrorPlane = newMirrorPlane;
            if (mirrorPlane != null)
            {
                Debug.Log($"[MirrorCameraController] Nuevo plano espejo asignado: {mirrorPlane.name}");
            }
        }

        /// <summary>
        /// Establece un nuevo RenderTexture para el espejo
        /// </summary>
        /// <param name="newRenderTexture">RenderTexture a asignar</param>
        public void SetRenderTexture(RenderTexture newRenderTexture)
        {
            mirrorRenderTexture = newRenderTexture;
            if (m_MirrorCamera != null)
            {
                m_MirrorCamera.targetTexture = mirrorRenderTexture;
            }
        }

        /// <summary>
        /// Obtiene la cámara principal que está siendo reflejada
        /// </summary>
        public Camera GetMainCamera()
        {
            return m_MainCamera;
        }

        /// <summary>
        /// Obtiene la cámara espejo
        /// </summary>
        public Camera GetMirrorCamera()
        {
            return m_MirrorCamera;
        }
        #endregion

        #region Context Menu (Editor Only)
#if UNITY_EDITOR
        [ContextMenu("Debug Mirror Info")]
        private void DebugMirrorInfo()
        {
            Debug.Log($"[MirrorCameraController] MainCamera: {(m_MainCamera != null ? m_MainCamera.name : "null")}");
            Debug.Log($"[MirrorCameraController] Mirror Plane: {(mirrorPlane != null ? mirrorPlane.name : "null")}");
            Debug.Log($"[MirrorCameraController] RenderTexture: {(mirrorRenderTexture != null ? mirrorRenderTexture.name : "null")}");
            if (mirrorPlane != null && m_MainCamera != null)
            {
                Vector3 localPos = mirrorPlane.InverseTransformPoint(m_MainCamera.transform.position);
                Debug.Log($"[MirrorCameraController] MainCamera Local Position: {localPos}");
            }
        }

        [ContextMenu("Force Update Mirror")]
        private void DebugForceUpdate()
        {
            if (Application.isPlaying)
            {
                UpdateMirrorCamera();
                Debug.Log("[MirrorCameraController] Actualización forzada del espejo");
            }
            else
            {
                Debug.LogWarning("[MirrorCameraController] La actualización forzada solo funciona en Play Mode");
            }
        }
#endif
        #endregion
    }
}
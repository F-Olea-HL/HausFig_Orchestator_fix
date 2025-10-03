using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;

#if UNITY_EDITOR
using UnityEditor;
#endif

#if UNITY_STANDALONE_WIN
using System.Windows.Forms;
#endif

namespace HausFig.ConfigSystem.Tools
{
    /// <summary>
    /// Sistema de captura de pantalla en alta calidad con ocultación temporal de objetos.
    /// Permite hacer capturas en 4K real sin reescalado y guardar con diálogo nativo.
    /// Incluye soporte para WebGL con descarga directa al navegador.
    /// </summary>
    public class HighQualityScreenCapture : MonoBehaviour
    {
        #region Constants
        private const int c_4K_Width = 3840;
        private const int c_4K_Height = 2160;
        private const string c_DefaultFileName = "HausFig_Capture";
        #endregion

        #region WebGL External Functions
#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")]
        private static extern void DownloadFile(byte[] array, int byteLength, string fileName);
#endif
        #endregion

        #region Capture Settings
        [Header("Capture Settings")]
        [SerializeField]
        private KeyCode captureKey = KeyCode.F12;

        [SerializeField]
        private KeyCode toggleUIKey = KeyCode.H;

        [SerializeField]
        private Camera targetCamera;

        [SerializeField, Range(1, 8)]
        private int resolutionMultiplier = 4;

        [SerializeField]
        private bool use4KResolution = true;

        [Space(5)]
        [Header("Color Settings")]
        [SerializeField]
        private bool preserveHDR = false;

        [SerializeField]
        private bool useLinearColorSpace = false;

        [SerializeField]
        private bool exactScreenCapture = true;
        #endregion

        #region Object Management
        [Header("Objects to Hide During Capture")]
        [SerializeField]
        private List<GameObject> objectsToHide = new List<GameObject>();

        [SerializeField]
        private bool hideObjectsOnCapture = true;
        #endregion

        #region Private Fields
        private List<bool> m_OriginalStates = new List<bool>();
        private bool m_IsCapturing = false;
        private Camera m_CameraComponent;
        private string m_LastSavedPath = "";
        #endregion

        #region Events
        public System.Action<string> OnCaptureStarted;
        public System.Action<string> OnCaptureCompleted;
        public System.Action<string> OnCaptureError;
        #endregion

        #region Notifications

        [SerializeField] private GameObject notificationPanel;

        #endregion

        #region Unity Lifecycle
        private void Awake()
        {
            InitializeCamera();
            InitializeOriginalStates();
        }

        private void Update()
        {
            HandleCaptureInput();
        }
        #endregion

        #region Initialization
        private void InitializeCamera()
        {
            if (targetCamera == null)
            {
                targetCamera = Camera.main;
                if (targetCamera == null)
                {
                    targetCamera = FindObjectOfType<Camera>();
                }
            }

            m_CameraComponent = targetCamera;

            if (m_CameraComponent == null)
            {
                Debug.LogError("[HighQualityScreenCapture] No se encontró ninguna cámara válida.");
                enabled = false;
            }
        }

        private void InitializeOriginalStates()
        {
            m_OriginalStates.Clear();
            foreach (var obj in objectsToHide)
            {
                m_OriginalStates.Add(obj != null ? obj.activeInHierarchy : false);
            }
        }
        #endregion

        #region Input Handling
        private void HandleCaptureInput()
        {
            if (Input.GetKeyDown(captureKey) && !m_IsCapturing)
            {
                StartCapture();
            }

            if (Input.GetKeyDown(toggleUIKey))
            {
                ToggleObjects();
            }
        }
        #endregion

        #region Public Methods
        /// <summary>
        /// Verifica si la descarga de archivos está disponible en la plataforma actual.
        /// </summary>
        /// <returns>True si se puede descargar/guardar archivos, false en caso contrario</returns>
        public bool IsDownloadSupported()
        {
#if UNITY_EDITOR
            return true;
#elif UNITY_WEBGL
            return true; // WebGL siempre soporta descarga
#elif UNITY_STANDALONE_WIN
            return true;
#else
            return true; // Otras plataformas usan persistent data path
#endif
        }

        /// <summary>
        /// Inicia el proceso de captura de pantalla en alta calidad.
        /// Esta función puede ser llamada desde botones de UI o otros scripts.
        /// </summary>
        public void StartCapture()
        {
            if (m_IsCapturing)
            {
                Debug.LogWarning("[HighQualityScreenCapture] Ya hay una captura en proceso.");
                return;
            }

            if (m_CameraComponent == null)
            {
                OnCaptureError?.Invoke("No hay cámara asignada para la captura.");
                Debug.LogError("[HighQualityScreenCapture] No hay cámara asignada para la captura.");
                return;
            }

            if (!IsDownloadSupported())
            {
                OnCaptureError?.Invoke("La descarga de archivos no está soportada en esta plataforma.");
                Debug.LogError("[HighQualityScreenCapture] La descarga de archivos no está soportada en esta plataforma.");
                return;
            }

            StartCoroutine(CaptureProcess());
        }

        /// <summary>
        /// Activa o desactiva manualmente todos los objetos de la lista.
        /// </summary>
        /// <param name="active">True para activar, false para desactivar</param>
        public void SetObjectsActive(bool active)
        {
            for (int i = 0; i < objectsToHide.Count; i++)
            {
                if (objectsToHide[i] != null)
                {
                    objectsToHide[i].SetActive(active);
                }
            }

            Debug.Log($"[HighQualityScreenCapture] Objetos {(active ? "activados" : "desactivados")} manualmente.");
        }

        /// <summary>
        /// Activa todos los objetos de la lista.
        /// </summary>
        public void ShowObjects()
        {
            SetObjectsActive(true);
        }

        /// <summary>
        /// Desactiva todos los objetos de la lista.
        /// </summary>
        public void HideObjects()
        {
            SetObjectsActive(false);
        }

        /// <summary>
        /// Restaura los objetos a su estado original antes de la captura.
        /// </summary>
        public void RestoreOriginalStates()
        {
            for (int i = 0; i < objectsToHide.Count && i < m_OriginalStates.Count; i++)
            {
                if (objectsToHide[i] != null)
                {
                    objectsToHide[i].SetActive(m_OriginalStates[i]);
                }
            }

            Debug.Log("[HighQualityScreenCapture] Estados originales restaurados.");
        }

        /// <summary>
        /// Hace toggle (cambia el estado) de todos los objetos de la lista.
        /// Si están activos los desactiva, si están inactivos los activa.
        /// </summary>
        public void ToggleObjects()
        {
            if (objectsToHide.Count == 0)
            {
                Debug.LogWarning("[HighQualityScreenCapture] No hay objetos en la lista para hacer toggle.");
                return;
            }

            // Determinar el estado basándose en el primer objeto válido
            bool targetState = false;
            for (int i = 0; i < objectsToHide.Count; i++)
            {
                if (objectsToHide[i] != null)
                {
                    targetState = !objectsToHide[i].activeInHierarchy;
                    break;
                }
            }

            // Aplicar el estado a todos los objetos
            SetObjectsActive(targetState);

            Debug.Log($"[HighQualityScreenCapture] Toggle UI - Objetos {(targetState ? "activados" : "desactivados")}.");
        }
        #endregion

        #region Capture Process
        private IEnumerator CaptureProcess()
        {
            m_IsCapturing = true;
            OnCaptureStarted?.Invoke("Iniciando captura...");

            // 1. Guardar estados originales y ocultar objetos si está habilitado
            if (hideObjectsOnCapture)
            {
                InitializeOriginalStates();
                SetObjectsActive(false);
            }

            // 2. Esperar un frame para que se apliquen los cambios
            yield return new WaitForEndOfFrame();

            // 3. Determinar resolución de captura
            int captureWidth, captureHeight;
            GetCaptureResolution(out captureWidth, out captureHeight);

            // 4. Realizar la captura
            Texture2D screenshot = null;
            bool captureSuccessful = false;

            try
            {
                screenshot = CaptureScreenshot(captureWidth, captureHeight);
                captureSuccessful = screenshot != null;
            }
            catch (System.Exception e)
            {
                OnCaptureError?.Invoke($"Error durante la captura: {e.Message}");
                Debug.LogError($"[HighQualityScreenCapture] Error durante la captura: {e.Message}");
                captureSuccessful = false;
            }

            if (captureSuccessful && screenshot != null)
            {
                // 5. Esperar un frame adicional antes del diálogo
                yield return null;

                // 6. Mostrar diálogo de guardado
                yield return StartCoroutine(SaveScreenshotWithDialogCoroutine(screenshot));

                if (!string.IsNullOrEmpty(m_LastSavedPath))
                {
                    OnCaptureCompleted?.Invoke($"Captura guardada en: {m_LastSavedPath}");
                    Debug.Log($"[HighQualityScreenCapture] Captura guardada exitosamente: {m_LastSavedPath}");
                }
                else
                {
                    OnCaptureError?.Invoke("Captura cancelada por el usuario.");
                    Debug.Log("[HighQualityScreenCapture] Captura cancelada por el usuario.");
                }

                // Limpiar memoria
                DestroyImmediate(screenshot);
            }
            else
            {
                OnCaptureError?.Invoke("Error al crear la captura de pantalla.");
                Debug.LogError("[HighQualityScreenCapture] Error al crear la captura de pantalla.");
            }

            // 7. Restaurar estados originales
            if (hideObjectsOnCapture)
            {
                RestoreOriginalStates();
            }

            if (notificationPanel != null)
            {
                notificationPanel.SetActive(true);
            }

            m_IsCapturing = false;
        }

        private void GetCaptureResolution(out int width, out int height)
        {
            if (use4KResolution)
            {
                width = c_4K_Width;
                height = c_4K_Height;
            }
            else
            {
                width = Screen.width * resolutionMultiplier;
                height = Screen.height * resolutionMultiplier;
            }

            Debug.Log($"[HighQualityScreenCapture] Resolución de captura: {width}x{height}");
            Debug.Log($"[HighQualityScreenCapture] Color Space: {(QualitySettings.activeColorSpace == ColorSpace.Linear ? "Linear" : "Gamma")}");
            Debug.Log($"[HighQualityScreenCapture] HDR habilitado: {m_CameraComponent.allowHDR}");
        }

        private Texture2D CaptureScreenshot(int width, int height)
        {
            if (exactScreenCapture)
            {
                // Capturar exactamente lo que se ve en pantalla
                return CaptureScreenDirect();
            }
            else
            {
                // Usar renderizado de cámara (puede alterar colores)
                return CaptureWithCamera(width, height);
            }
        }

        private Texture2D CaptureScreenDirect()
        {
            // Esperar al final del frame para capturar exactamente lo que se ve
            Texture2D screenshot = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false);
            screenshot.ReadPixels(new Rect(0, 0, Screen.width, Screen.height), 0, 0);
            screenshot.Apply();

            // Si necesitamos 4K, reescalar manteniendo la calidad visual
            if (use4KResolution)
            {
                return ResizeTexture(screenshot, c_4K_Width, c_4K_Height);
            }

            return screenshot;
        }

        private Texture2D CaptureWithCamera(int width, int height)
        {
            // Guardar configuración original
            RenderTexture originalTargetTexture = m_CameraComponent.targetTexture;

            // Crear RenderTexture que coincida exactamente con la configuración actual
            RenderTexture renderTexture = new RenderTexture(width, height, 24);

            // Copiar EXACTAMENTE la configuración de la cámara actual
            renderTexture.antiAliasing = QualitySettings.antiAliasing > 0 ? QualitySettings.antiAliasing : 1;

            try
            {
                // NO cambiar configuraciones de la cámara, usar tal como está
                m_CameraComponent.targetTexture = renderTexture;

                // Renderizar con la configuración actual
                m_CameraComponent.Render();

                // Activar RenderTexture para lectura
                RenderTexture.active = renderTexture;

                // Crear Texture2D manteniendo el color space del proyecto
                Texture2D screenshot = new Texture2D(width, height, TextureFormat.RGB24, false);
                screenshot.ReadPixels(new Rect(0, 0, width, height), 0, 0);
                screenshot.Apply();

                return screenshot;
            }
            finally
            {
                // Restaurar configuración original
                m_CameraComponent.targetTexture = originalTargetTexture;
                RenderTexture.active = null;
                DestroyImmediate(renderTexture);
            }
        }

        private Texture2D ResizeTexture(Texture2D source, int newWidth, int newHeight)
        {
            // Crear RenderTexture temporal para reescalar
            RenderTexture rt = RenderTexture.GetTemporary(newWidth, newHeight);

            // Usar filtro bilinear para mejor calidad
            rt.filterMode = FilterMode.Bilinear;

            RenderTexture.active = rt;
            Graphics.Blit(source, rt);

            // Crear nueva textura con el tamaño requerido
            Texture2D result = new Texture2D(newWidth, newHeight, TextureFormat.RGB24, false);
            result.ReadPixels(new Rect(0, 0, newWidth, newHeight), 0, 0);
            result.Apply();

            // Limpiar
            RenderTexture.active = null;
            RenderTexture.ReleaseTemporary(rt);
            DestroyImmediate(source);

            return result;
        }

        private string SaveScreenshotWithDialog(Texture2D screenshot)
        {
            byte[] bytes = screenshot.EncodeToPNG();

#if UNITY_EDITOR
            // En editor, usar diálogo de Unity con manejo de errores
            try
            {
                string path = EditorUtility.SaveFilePanel(
                    "Guardar Captura de Pantalla",
                    System.Environment.GetFolderPath(System.Environment.SpecialFolder.Desktop),
                    $"{c_DefaultFileName}_{System.DateTime.Now:yyyyMMdd_HHmmss}.png",
                    "png"
                );

                if (!string.IsNullOrEmpty(path))
                {
                    File.WriteAllBytes(path, bytes);
                    return path;
                }
            }
            catch (System.Exception e)
            {
                Debug.LogError($"[HighQualityScreenCapture] Error al mostrar diálogo de guardado: {e.Message}");
                
                // Fallback: guardar automáticamente en desktop
                string fallbackPath = Path.Combine(
                    System.Environment.GetFolderPath(System.Environment.SpecialFolder.Desktop),
                    $"{c_DefaultFileName}_{System.DateTime.Now:yyyyMMdd_HHmmss}.png"
                );
                File.WriteAllBytes(fallbackPath, bytes);
                Debug.Log($"[HighQualityScreenCapture] Guardado automáticamente en: {fallbackPath}");
                return fallbackPath;
            }
#elif UNITY_WEBGL
            // En WebGL, usar descarga directa al navegador
            try
            {
                string fileName = $"{c_DefaultFileName}_{System.DateTime.Now:yyyyMMdd_HHmmss}.png";
                DownloadFile(bytes, bytes.Length, fileName);
                Debug.Log($"[HighQualityScreenCapture] Descarga iniciada en WebGL: {fileName}");
                return $"Downloads/{fileName}"; // Retornar path indicativo para WebGL
            }
            catch (System.Exception e)
            {
                Debug.LogError($"[HighQualityScreenCapture] Error al descargar archivo en WebGL: {e.Message}");
                return null;
            }
#elif UNITY_STANDALONE_WIN
            // En Windows build, usar diálogo nativo
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "PNG files (*.png)|*.png|All files (*.*)|*.*";
                saveFileDialog.FilterIndex = 1;
                saveFileDialog.RestoreDirectory = true;
                saveFileDialog.FileName = $"{c_DefaultFileName}_{System.DateTime.Now:yyyyMMdd_HHmmss}.png";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    File.WriteAllBytes(saveFileDialog.FileName, bytes);
                    return saveFileDialog.FileName;
                }
            }
#else
            // Para otras plataformas, guardar en persistent data path
            string fileName = $"{c_DefaultFileName}_{System.DateTime.Now:yyyyMMdd_HHmmss}.png";
            string path = Path.Combine(Application.persistentDataPath, fileName);
            File.WriteAllBytes(path, bytes);
            Debug.Log($"[HighQualityScreenCapture] Guardado automáticamente en: {path}");
            return path;
#endif

            return null;
        }

        private IEnumerator SaveScreenshotWithDialogCoroutine(Texture2D screenshot)
        {
            m_LastSavedPath = "";

            // Esperar un frame para asegurar que Unity termine cualquier operación de UI
            yield return new WaitForEndOfFrame();

            // Esperar un frame adicional por seguridad
            yield return null;

            // Intentar abrir el diálogo
            m_LastSavedPath = SaveScreenshotWithDialog(screenshot);
        }
        #endregion

        #region Context Menu (Editor Only)
#if UNITY_EDITOR
        [ContextMenu("Test Capture")]
        private void DebugTestCapture()
        {
            StartCapture();
        }

        [ContextMenu("Hide Objects")]
        private void DebugHideObjects()
        {
            HideObjects();
        }

        [ContextMenu("Show Objects")]
        private void DebugShowObjects()
        {
            ShowObjects();
        }

        [ContextMenu("Restore Original States")]
        private void DebugRestoreStates()
        {
            RestoreOriginalStates();
        }

        [ContextMenu("Check Download Support")]
        private void DebugCheckDownloadSupport()
        {
            bool supported = IsDownloadSupported();
            Debug.Log($"[HighQualityScreenCapture] Soporte de descarga: {supported}");
            Debug.Log($"[HighQualityScreenCapture] Plataforma actual: {Application.platform}");
        }
#endif
        #endregion


    }
}
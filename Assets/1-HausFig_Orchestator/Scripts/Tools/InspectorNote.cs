using UnityEngine;

namespace HausFig.ConfigSystem.Tools
{
    /// <summary>
    /// Componente para agregar notas de texto en el inspector de Unity
    /// Útil para documentar GameObjects y dejar recordatorios para el equipo
    /// </summary>
    public class InspectorNote : MonoBehaviour
    {
        [Header("📝 Nota del Inspector")]
        [TextArea(3, 10)]
        [SerializeField] private string noteText = "Escribe aquí tu nota...";

        [Header("⚙️ Configuración")]
        [SerializeField] private bool showInPlayMode = false;

        private const string c_DefaultNoteText = "Escribe aquí tu nota...";

#if UNITY_EDITOR
        /// <summary>
        /// Inicializa el componente con valores por defecto
        /// </summary>
        private void Reset()
        {
            noteText = c_DefaultNoteText;
            showInPlayMode = false;
        }
        
        [ContextMenu("🔄 Resetear Nota")]
        private void ResetNote()
        {
            noteText = c_DefaultNoteText;
        }
        
        [ContextMenu("📋 Copiar Nota al Clipboard")]
        private void CopyNoteToClipboard()
        {
            if (!string.IsNullOrEmpty(noteText))
            {
                UnityEditor.EditorGUIUtility.systemCopyBuffer = noteText;
                Debug.Log("Nota copiada al clipboard");
            }
        }
        
        [ContextMenu("📝 Debug Info")]
        private void DebugInfo()
        {
            Debug.Log($"InspectorNote en '{gameObject.name}': {noteText}");
        }
#endif

        /// <summary>
        /// Obtiene el texto de la nota
        /// </summary>
        public string GetNoteText()
        {
            return noteText;
        }

        /// <summary>
        /// Establece el texto de la nota
        /// </summary>
        /// <param name="newText">Nuevo texto para la nota</param>
        public void SetNoteText(string newText)
        {
            noteText = newText;
        }

        /// <summary>
        /// Verifica si la nota debe mostrarse en modo Play
        /// </summary>
        public bool ShouldShowInPlayMode()
        {
            return showInPlayMode;
        }

        // Solo ejecutar en modo Play si está habilitado
        private void Start()
        {
            if (showInPlayMode && Application.isPlaying)
            {
                Debug.Log($"📝 Nota en '{gameObject.name}': {noteText}");
            }
        }
    }
}
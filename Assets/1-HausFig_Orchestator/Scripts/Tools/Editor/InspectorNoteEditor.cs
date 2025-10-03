#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;

namespace HausFig.ConfigSystem.Tools.Editor
{
    /// <summary>
    /// Editor personalizado para el componente InspectorNote
    /// Mejora la visualización y usabilidad en el inspector
    /// </summary>
    [CustomEditor(typeof(InspectorNote))]
    public class InspectorNoteEditor : UnityEditor.Editor
    {
        private SerializedProperty m_NoteTextProperty;
        private SerializedProperty m_ShowInPlayModeProperty;
        
        private GUIStyle m_NoteStyle;
        private GUIStyle m_HeaderStyle;
        private Vector2 m_ScrollPosition;
        
        private void OnEnable()
        {
            m_NoteTextProperty = serializedObject.FindProperty("noteText");
            m_ShowInPlayModeProperty = serializedObject.FindProperty("showInPlayMode");
        }
        
        public override void OnInspectorGUI()
        {
            InitializeStyles();
            
            serializedObject.Update();
            
            // Header personalizado
            DrawCustomHeader();
            
            EditorGUILayout.Space(5);
            
            // Campo de texto con estilo personalizado
            DrawNoteField();
            
            EditorGUILayout.Space(10);
            
            // Configuración
            DrawConfigurationSection();
            
            EditorGUILayout.Space(10);
            
            // Botones de utilidad
            DrawUtilityButtons();
            
            serializedObject.ApplyModifiedProperties();
        }
        
        private void InitializeStyles()
        {
            if (m_NoteStyle == null)
            {
                m_NoteStyle = new GUIStyle(EditorStyles.textArea)
                {
                    wordWrap = true,
                    fontSize = 12,
                    padding = new RectOffset(8, 8, 8, 8)
                };
            }
            
            if (m_HeaderStyle == null)
            {
                m_HeaderStyle = new GUIStyle(EditorStyles.boldLabel)
                {
                    fontSize = 14,
                    alignment = TextAnchor.MiddleCenter
                };
            }
        }
        
        private void DrawCustomHeader()
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            
            GUILayout.Label("📝 Nota del Inspector", m_HeaderStyle);
            
            EditorGUILayout.EndVertical();
        }
        
        private void DrawNoteField()
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            
            GUILayout.Label("Contenido de la Nota:", EditorStyles.boldLabel);
            
            // Calcular altura basada en contenido
            float lineHeight = 16f; // Altura fija por línea
            int lineCount = m_NoteTextProperty.stringValue.Split('\n').Length;
            float contentHeight = Mathf.Max(lineCount * lineHeight + 20f, 100f); // Altura mínima de 100 + padding
            
            // Scroll view con altura adaptativa
            m_ScrollPosition = EditorGUILayout.BeginScrollView(m_ScrollPosition, GUILayout.Height(contentHeight));
            
            EditorGUI.BeginChangeCheck();
            string newText = EditorGUILayout.TextArea(m_NoteTextProperty.stringValue, m_NoteStyle);
            
            if (EditorGUI.EndChangeCheck())
            {
                m_NoteTextProperty.stringValue = newText;
            }
            
            EditorGUILayout.EndScrollView();
            
            // Contador de caracteres
            GUILayout.Label($"Caracteres: {m_NoteTextProperty.stringValue.Length}", EditorStyles.miniLabel);
            
            EditorGUILayout.EndVertical();
        }
        
        private void DrawConfigurationSection()
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            
            GUILayout.Label("⚙️ Configuración", EditorStyles.boldLabel);
            
            EditorGUILayout.PropertyField(m_ShowInPlayModeProperty, 
                new GUIContent("Mostrar en Play Mode", "Si está activo, la nota se imprimirá en consola al iniciar el juego"));
            
            EditorGUILayout.EndVertical();
        }
        
        private void DrawUtilityButtons()
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            
            GUILayout.Label("🛠️ Herramientas", EditorStyles.boldLabel);
            
            EditorGUILayout.BeginHorizontal();
            
            if (GUILayout.Button("📋 Copiar al Clipboard"))
            {
                if (!string.IsNullOrEmpty(m_NoteTextProperty.stringValue))
                {
                    EditorGUIUtility.systemCopyBuffer = m_NoteTextProperty.stringValue;
                    Debug.Log("📋 Nota copiada al clipboard");
                }
                else
                {
                    Debug.LogWarning("⚠️ No hay texto para copiar");
                }
            }
            
            if (GUILayout.Button("🔄 Limpiar Nota"))
            {
                if (EditorUtility.DisplayDialog("Confirmar", "¿Estás seguro de que quieres limpiar la nota?", "Sí", "Cancelar"))
                {
                    m_NoteTextProperty.stringValue = "Escribe aquí tu nota...";
                }
            }
            
            EditorGUILayout.EndHorizontal();
            
            EditorGUILayout.BeginHorizontal();
            
            if (GUILayout.Button("📝 Agregar Timestamp"))
            {
                string timestamp = System.DateTime.Now.ToString("[dd/MM/yyyy HH:mm] ");
                m_NoteTextProperty.stringValue = timestamp + m_NoteTextProperty.stringValue;
            }
            
            if (GUILayout.Button("🔍 Debug Info"))
            {
                InspectorNote note = (InspectorNote)target;
                Debug.Log($"📝 InspectorNote en '{note.gameObject.name}':\n{note.GetNoteText()}");
            }
            
            EditorGUILayout.EndHorizontal();
            
            EditorGUILayout.EndVertical();
        }
    }
}
#endif
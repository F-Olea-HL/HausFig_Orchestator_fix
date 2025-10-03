#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;

namespace HausFig.ConfigSystem.Tools.Editor {
    /// <summary>
    /// Elementos de menú para crear y gestionar InspectorNotes rápidamente
    /// </summary>
    public static class InspectorNoteMenuItems {
        private const string c_MenuPath = "HausLook/Tools/Inspector Notes/";

        [MenuItem(c_MenuPath + "Agregar Nota al GameObject Seleccionado", false, 1)]
        public static void AddNoteToSelected() {
            GameObject selectedObject = Selection.activeGameObject;

            if (selectedObject == null) {
                EditorUtility.DisplayDialog("Error", "Por favor selecciona un GameObject primero", "OK");
                return;
            }

            // Verificar si ya tiene el componente
            InspectorNote existingNote = selectedObject.GetComponent<InspectorNote>();
            if (existingNote != null) {
                EditorUtility.DisplayDialog("Información", "Este GameObject ya tiene una nota. Puedes editarla en el inspector.", "OK");
                Selection.activeObject = existingNote;
                return;
            }

            // Agregar el componente
            InspectorNote newNote = selectedObject.AddComponent<InspectorNote>();
            newNote.SetNoteText($"Nota agregada el {System.DateTime.Now:dd/MM/yyyy HH:mm}");

            // Registrar para Undo
            Undo.RegisterCreatedObjectUndo(newNote, "Agregar Inspector Note");

            Debug.Log($"📝 Nota agregada a '{selectedObject.name}'");
        }

        [MenuItem(c_MenuPath + "Agregar Nota al GameObject Seleccionado", true)]
        public static bool ValidateAddNoteToSelected() {
            return Selection.activeGameObject != null;
        }

        [MenuItem(c_MenuPath + "Crear GameObject con Nota", false, 2)]
        public static void CreateGameObjectWithNote() {
            // Crear un nuevo GameObject
            GameObject newObject = new GameObject("Nota");

            // Agregar el componente InspectorNote
            InspectorNote note = newObject.AddComponent<InspectorNote>();
            note.SetNoteText("Nueva nota creada");

            // Posicionar en la vista de escena si hay una cámara de escena
            if (SceneView.lastActiveSceneView != null) {
                newObject.transform.position = SceneView.lastActiveSceneView.pivot;
            }

            // Seleccionar el nuevo objeto
            Selection.activeGameObject = newObject;

            // Registrar para Undo
            Undo.RegisterCreatedObjectUndo(newObject, "Crear GameObject con Nota");

            Debug.Log("📝 Nuevo GameObject con nota creado");
        }

        [MenuItem(c_MenuPath + "Encontrar Todas las Notas en la Escena", false, 11)]
        public static void FindAllNotesInScene() {
            InspectorNote[] allNotes = Object.FindObjectsOfType<InspectorNote>();

            if (allNotes.Length == 0) {
                EditorUtility.DisplayDialog("Información", "No se encontraron notas en la escena actual", "OK");
                return;
            }

            Debug.Log($"📝 Encontradas {allNotes.Length} notas en la escena:");

            for (int i = 0; i < allNotes.Length; i++) {
                InspectorNote note = allNotes[i];
                string preview = note.GetNoteText();

                // Limitar la preview a 50 caracteres
                if (preview.Length > 50) {
                    preview = preview.Substring(0, 50) + "...";
                }

                Debug.Log($"  {i + 1}. '{note.gameObject.name}': {preview}");
            }

            // Seleccionar todas las notas
            Selection.objects = System.Array.ConvertAll(allNotes, note => note.gameObject);
        }

        [MenuItem(c_MenuPath + "Exportar Todas las Notas a Archivo", false, 12)]
        public static void ExportAllNotesToFile() {
            InspectorNote[] allNotes = Object.FindObjectsOfType<InspectorNote>();

            if (allNotes.Length == 0) {
                EditorUtility.DisplayDialog("Información", "No se encontraron notas en la escena actual", "OK");
                return;
            }

            string path = EditorUtility.SaveFilePanel("Exportar Notas", "", "Notas_Escena", "txt");

            if (string.IsNullOrEmpty(path))
                return;

            try {
                using (System.IO.StreamWriter writer = new System.IO.StreamWriter(path)) {
                    writer.WriteLine($"NOTAS DE LA ESCENA: {UnityEngine.SceneManagement.SceneManager.GetActiveScene().name}");
                    writer.WriteLine($"Exportado el: {System.DateTime.Now:dd/MM/yyyy HH:mm:ss}");
                    writer.WriteLine(new string('=', 50));
                    writer.WriteLine();

                    for (int i = 0; i < allNotes.Length; i++) {
                        InspectorNote note = allNotes[i];
                        writer.WriteLine($"NOTA {i + 1}: {note.gameObject.name}");
                        writer.WriteLine($"Objeto: {GetGameObjectPath(note.gameObject)}");
                        writer.WriteLine($"Contenido:");
                        writer.WriteLine(note.GetNoteText());
                        writer.WriteLine();
                        writer.WriteLine(new string('-', 30));
                        writer.WriteLine();
                    }
                }

                Debug.Log($"📝 {allNotes.Length} notas exportadas a: {path}");
                EditorUtility.DisplayDialog("Éxito", $"Notas exportadas correctamente a:\n{path}", "OK");
            }
            catch (System.Exception e) {
                Debug.LogError($"Error al exportar notas: {e.Message}");
                EditorUtility.DisplayDialog("Error", $"No se pudieron exportar las notas:\n{e.Message}", "OK");
            }
        }

        /// <summary>
        /// Obtiene la ruta completa de un GameObject en la jerarquía
        /// </summary>
        private static string GetGameObjectPath(GameObject obj) {
            string path = obj.name;
            Transform parent = obj.transform.parent;

            while (parent != null) {
                path = parent.name + "/" + path;
                parent = parent.parent;
            }

            return path;
        }
    }
}
#endif
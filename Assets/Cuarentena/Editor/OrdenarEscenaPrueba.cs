using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Cuarentena.EditorTools
{
    /// <summary>Coloca los objetos de la escena de prueba en su sitio desde el menú Cuarentena.</summary>
    public static class OrdenarEscenaPrueba
    {
        private const string NombreEscena = "Prueba";
        private const string NombreAccion = "Ordenar escena de prueba";

        [MenuItem("Cuarentena/Ordenar escena de prueba")]
        private static void Ordenar()
        {
            Scene escena = SceneManager.GetActiveScene();

            // Lo que se cambia en modo Play se pierde al salir, y otra escena no se debe tocar.
            if (EditorApplication.isPlaying || escena.name != NombreEscena)
            {
                Debug.LogWarning($"Abre la escena '{NombreEscena}' y sal del modo Play antes de ordenarla.");
                return;
            }

            // Un grupo propio hace que un solo Ctrl+Z deshaga todo.
            Undo.IncrementCurrentGroup();
            Undo.SetCurrentGroupName(NombreAccion);

            //              nombre      posición                  rotación                escala
            Colocar(escena, "Plane",    new Vector3(0, 0, 0),     new Vector3(0, 0, 0),   new Vector3(5, 1, 5));
            Colocar(escena, "Jugador",  new Vector3(0, 1, 0),     new Vector3(0, 0, 0),   new Vector3(1, 1, 1));
            Colocar(escena, "Cube",     new Vector3(0, 1, 6),     new Vector3(0, 0, 0),   new Vector3(12, 2, 0.5f));
            Colocar(escena, "Cube (1)", new Vector3(6, 1, 0),     new Vector3(0, 90, 0),  new Vector3(12, 2, 0.5f));
            Colocar(escena, "Cube (2)", new Vector3(-6, 1, 0),    new Vector3(0, 90, 0),  new Vector3(12, 2, 0.5f));
            Colocar(escena, "Cube (3)", new Vector3(3, 1, -6),    new Vector3(0, 0, 0),   new Vector3(6, 2, 0.5f));

            RevisarJugador(escena);

            EditorSceneManager.MarkSceneDirty(escena);
            Debug.Log("Escena de prueba ordenada. Guárdala con Ctrl+S.");
        }

        private static void Colocar(Scene escena, string nombre, Vector3 posicion, Vector3 rotacion, Vector3 escala)
        {
            GameObject objeto = Buscar(escena, nombre);
            if (objeto == null)
            {
                Debug.LogWarning($"No encuentro '{nombre}' en la escena. Sigo con los demás.");
                return;
            }

            Transform t = objeto.transform;
            Undo.RecordObject(t, NombreAccion);
            t.position = posicion;
            t.eulerAngles = rotacion;
            t.localScale = escala;
        }

        private static void RevisarJugador(Scene escena)
        {
            GameObject jugador = Buscar(escena, "Jugador");
            if (jugador == null)
            {
                return; // Colocar ya avisó de que falta.
            }

            if (!jugador.TryGetComponent(out CharacterController _))
            {
                Debug.LogWarning("El Jugador no tiene CharacterController. Agrégalo con Add Component.", jugador);
            }

            if (jugador.TryGetComponent(out CapsuleCollider capsula))
            {
                Undo.DestroyObjectImmediate(capsula);
                Debug.LogWarning("El Jugador tenía un CapsuleCollider y lo he quitado.", jugador);
            }
        }

        private static GameObject Buscar(Scene escena, string nombre)
        {
            // Recorre también los hijos y los objetos desactivados, que GameObject.Find no ve.
            foreach (GameObject raiz in escena.GetRootGameObjects())
            {
                foreach (Transform t in raiz.GetComponentsInChildren<Transform>(true))
                {
                    if (t.name == nombre)
                    {
                        return t.gameObject;
                    }
                }
            }

            return null;
        }
    }
}

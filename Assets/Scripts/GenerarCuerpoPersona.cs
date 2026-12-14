using UnityEngine;

public class GenerarCuerpoPersona : MonoBehaviour
{
    [ContextMenu("Convertir Capsulas en Personas")]
    public void ConvertirTodas()
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");

        Material matPiel = new Material(shader) { color = new Color(0.92f, 0.74f, 0.60f) };
        Material matRopaEstudiante = new Material(shader) { color = new Color(0.20f, 0.45f, 0.78f) };
        Material matRopaDecano = new Material(shader) { color = new Color(0.11f, 0.14f, 0.22f) };
        Material matPantalon = new Material(shader) { color = new Color(0.18f, 0.20f, 0.24f) };
        Material matCabello = new Material(shader) { color = new Color(0.15f, 0.11f, 0.09f) };

        PersonaEvacuando[] personas = FindObjectsByType<PersonaEvacuando>(FindObjectsSortMode.None);

        foreach (PersonaEvacuando p in personas)
        {
            GameObject obj = p.gameObject;

            // Oculta la malla de capsula original pero conserva el NavMeshAgent y Colliders intactos
            MeshRenderer mrOriginal = obj.GetComponent<MeshRenderer>();
            if (mrOriginal != null) mrOriginal.enabled = false;

            Transform viejoModelo = obj.transform.Find("ModeloHumano");
            if (viejoModelo != null) DestroyImmediate(viejoModelo.gameObject);

            GameObject modelo = new GameObject("ModeloHumano");
            modelo.transform.SetParent(obj.transform, false);
            modelo.transform.localPosition = new Vector3(0f, -1f, 0f);

            bool esDecano = obj.name.ToLower().Contains("decano");
            Material matTorso = esDecano ? matRopaDecano : matRopaEstudiante;

            // Piernas
            CrearParte("PiernaIzq", modelo.transform, new Vector3(-0.11f, 0.42f, 0f), new Vector3(0.14f, 0.84f, 0.14f), matPantalon);
            CrearParte("PiernaDer", modelo.transform, new Vector3(0.11f, 0.42f, 0f), new Vector3(0.14f, 0.84f, 0.14f), matPantalon);

            // Torso
            CrearParte("Torso", modelo.transform, new Vector3(0f, 1.12f, 0f), new Vector3(0.42f, 0.58f, 0.22f), matTorso);

            // Brazos
            CrearParte("BrazoIzq", modelo.transform, new Vector3(-0.29f, 1.10f, 0f), new Vector3(0.12f, 0.54f, 0.12f), matTorso);
            CrearParte("BrazoDer", modelo.transform, new Vector3(0.29f, 1.10f, 0f), new Vector3(0.12f, 0.54f, 0.12f), matTorso);

            // Cabeza y cabello
            CrearParte("Cabeza", modelo.transform, new Vector3(0f, 1.56f, 0f), new Vector3(0.24f, 0.26f, 0.24f), matPiel, PrimitiveType.Sphere);
            CrearParte("Cabello", modelo.transform, new Vector3(0f, 1.63f, -0.02f), new Vector3(0.25f, 0.14f, 0.25f), matCabello, PrimitiveType.Sphere);
        }

        Debug.Log($"Se convirtieron {personas.Length} personajes a silueta humana.");
    }

    private void CrearParte(string nombre, Transform padre, Vector3 pos, Vector3 escala, Material mat, PrimitiveType tipo = PrimitiveType.Cube)
    {
        GameObject parte = GameObject.CreatePrimitive(tipo);
        parte.name = nombre;
        parte.transform.SetParent(padre, false);
        parte.transform.localPosition = pos;
        parte.transform.localScale = escala;

        // Quita colliders hijos para no interferir con el NavMeshAgent
        Collider col = parte.GetComponent<Collider>();
        if (col != null) DestroyImmediate(col);

        parte.GetComponent<MeshRenderer>().sharedMaterial = mat;
    }
}
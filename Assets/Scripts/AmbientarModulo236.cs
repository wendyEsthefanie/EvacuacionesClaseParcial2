using UnityEngine;
using TMPro;

public class AmbientarModulo236 : MonoBehaviour
{
    [ContextMenu("Aplicar Identidad Modulo 236 FICCT")]
    public void AplicarIdentidad()
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");

        Material matParedBeige = new Material(shader) { color = new Color(0.89f, 0.85f, 0.76f) };
        Material matFranjaTerracota = new Material(shader) { color = new Color(0.68f, 0.30f, 0.18f) };
        Material matPisoPatio = new Material(shader) { color = new Color(0.75f, 0.76f, 0.78f) };
        Material matCartel = new Material(shader) { color = new Color(0.08f, 0.22f, 0.45f) };

        foreach (MeshRenderer mr in GetComponentsInChildren<MeshRenderer>(true))
        {
            string n = mr.gameObject.name.ToLower();
            if (n.Contains("pared"))
                mr.sharedMaterial = matParedBeige;
            else if (n.Contains("piso"))
                mr.sharedMaterial = matPisoPatio;
        }

        Transform prev = transform.Find("Identidad_FICCT_236");
        if (prev != null) DestroyImmediate(prev.gameObject);

        GameObject contenedor = new GameObject("Identidad_FICCT_236");
        contenedor.transform.SetParent(transform, false);

        float[] alturasNiveles = { 0.45f, 4.45f, 8.45f, 12.45f };
        for (int i = 0; i < alturasNiveles.Length; i++)
        {
            GameObject franja = GameObject.CreatePrimitive(PrimitiveType.Cube);
            franja.name = "Franja_Nivel_" + (i + 1);
            franja.transform.SetParent(contenedor.transform, false);
            franja.transform.localPosition = new Vector3(6f, alturasNiveles[i], 6.08f);
            franja.transform.localScale = new Vector3(12.2f, 0.65f, 0.12f);
            franja.GetComponent<MeshRenderer>().sharedMaterial = matFranjaTerracota;
            DestroyImmediate(franja.GetComponent<Collider>());
        }

        CrearCartel(contenedor.transform, "Letrero_Principal",
            new Vector3(6f, 15.1f, 6.15f), new Vector3(7.5f, 1.3f, 0.18f),
            "UAGRM - FICCT\nMÓDULO 236", 5.5f, matCartel);

        CrearCartel(contenedor.transform, "Letrero_Decanato",
            new Vector3(9f, 13.3f, 2.8f), new Vector3(2.2f, 0.45f, 0.08f),
            "DECANATO FICCT", 2.6f, matCartel);

        Debug.Log("Identidad visual del Módulo 236 (FICCT - UAGRM) aplicada correctamente.");
    }

    private void CrearCartel(Transform padre, string nombre, Vector3 pos, Vector3 escala, string texto, float tamFuente, Material fondo)
    {
        GameObject placa = GameObject.CreatePrimitive(PrimitiveType.Cube);
        placa.name = nombre;
        placa.transform.SetParent(padre, false);
        placa.transform.localPosition = pos;
        placa.transform.localScale = escala;
        placa.GetComponent<MeshRenderer>().sharedMaterial = fondo;
        DestroyImmediate(placa.GetComponent<Collider>());

        GameObject txtObj = new GameObject("Texto_" + nombre);
        txtObj.transform.SetParent(placa.transform, false);
        txtObj.transform.localPosition = new Vector3(0f, 0f, 0.55f);
        txtObj.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
        txtObj.transform.localScale = new Vector3(1f / escala.x, 1f / escala.y, 1f / escala.z);

        TextMeshPro tmp = txtObj.AddComponent<TextMeshPro>();
        tmp.text = texto;
        tmp.fontSize = tamFuente;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.white;
        tmp.fontStyle = FontStyles.Bold;
    }
}
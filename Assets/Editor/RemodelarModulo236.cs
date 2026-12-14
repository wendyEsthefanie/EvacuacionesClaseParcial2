using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using Unity.AI.Navigation;
using TMPro;

public static class RemodelarModulo236
{
    const string Carpeta = "Assets/Modulo236Generado";
    const float Altura = 3.5f;
    static Material pared, franja, piso, placa, senal;

    [MenuItem("FICCT/Remodelar Modulo 236")]
    public static void Remodelar()
    {
        var escena = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        if (!escena.IsValid() || !escena.path.EndsWith("/Escenario.unity", StringComparison.OrdinalIgnoreCase))
        {
            Debug.LogError("Abra Assets/Scenes/Escenario.unity antes de remodelar el módulo.");
            return;
        }
        var edificio = GameObject.Find("Edificio");
        var gestor = UnityEngine.Object.FindFirstObjectByType<GestorEmergencia>();
        var encuentro = edificio != null ? edificio.transform.Find("PuntoEncuentro") : null;
        if (edificio == null || gestor == null || encuentro == null)
        {
            Debug.LogError("Faltan Edificio, PuntoEncuentro o GestorEmergencia; no se modificó la escena.");
            return;
        }
        Transform[] niveles = new Transform[4];
        for (int i = 0; i < 4; i++)
        {
            niveles[i] = edificio.transform.Find("Nivel_" + (i + 1));
            if (niveles[i] == null) { Debug.LogError("Falta Nivel_" + (i + 1)); return; }
        }
        var personas = edificio.GetComponentsInChildren<PersonaEvacuando>(true);
        for (int i = 1; i <= 20; i++)
            if (Array.Find(personas, p => p.name == "Persona_" + i) == null)
            { Debug.LogError("Falta Persona_" + i + "; no se modificó la escena."); return; }
        var decano = Array.Find(personas, p => p.name.Equals("decano", StringComparison.OrdinalIgnoreCase));
        if (decano == null) { Debug.LogError("Falta decano; no se modificó la escena."); return; }

        CrearMateriales();
        Undo.SetCurrentGroupName("Remodelar Módulo 236");
        int grupo = Undo.GetCurrentGroup();
        var jugador = UnityEngine.Object.FindAnyObjectByType<ControladorPrimeraPersona>();
        if (jugador != null && jugador.TryGetComponent(out CharacterController controlador))
        {
            Undo.RecordObject(controlador, "Configurar colisiones del jugador");
            controlador.radius = .3f;
            controlador.stepOffset = .35f;
        }
        foreach (var persona in personas)
        {
            var agente = persona.GetComponent<NavMeshAgent>();
            Undo.RecordObject(agente, "Configurar navegacion");
            PersonaEvacuando.ConfigurarAgente(agente);
        }
        // Se conservan los objetos originales y sus referencias; solo se ocultan sus mallas y colisiones arquitectónicas.
        foreach (var r in edificio.GetComponentsInChildren<Renderer>(true))
            if (EsArquitecturaAnterior(r.transform, edificio.transform, encuentro)) { Undo.RecordObject(r, "Ocultar geometría anterior"); r.enabled = false; }
        foreach (var c in edificio.GetComponentsInChildren<Collider>(true))
            if (EsArquitecturaAnterior(c.transform, edificio.transform, encuentro)) { Undo.RecordObject(c, "Desactivar colisión anterior"); c.enabled = false; }
        var anterior = edificio.transform.Find("Remodelacion_236");
        if (anterior != null) Undo.DestroyObjectImmediate(anterior.gameObject);
        var raiz = Nuevo("Remodelacion_236", edificio.transform);
        var normales = new System.Collections.Generic.List<Renderer>();
        var bloqueadas = new System.Collections.Generic.List<Renderer>();
        for (int i = 0; i < 4; i++)
        {
            Undo.RecordObject(niveles[i], "Altura de nivel");
            niveles[i].localPosition = new Vector3(0, i * Altura, 0);
            float y = i * Altura;
            Transform n = Nuevo("Arquitectura_Nivel_" + (i + 1), raiz);
            // Cuatro bandas forman una galería continua alrededor del patio abierto.
            Caja(n, "Galeria_sur", new Vector3(8,y-.1f,2), new Vector3(16,.2f,4), piso);
            Caja(n, "Galeria_norte", new Vector3(8,y-.1f,10), new Vector3(16,.2f,4), piso);
            Caja(n, "Galeria_oeste", new Vector3(2,y-.1f,6), new Vector3(4,.2f,4), piso);
            Caja(n, "Galeria_este", new Vector3(12,y-.1f,6), new Vector3(8,.2f,4), piso);
            if (i == 0) Caja(n, "Piso_patio", new Vector3(6,-.1f,6), new Vector3(4,.2f,4), piso);
            // Fachadas sin huecos accidentales: las únicas aberturas son puertas explícitas.
            MuroZ(n, 0, y, 0, 16); MuroZ(n, 12, y, 0, 16);
            if (i == 0) { MuroX(n,16,y,0,2); MuroX(n,16,y,4,8); MuroX(n,16,y,10,12); }
            else MuroX(n,16,y,0,12);
            MuroX(n,0,y,0,1); MuroX(n,0,y,3,9); MuroX(n,0,y,11,12);
            // Dos salas al este; vanos de dos metros hacia la galería.
            MuroX(n,8,y,0,2.1f); MuroX(n,8,y,3.9f,8.1f); MuroX(n,8,y,9.9f,12);
            Caja(n, "Division_aulas", new Vector3(12,y+1.75f,6), new Vector3(8,3.5f,.4f), pared);
            Cartel(n, new Vector3(7.88f,y+2.65f,3), i == 1 ? "DECANATO FICCT" : "AULA 236-" + (11+i), 90);
            Cartel(n, new Vector3(7.88f,y+2.65f,9), i == 0 ? "LAB. REDES" : "AULA 236-" + (21+i), 90);
            Caja(n, "Franja_sur", new Vector3(8,y+3.15f,-.22f), new Vector3(16,.3f,.05f), franja, false);
            Caja(n, "Franja_norte", new Vector3(8,y+3.15f,12.22f), new Vector3(16,.3f,.05f), franja, false);
            Caja(n, "Franja_este", new Vector3(16.22f,y+3.15f,6), new Vector3(.05f,.3f,12), franja, false);
            // Dos carriles independientes evitan que un tramo quede bajo el siguiente.
            // Los descansos llegan hasta los cerramientos: no dejan franjas sin losa.
            Caja(n, "Descanso_sur", new Vector3(-3,y-.1f,1.1f), new Vector3(6,.2f,2.2f), piso);
            Caja(n, "Descanso_norte", new Vector3(-3,y-.1f,10.9f), new Vector3(6,.2f,2.2f), piso);
            // En planta baja y en el ultimo piso el carril este no contiene un tramo.
            // Cubrirlo no interfiere con las rampas de los demas niveles.
            if (i == 0 || i == 3)
                Caja(n, "Losa_carril_sin_rampa", new Vector3(-1.5f,y-.1f,6), new Vector3(3,.2f,7.6f), piso);

            // Proteccion de cada borde exterior del descanso, junto a los muros.
            Caja(n, "Baranda_descanso_sur", new Vector3(-3,y+.55f,.1f), new Vector3(6,1.1f,.2f), pared);
            Caja(n, "Baranda_descanso_norte", new Vector3(-3,y+.55f,11.9f), new Vector3(6,1.1f,.2f), pared);
            Caja(n, "Baranda_descanso_oeste_sur", new Vector3(-5.9f,y+.55f,1.1f), new Vector3(.2f,1.1f,2.2f), pared);
            Caja(n, "Baranda_descanso_oeste_norte", new Vector3(-5.9f,y+.55f,10.9f), new Vector3(.2f,1.1f,2.2f), pared);

            // En la fachada las puertas llegan mas lejos que los descansos. Cerrar
            // solo ese sobrante evita entrar al hueco y conserva las dos entradas.
            Caja(n, "Baranda_hueco_sur", new Vector3(-.1f,y+.55f,2.6f), new Vector3(.2f,1.1f,.8f), pared);
            Caja(n, "Baranda_hueco_norte", new Vector3(-.1f,y+.55f,9.4f), new Vector3(.2f,1.1f,.8f), pared);

            // Solo un extremo de cada nivel conecta con las rampas. El otro
            // se protege completamente para que no se pueda avanzar al vacio.
            float bordeCerrado = i % 2 == 0 ? 9.8f : 2.2f;
            Caja(n, "Baranda_borde_sin_acceso", new Vector3(-3,y+.55f,bordeCerrado), new Vector3(6,1.1f,.2f), pared);
            if (i < 3)
            {
                const float longitudHorizontal = 8f;
                const float ancho = 2.8f;
                const float espesor = .2f;
                float angulo = Mathf.Atan2(Altura, longitudHorizontal) * Mathf.Rad2Deg;
                float inclinacion = i % 2 == 0 ? -angulo : angulo;
                float x = i % 2 == 0 ? -4.5f : -1.5f;
                float longitud = Mathf.Sqrt(longitudHorizontal * longitudHorizontal + Altura * Altura);
                Quaternion giro = Quaternion.Euler(inclinacion, 0, 0);
                Vector3 superficieRampa = new Vector3(x, y + Altura * .5f, 6);
                Vector3 centro = superficieRampa - giro * Vector3.up * (espesor * .5f);
                var rampa = Caja(n, "Rampa_" + (i+1) + "_a_" + (i+2), centro, new Vector3(ancho,espesor,longitud), piso);
                rampa.transform.localRotation = giro;
                // Las barandas terminan en los descansos para permitir girar entre carriles.
                for (int lado = -1; lado <= 1; lado += 2)
                {
                    var baranda = Caja(n, "Baranda_rampa_" + lado,
                        superficieRampa + new Vector3(lado * (ancho * .5f + .05f), .55f, 0),
                        new Vector3(.1f,1.1f,longitud), pared);
                    baranda.transform.localRotation = giro;
                }
            }
            // Antepechos continuos hacia el patio, sin cerrar la vista al patio.
            if (i > 0)
            {
                Caja(n,"Antepecho_sur",new Vector3(6,y+.55f,4),new Vector3(4,1.1f,.4f),pared);
                Caja(n,"Antepecho_norte",new Vector3(6,y+.55f,8),new Vector3(4,1.1f,.4f),pared);
                Caja(n,"Antepecho_oeste",new Vector3(4,y+.55f,6),new Vector3(.4f,1.1f,4),pared);
                Caja(n,"Antepecho_este",new Vector3(8,y+.55f,6),new Vector3(.4f,1.1f,4),pared);
            }
            if (i == 0)
            {
                bloqueadas.Add(Caja(n,"Senal_salida_principal",new Vector3(15.77f,y+2.7f,3),new Vector3(.12f,.45f,1.3f),senal,false).GetComponent<Renderer>());
                normales.Add(Caja(n,"Senal_salida_alterna",new Vector3(15.77f,y+2.7f,9),new Vector3(.12f,.45f,1.3f),senal,false).GetComponent<Renderer>());
            }
        }
        // Cubierta perimetral: no cubre el patio.
        float techo = 4 * Altura;
        Caja(raiz,"Techo_sur",new Vector3(8,techo,2),new Vector3(16,.2f,4),piso);
        Caja(raiz,"Techo_norte",new Vector3(8,techo,10),new Vector3(16,.2f,4),piso);
        Caja(raiz,"Techo_oeste",new Vector3(2,techo,6),new Vector3(4,.2f,4),piso);
        Caja(raiz,"Techo_este",new Vector3(12,techo,6),new Vector3(8,.2f,4),piso);
        Caja(raiz,"Acceso_punto_encuentro",new Vector3(19.5f,-.1f,6),new Vector3(7,.2f,12),piso);
        for (int i = 1; i <= 20; i++)
        {
            var p = Array.Find(personas, x => x.name == "Persona_" + i);
            int planta = (i-1)/5;
            Vector3[] lugares = { new Vector3(2,1,3.8f), new Vector3(3,1,1.8f), new Vector3(6,1,1.8f), new Vector3(3,1,10), new Vector3(6,1,10) };
            Ubicar(p, niveles[planta], lugares[(i-1)%5], i == 13 || i == 18 ? 2 : i == 3 ? 1 : 0);
        }
        Ubicar(decano, niveles[1], new Vector3(10,1,3), 2);
        Undo.RecordObject(encuentro, "Delimitar punto de encuentro");
        encuentro.localPosition = new Vector3(20, 1, 6);
        encuentro.localRotation = Quaternion.identity;
        encuentro.localScale = Vector3.one;
        var cajaEncuentro = encuentro.GetComponent<BoxCollider>();
        if (cajaEncuentro != null) { Undo.RecordObject(cajaEncuentro, "Delimitar zona"); cajaEncuentro.center = Vector3.zero; cajaEncuentro.size = new Vector3(3,2,4); }
        var zona = encuentro.GetComponent<Collider>();
        if (zona != null) { Undo.RecordObject(zona, "Activar punto de encuentro"); zona.enabled = true; zona.isTrigger = true; }
        var so = new SerializedObject(gestor);
        AsignarLista(so.FindProperty("letrerosSalidaNormal"), normales);
        AsignarLista(so.FindProperty("letrerosSalidaBloqueada"), bloqueadas);
        var hud = so.FindProperty("textoHUD").objectReferenceValue as TextMeshProUGUI;
        so.ApplyModifiedProperties();
        if (hud != null)
        {
            Undo.RecordObject(hud.rectTransform, "Ajustar HUD"); Undo.RecordObject(hud, "Ajustar HUD");
            var rt = hud.rectTransform; rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0,1);
            rt.anchoredPosition = new Vector2(20,-20); rt.sizeDelta = new Vector2(600,120);
            hud.alignment = TextAlignmentOptions.TopLeft;
        }
        var superficie = edificio.GetComponent<NavMeshSurface>();
        if (superficie == null) superficie = Undo.AddComponent<NavMeshSurface>(edificio);
        Undo.RecordObject(superficie, "Hornear navegación");
        superficie.collectObjects = CollectObjects.Children;
        superficie.useGeometry = NavMeshCollectGeometry.PhysicsColliders;
        superficie.overrideVoxelSize = true; superficie.voxelSize = .05f;
        superficie.BuildNavMesh();
        if (superficie.navMeshData != null)
        {
            string ruta = AssetDatabase.GenerateUniqueAssetPath(Carpeta + "/NavMesh_Modulo236.asset");
            AssetDatabase.CreateAsset(superficie.navMeshData, ruta);
            EditorUtility.SetDirty(superficie);
        }
        else Debug.LogError("No se pudo generar el NavMesh; revise la configuración del agente.");
        EditorSceneManager.MarkSceneDirty(escena);
        AssetDatabase.SaveAssets();
        Undo.CollapseUndoOperations(grupo);
        Debug.Log("Módulo 236 remodelado. Guarde la escena para conservar los cambios.");
    }
    static bool EsArquitecturaAnterior(Transform t, Transform edificio, Transform encuentro)
    {
        if (t == encuentro || t.IsChildOf(encuentro) || t.GetComponentInParent<PersonaEvacuando>() != null) return false;
        if (t.GetComponentInParent<NavMeshAgent>() != null || t.GetComponentInParent<Fuego>() != null) return false;
        if (t.name == "Remodelacion_236" || t.Find("Remodelacion_236") != null || (edificio.Find("Remodelacion_236") != null && t.IsChildOf(edificio.Find("Remodelacion_236")))) return false;
        return t != edificio;
    }
    static void Ubicar(PersonaEvacuando p, Transform nivel, Vector3 posicion, int tipo)
    {
        Undo.SetTransformParent(p.transform,nivel,"Ubicar persona"); Undo.RecordObject(p.transform,"Ubicar persona");
        p.transform.localPosition = posicion;
        var s = new SerializedObject(p); s.FindProperty("tipo").enumValueIndex = tipo; s.ApplyModifiedProperties();
    }
    static void AsignarLista(SerializedProperty propiedad, System.Collections.Generic.List<Renderer> lista)
    { propiedad.arraySize = lista.Count; for (int i=0;i<lista.Count;i++) propiedad.GetArrayElementAtIndex(i).objectReferenceValue = lista[i]; }
    static Transform Nuevo(string nombre, Transform padre)
    { var o = new GameObject(nombre); Undo.RegisterCreatedObjectUndo(o,"Crear " + nombre); o.transform.SetParent(padre,false); return o.transform; }
    static GameObject Caja(Transform padre, string nombre, Vector3 posicion, Vector3 escala, Material material, bool colision = true)
    {
        var o = GameObject.CreatePrimitive(PrimitiveType.Cube); o.name = nombre; Undo.RegisterCreatedObjectUndo(o,"Crear " + nombre);
        o.transform.SetParent(padre,false); o.transform.localPosition = posicion; o.transform.localScale = escala;
        o.GetComponent<Renderer>().sharedMaterial = material;
        var caja = o.GetComponent<BoxCollider>();
        if (colision)
        {
            caja.enabled = true;
            caja.isTrigger = false;
        }
        else UnityEngine.Object.DestroyImmediate(caja);
        return o;
    }
    static void MuroX(Transform p, float x, float y, float desde, float hasta)
    { Caja(p,"Pared",new Vector3(x,y+1.75f,(desde+hasta)/2),new Vector3(.4f,3.5f,hasta-desde),pared); }
    static void MuroZ(Transform p, float z, float y, float desde, float hasta)
    { Caja(p,"Pared",new Vector3((desde+hasta)/2,y+1.75f,z),new Vector3(hasta-desde,3.5f,.4f),pared); }
    static void Cartel(Transform p, Vector3 pos, string texto, float rotacion)
    {
        var t = Nuevo("Letrero_" + texto,p); t.localPosition = pos; t.localRotation = Quaternion.Euler(0,rotacion,0);
        var tmp = t.gameObject.AddComponent<TextMeshPro>(); tmp.text = texto; tmp.fontSize = 2; tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.white; tmp.rectTransform.sizeDelta = new Vector2(3,.45f);
        Caja(t,"Fondo",new Vector3(0,0,.06f),new Vector3(3,.5f,.08f),placa,false);
    }
    static Material MaterialColor(string nombre, Color color)
    {
        string ruta = Carpeta + "/" + nombre + ".mat"; var m = AssetDatabase.LoadAssetAtPath<Material>(ruta);
        if (m == null) { m = new Material(Shader.Find("Universal Render Pipeline/Lit")); AssetDatabase.CreateAsset(m,ruta); }
        m.color = color; EditorUtility.SetDirty(m); return m;
    }
    static void CrearMateriales()
    {
        if (!AssetDatabase.IsValidFolder(Carpeta)) AssetDatabase.CreateFolder("Assets","Modulo236Generado");
        pared = MaterialColor("Pared_beige",new Color(.89f,.85f,.76f)); franja = MaterialColor("Franja_terracota",new Color(.68f,.30f,.18f));
        piso = MaterialColor("Piso",new Color(.67f,.68f,.67f)); placa = MaterialColor("Placa",new Color(.04f,.12f,.25f));
        string ruta = Carpeta + "/SenalSalida.shader";
        if (!File.Exists(ruta)) File.WriteAllText(ruta, ShaderSenal);
        AssetDatabase.ImportAsset(ruta, ImportAssetOptions.ForceSynchronousImport);
        var shader = AssetDatabase.LoadAssetAtPath<Shader>(ruta);
        string matRuta = Carpeta + "/SenalSalida.mat"; senal = AssetDatabase.LoadAssetAtPath<Material>(matRuta);
        if (senal == null) { senal = new Material(shader); AssetDatabase.CreateAsset(senal,matRuta); }
        else { senal.shader = shader; EditorUtility.SetDirty(senal); }
    }
    const string ShaderSenal = @"Shader ""FICCT/SenalSalidaURP"" {
Properties { _Estado (""Estado"", Float) = 0 }
SubShader { Tags { ""RenderPipeline""=""UniversalPipeline"" ""RenderType""=""Opaque"" }
Pass { HLSLPROGRAM
#pragma vertex vert
#pragma fragment frag
#include ""Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl""
CBUFFER_START(UnityPerMaterial)
float _Estado;
CBUFFER_END
struct Attributes { float4 positionOS : POSITION; };
struct Varyings { float4 positionCS : SV_POSITION; };
Varyings vert(Attributes v) { Varyings o; o.positionCS = TransformObjectToHClip(v.positionOS.xyz); return o; }
half4 frag(Varyings i) : SV_Target { half blink = _Estado > 0.5 && _Estado < 1.5 ? (0.65 + 0.35 * sin(_Time.y * 5)) : 1; return _Estado > 1.5 ? half4(1,0.02,0.01,1) : half4(0.02,blink,0.08,1); }
ENDHLSL } } }";
}

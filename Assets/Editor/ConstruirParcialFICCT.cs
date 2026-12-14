using System;
using System.Linq;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;

public static class ConstruirParcialFICCT
{
    const string Graph = "Assets/Materiales/SG_SenalSalida.shadergraph";
    const string MaterialSenal = "Assets/Materiales/M_SenalSalida.mat";

    [MenuItem("FICCT/Aplicar Parcial Completo")]
    public static void Aplicar()
    {
        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        var edificio = GameObject.Find("Edificio");
        var gestor = UnityEngine.Object.FindAnyObjectByType<GestorEmergencia>();
        var luces = UnityEngine.Object.FindAnyObjectByType<LucesAlarma>();
        var extintor = UnityEngine.Object.FindAnyObjectByType<ExtintorJugador>();
        var humo = UnityEngine.Object.FindAnyObjectByType<HumoAmbiente>();
        var fuegos = UnityEngine.Object.FindObjectsByType<Fuego>(FindObjectsInactive.Include).Where(f => !EsGenerado(f.transform)).ToArray();
        var personas = UnityEngine.Object.FindObjectsByType<PersonaEvacuando>(FindObjectsInactive.Include);
        if (!scene.IsValid() || !scene.path.EndsWith("/Escenario.unity", StringComparison.OrdinalIgnoreCase) || edificio == null || gestor == null || luces == null || extintor == null || humo == null || fuegos.Length < 2 || personas.Length < 21)
        { Debug.LogError("Abra Escenario y compruebe Edificio, gestor, luces, humo, extintor, dos fuegos y 21 personas antes de aplicar el parcial."); return; }
        for (int i = 1; i <= 20; i++)
            if (!personas.Any(p => p.name == "Persona_" + i)) { Debug.LogError("Falta Persona_" + i); return; }
        if (!personas.Any(p => p.name.Equals("decano", StringComparison.OrdinalIgnoreCase))) { Debug.LogError("Falta el decano."); return; }
        AssetDatabase.ImportAsset(Graph, ImportAssetOptions.ForceSynchronousImport);
        var shader = AssetDatabase.LoadAssetAtPath<Shader>(Graph);
        if (shader == null || ShaderUtil.ShaderHasError(shader) || shader.FindPropertyIndex("_Estado") < 0)
        { Debug.LogError("El Shader Graph de señalización no se importó correctamente; no se remodeló la escena."); return; }
        var material = AssetDatabase.LoadAssetAtPath<Material>(MaterialSenal);
        if (material == null) { material = new Material(shader); AssetDatabase.CreateAsset(material, MaterialSenal); }
        else { material.shader = shader; EditorUtility.SetDirty(material); }

        var surfaceActual = edificio.GetComponent<NavMeshSurface>();
        var jugador = UnityEngine.Object.FindAnyObjectByType<ControladorPrimeraPersona>();
        var controlador = jugador != null ? jugador.GetComponent<CharacterController>() : null;
        if (surfaceActual == null || controlador == null || !ConfigurarAgente(surfaceActual.agentTypeID))
        { Debug.LogError("Falta NavMeshSurface, CharacterController o configuracion del agente; no se remodelo la escena."); return; }
        Undo.RecordObject(controlador, "Configurar rampas del jugador");
        controlador.slopeLimit = 45f;
        // Remodelar configura el radio y el escalón del jugador antes del Bake.
        RemodelarModulo236.Remodelar();
        var raiz = edificio.transform.Find("Remodelacion_236");
        if (raiz == null) { Debug.LogError("La remodelación no se completó."); return; }
        var adicionales = Crear("Parcial_Completo", raiz);
        var encuentro = edificio.transform.Find("PuntoEncuentro");
        var normal = raiz.Find("Arquitectura_Nivel_1/Senal_salida_alterna").GetComponent<Renderer>();
        var bloqueada = raiz.Find("Arquitectura_Nivel_1/Senal_salida_principal").GetComponent<Renderer>();
        normal.sharedMaterial = bloqueada.sharedMaterial = material;
        Rotulo(normal.transform, "SALIDA DE EMERGENCIA"); Rotulo(bloqueada.transform, "SALIDA PRINCIPAL");

        var go = new SerializedObject(gestor);
        GameObject bloqueo = go.FindProperty("bloqueoSalidaPrincipal").objectReferenceValue as GameObject;
        var obstaculo = go.FindProperty("obstaculoCarveSalida").objectReferenceValue as NavMeshObstacle;
        if (bloqueo != null && obstaculo != null)
        {
            Undo.RecordObject(bloqueo.transform, "Ubicar bloqueo"); Undo.RecordObject(obstaculo, "Configurar bloqueo");
            bloqueo.transform.position = edificio.transform.TransformPoint(new Vector3(16,1.25f,3));
            bloqueo.transform.rotation = edificio.transform.rotation;
            bloqueo.transform.localScale = new Vector3(1.4f,2.5f,2.2f);
            obstaculo.carving = true; obstaculo.carveOnlyStationary = false;
            Undo.RecordObject(bloqueo, "Desactivar bloqueo hasta la alarma"); bloqueo.SetActive(false);
        }
        go.ApplyModifiedProperties();
        ConfigurarResultados(gestor);

        for (int i = 0; i < 21; i++)
        {
            var p = i == 20 ? personas.First(x => x.name.Equals("decano", StringComparison.OrdinalIgnoreCase)) : personas.First(x => x.name == "Persona_" + (i + 1));
            int nivel = i == 20 ? 1 : i / 5; float y = nivel * 3.5f;
            var puntos = Crear("Patrulla_" + p.name, adicionales);
            Vector3[] ruta;
            if (i == 20) ruta = new[] { new Vector3(9.2f,y,2.5f), new Vector3(10.5f,y,3.4f) };
            else if (i == 12) ruta = new[] { new Vector3(10.2f,y,10.5f), new Vector3(10.6f,y,10.1f) };
            else if (i == 17) ruta = new[] { new Vector3(10.2f,y,7.3f), new Vector3(10.6f,y,7.7f) };
            else ruta = new[] { new Vector3(6,y,3), new Vector3(9.3f,y,3), new Vector3(6,y,3), new Vector3(3,y,6), new Vector3(6,y,9), new Vector3(9.3f,y,9) };
            var sp = new SerializedObject(p); var arr = sp.FindProperty("puntosPatrulla"); arr.arraySize = ruta.Length;
            for (int j = 0; j < ruta.Length; j++) { var punto = Crear("Punto_" + (j + 1), puntos); punto.localPosition = ruta[j]; arr.GetArrayElementAtIndex(j).objectReferenceValue = punto; }
            sp.FindProperty("velocidadPatrulla").floatValue = 1.1f + (i % 5) * .18f;
            sp.FindProperty("velocidadEvacuacionMin").floatValue = 2.4f + (i % 4) * .13f;
            sp.FindProperty("velocidadEvacuacionMax").floatValue = 3.5f + (i % 4) * .15f;
            sp.FindProperty("puntoEncuentro").objectReferenceValue = encuentro;
            // IgnoreCollision es temporal: se aplica en Start usando esta referencia persistente.
            sp.FindProperty("controladorJugador").objectReferenceValue = controlador;
            var cuerpo = p.transform.Find("ModeloHumano");
            if (cuerpo != null && sp.FindProperty("cuerpo").objectReferenceValue == p.transform) sp.FindProperty("cuerpo").objectReferenceValue = cuerpo;
            sp.ApplyModifiedProperties();
            if (i == 12 || i == 17)
            {
                Undo.RecordObject(p.transform, "Ubicar atrapado");
                p.transform.localPosition = i == 12 ? new Vector3(10.2f,1,10.5f) : new Vector3(10.2f,1,7.3f);
            }
        }
        // Los muebles ocupan los extremos de los laboratorios, dejando libres las puertas.
        var madera = MaterialColor("M_Mobiliario", new Color(.36f,.24f,.16f));
        var pantalla = MaterialColor("M_Pantalla", new Color(.03f,.08f,.12f));
        var limite = MaterialColor("M_Perimetro", new Color(.65f,.62f,.55f));
        for (int planta = 0; planta < 4; planta++)
        {
            float y = planta * 3.5f;
            for (int fila = 0; fila < 2; fila++)
            for (int columna = 0; columna < 2; columna++)
            {
                float z = 8.65f + fila * 2.5f;
                float x = 12.4f + columna * 2.0f;
                Caja(adicionales,"Mesa_computo",new Vector3(x,y+.43f,z),new Vector3(1.8f,.85f,.55f),madera);
                Caja(adicionales,"Monitor",new Vector3(x,y+1.03f,z),new Vector3(.55f,.42f,.10f),pantalla);
                Caja(adicionales,"Teclado",new Vector3(x-.4f,y+.89f,z),new Vector3(.45f,.04f,.18f),pantalla);
            }
        }
        Caja(adicionales,"Cerramiento_escalera_oeste",new Vector3(-6.1f,7,6),new Vector3(.4f,14,12),limite);
        Caja(adicionales,"Cerramiento_escalera_sur",new Vector3(-3,7,0),new Vector3(6,14,.4f),limite);
        Caja(adicionales,"Cerramiento_escalera_norte",new Vector3(-3,7,12),new Vector3(6,14,.4f),limite);
        Caja(adicionales,"Cubierta_escalera",new Vector3(-3,14,6),new Vector3(6,.2f,12),limite);
        Caja(adicionales,"Perimetro_este",new Vector3(23,1.5f,6),new Vector3(.4f,3,12),limite);
        Caja(adicionales,"Perimetro_norte",new Vector3(19.5f,1.5f,12),new Vector3(7,3,.4f),limite);
        Caja(adicionales,"Perimetro_sur",new Vector3(19.5f,1.5f,0),new Vector3(7,3,.4f),limite);
        ConfigurarLuces(luces, adicionales);
        ConfigurarFuegos(fuegos, edificio.transform, adicionales);
        ConfigurarExtintor(extintor, adicionales, madera);
        Caja(adicionales,"PulsadorAlarma",new Vector3(7.7f,1.3f,1.0f),new Vector3(.25f,.4f,.25f),MaterialColor("M_Pulsador",Color.red));
        ConectarEventos(gestor, luces, humo, fuegos);

        var surface = edificio.GetComponent<NavMeshSurface>();
        surface.BuildNavMesh();
        if (surface.navMeshData == null) Debug.LogError("No se pudo hornear el NavMesh.");
        else
        {
            string path = AssetDatabase.GenerateUniqueAssetPath("Assets/Modulo236Generado/NavMesh_Parcial.asset");
            AssetDatabase.CreateAsset(surface.navMeshData, path); EditorUtility.SetDirty(surface);
            VerificarRutas(surface, personas, encuentro, edificio.transform);
        }
        EditorSceneManager.MarkSceneDirty(scene); AssetDatabase.SaveAssets();
        Debug.Log("Parcial configurado. Revise las advertencias de rutas y guarde la escena.");
    }
    static void ConfigurarResultados(GestorEmergencia gestor)
    {
        var s = new SerializedObject(gestor);
        var panel = s.FindProperty("panelResultados").objectReferenceValue as GameObject;
        if (panel == null) { Debug.LogWarning("No hay panel de resultados asignado.", gestor); return; }
        var elementos = panel.GetComponentsInChildren<RectTransform>(true).Cast<UnityEngine.Object>()
            .Concat(panel.GetComponentsInChildren<TMPro.TextMeshProUGUI>(true).Cast<UnityEngine.Object>()).ToArray();
        Undo.RecordObjects(elementos, "Organizar panel de resultados");
        gestor.ConfigurarPresentacionResultados();
        EditorUtility.SetDirty(panel);
    }
    // NavMeshSurface obtiene la pendiente y el escalon de los ajustes del tipo de agente del proyecto.
    static bool ConfigurarAgente(int agentTypeId)
    {
        var configuracion = Unsupported.GetSerializedAssetInterfaceSingleton("NavMeshProjectSettings");
        if (configuracion == null) return false;
        var serializado = new SerializedObject(configuracion);
        var tipos = serializado.FindProperty("m_Settings");
        if (tipos == null || !tipos.isArray) return false;
        for (int i = 0; i < tipos.arraySize; i++)
        {
            var tipo = tipos.GetArrayElementAtIndex(i);
            if (tipo.FindPropertyRelative("agentTypeID").intValue != agentTypeId) continue;
            Undo.RecordObject(configuracion, "Configurar agente para rampas");
            tipo.FindPropertyRelative("agentSlope").floatValue = 45f;
            tipo.FindPropertyRelative("agentClimb").floatValue = .45f;
            serializado.ApplyModifiedProperties();
            return true;
        }
        return false;
    }
    static void VerificarRutas(NavMeshSurface surface, PersonaEvacuando[] personas, Transform encuentro, Transform edificio)
    {
        var path = new NavMeshPath();
        if (!NavMesh.SamplePosition(encuentro.position, out var destino, 3, NavMesh.AllAreas)) { Debug.LogError("El punto de encuentro no está sobre el NavMesh."); return; }
        foreach (var p in personas)
        {
            if (!NavMesh.SamplePosition(p.transform.position, out var inicio, 2, NavMesh.AllAreas) || !NavMesh.CalculatePath(inicio.position, destino.position, NavMesh.AllAreas, path) || path.status != NavMeshPathStatus.PathComplete)
                Debug.LogWarning("Ruta al encuentro incompleta para " + p.name, p);
        }
    }
    static bool EsGenerado(Transform t)
    { while (t != null) { if (t.name == "Remodelacion_236") return true; t = t.parent; } return false; }
    static void ConfigurarLuces(LucesAlarma luces, Transform raiz)
    {
        var normales = new Light[4]; var emergencia = new Light[4];
        for (int i = 0; i < 4; i++)
        {
            normales[i] = Crear("Luz_normal_" + i,raiz).gameObject.AddComponent<Light>(); normales[i].type = LightType.Point; normales[i].range = 10; normales[i].intensity = 2; normales[i].transform.localPosition = new Vector3(3, i*3.5f+2.8f, 3);
            emergencia[i] = Crear("Luz_emergencia_" + i,raiz).gameObject.AddComponent<Light>(); emergencia[i].type = LightType.Point; emergencia[i].range = 9; emergencia[i].color = Color.red; emergencia[i].enabled = false; emergencia[i].transform.localPosition = new Vector3(3, i*3.5f+2.8f, 9);
        }
        var s = new SerializedObject(luces); Asignar(s.FindProperty("lucesNormalesEdificio"),normales); Asignar(s.FindProperty("lucesEmergencia"),emergencia); s.ApplyModifiedProperties();
    }
    static void ConfigurarFuegos(Fuego[] fuegos, Transform edificio, Transform raiz)
    {
        Array.Sort(fuegos,(a,b) => string.CompareOrdinal(a.name,b.name));
        var propagado = UnityEngine.Object.Instantiate(fuegos[0].gameObject, raiz);
        propagado.name = "Fuego_propagado"; Undo.RegisterCreatedObjectUndo(propagado, "Crear fuego propagado");
        propagado.transform.position = edificio.TransformPoint(new Vector3(9.5f, 7, 10.5f));
        var destino = propagado.GetComponent<Fuego>();
        var sd = new SerializedObject(destino); sd.FindProperty("esFuegoGrande").boolValue = false; sd.FindProperty("puedePropagarse").boolValue = false; sd.FindProperty("siguientesFocos").arraySize = 0; sd.ApplyModifiedProperties();
        for (int i=0; i<fuegos.Length; i++)
        {
            var f = fuegos[i]; Undo.RecordObject(f.transform,"Ubicar fuego"); f.transform.position = edificio.TransformPoint(i == 0 ? new Vector3(10,0,4.8f) : new Vector3(10,3.5f,10.5f));
            var s = new SerializedObject(f); s.FindProperty("esFuegoGrande").boolValue = i != 0; s.FindProperty("puedePropagarse").boolValue = i == 0;
            var lista = s.FindProperty("siguientesFocos"); if (i == 0) { lista.arraySize = 1; lista.GetArrayElementAtIndex(0).objectReferenceValue = destino; }
            s.ApplyModifiedProperties();
        }
    }
    static void ConfigurarExtintor(ExtintorJugador ext, Transform raiz, Material mat)
    {
        var s = new SerializedObject(ext); var cam = s.FindProperty("camara").objectReferenceValue as Transform;
        if (cam == null) { Debug.LogWarning("El extintor no tiene cámara asignada."); return; }
        if (s.FindProperty("modeloExtintorEnMano").objectReferenceValue == null)
        {
            var modelo = Caja(cam,"Extintor_en_mano",new Vector3(.35f,-.3f,.65f),new Vector3(.15f,.35f,.15f),MaterialColor("M_Extintor",Color.red));
            UnityEngine.Object.DestroyImmediate(modelo.GetComponent<Collider>());
            s.FindProperty("modeloExtintorEnMano").objectReferenceValue = modelo;
        }
        if (s.FindProperty("chorroEspuma").objectReferenceValue == null)
        {
            var chorro = Crear("Chorro_extintor", cam); chorro.localPosition = new Vector3(.25f,-.2f,.45f);
            var ps = chorro.gameObject.AddComponent<ParticleSystem>(); var main = ps.main; main.playOnAwake = false; main.startLifetime = .6f; main.startSpeed = 7; main.startSize = .18f; main.startColor = Color.white;
            var em = ps.emission; em.rateOverTime = 40; var shape = ps.shape; shape.shapeType = ParticleSystemShapeType.Cone; shape.angle = 8;
            s.FindProperty("chorroEspuma").objectReferenceValue = ps;
        }
        var espuma = s.FindProperty("chorroEspuma").objectReferenceValue as ParticleSystem;
        var shaderParticulas = Shader.Find("Universal Render Pipeline/Particles/Unlit");
        if (espuma != null && shaderParticulas != null)
        {
            const string ruta = "Assets/Modulo236Generado/M_EspumaURP.mat";
            var materialEspuma = AssetDatabase.LoadAssetAtPath<Material>(ruta);
            if (materialEspuma == null) { materialEspuma = new Material(shaderParticulas); AssetDatabase.CreateAsset(materialEspuma, ruta); }
            else { materialEspuma.shader = shaderParticulas; }
            if (materialEspuma.HasProperty("_BaseColor")) materialEspuma.SetColor("_BaseColor", Color.white);
            EditorUtility.SetDirty(materialEspuma);
            var renderer = espuma.GetComponent<ParticleSystemRenderer>();
            if (renderer != null) { Undo.RecordObject(renderer, "Material de espuma URP"); renderer.sharedMaterial = materialEspuma; }
        }
        else if (shaderParticulas == null) Debug.LogError("No se encontr? el shader URP de part?culas para el extintor.");
        s.ApplyModifiedProperties();
        Caja(raiz,"Extintor_recogible",new Vector3(3,1,1),new Vector3(.35f,.8f,.35f),MaterialColor("M_Extintor",Color.red));
    }
    static void ConectarEventos(GestorEmergencia gestor, LucesAlarma luces, HumoAmbiente humo, Fuego[] fuegos)
    {
        var field = typeof(GestorEmergencia).GetField("alIniciarEmergencia",System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
        var evento = field.GetValue(gestor) as UnityEvent;
        if (evento == null) { Debug.LogWarning("No se encontró el evento de alarma existente."); return; }
        Agregar(evento,luces,luces.Activar); Agregar(evento,humo,humo.Activar); Agregar(evento,fuegos[0],fuegos[0].Encender);
        EditorUtility.SetDirty(gestor);
    }
    static void Agregar(UnityEvent e, UnityEngine.Object target, UnityAction action)
    {
        for (int i=0;i<e.GetPersistentEventCount();i++) if (e.GetPersistentTarget(i)==target && e.GetPersistentMethodName(i)==action.Method.Name) return;
        UnityEventTools.AddPersistentListener(e, action);
    }
    static void Asignar(SerializedProperty a, Light[] luces) { a.arraySize=luces.Length; for(int i=0;i<luces.Length;i++) a.GetArrayElementAtIndex(i).objectReferenceValue=luces[i]; }
    static Transform Crear(string nombre, Transform padre) { var o=new GameObject(nombre); Undo.RegisterCreatedObjectUndo(o,"Crear " + nombre); o.transform.SetParent(padre,false); return o.transform; }
    static GameObject Caja(Transform padre,string nombre,Vector3 pos,Vector3 escala,Material material)
    { var o=GameObject.CreatePrimitive(PrimitiveType.Cube); o.name=nombre; Undo.RegisterCreatedObjectUndo(o,"Crear " + nombre); o.transform.SetParent(padre,false); o.transform.localPosition=pos; o.transform.localScale=escala; o.GetComponent<Renderer>().sharedMaterial=material; return o; }
    static Material MaterialColor(string nombre,Color color)
    { string path="Assets/Modulo236Generado/"+nombre+".mat"; var m=AssetDatabase.LoadAssetAtPath<Material>(path); if(m==null){m=new Material(Shader.Find("Universal Render Pipeline/Lit")); m.color=color; AssetDatabase.CreateAsset(m,path);} return m; }
    static void Rotulo(Transform senal,string texto)
    { var t=Crear("Rotulo",senal); t.localPosition=new Vector3(-.6f,0,0); t.localRotation=Quaternion.Euler(0,-90,0); t.localScale=new Vector3(1/1.3f,1/.45f,1/.12f); var tmp=t.gameObject.AddComponent<TMPro.TextMeshPro>(); tmp.text=texto; tmp.fontSize=1.1f; tmp.alignment=TMPro.TextAlignmentOptions.Center; tmp.color=Color.white; tmp.rectTransform.sizeDelta=new Vector2(1.2f,.4f); }
}

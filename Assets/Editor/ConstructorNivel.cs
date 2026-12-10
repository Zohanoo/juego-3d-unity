using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// Herramienta de editor que arma el nivel de la Sumativa 3 sobre la escena de clases.
// Menu: Herramientas > Construir Nivel Sumativa 3
public static class ConstructorNivel
{
    const string RutaEscena = "Assets/Scenes/SampleScene.unity";
    const string RutaMateriales = "Assets/Materiales/";
    const string RutaPrefab = "Assets/Prefabs/Coleccionable.prefab";

    [MenuItem("Herramientas/Construir Nivel Sumativa 3")]
    public static void Construir()
    {
        var escena = EditorSceneManager.OpenScene(RutaEscena);
        if (GameObject.Find("GameManager") != null)
        {
            Debug.LogWarning("[ConstructorNivel] El nivel ya esta construido. No se hizo ningun cambio.");
            return;
        }

        // ---------- Materiales ----------
        Material fondo = AssetDatabase.LoadAssetAtPath<Material>(RutaMateriales + "Fondo.mat");
        Material oro = AssetDatabase.LoadAssetAtPath<Material>(RutaMateriales + "Oro.mat");
        Configurar(oro, new Color(1f, 0.86f, 0.25f), 0.9f, 0.85f, new Color(0.75f, 0.52f, 0.06f));
        Material oroOscuro = Mat("OroBorde", new Color(0.95f, 0.62f, 0.08f), 0.9f, 0.75f, new Color(0.45f, 0.25f, 0f));
        Material suelo1 = Mat("SueloZona1", new Color(0.82f, 0.8f, 0.76f), 0f, 0.25f);
        Material suelo2 = Mat("SueloZona2", new Color(0.16f, 0.36f, 0.42f), 0f, 0.35f);
        Material paredZ2 = Mat("ParedZona2", new Color(0.1f, 0.2f, 0.45f), 0f, 0.4f);
        Material jugadorMat = Mat("Jugador", new Color(0.1f, 0.65f, 1f), 0.2f, 0.8f, new Color(0f, 0.12f, 0.25f));
        Material obstaculo = Mat("Obstaculo", new Color(0.32f, 0.36f, 0.44f), 0.1f, 0.3f);
        Material obstaculoMovil = Mat("ObstaculoMovil", new Color(1f, 0.45f, 0.05f), 0.2f, 0.6f, new Color(0.6f, 0.2f, 0f));
        Material puertaMat = Mat("Puerta", new Color(0.9f, 0.1f, 0.15f), 0.3f, 0.7f, new Color(1.2f, 0.05f, 0.1f));
        Material marco = Mat("Marco", new Color(0.18f, 0.18f, 0.2f), 0.6f, 0.5f);
        Material pasarela = Mat("Pasarela", new Color(0.55f, 0.36f, 0.2f), 0f, 0.3f);
        Material abismo = Mat("Abismo", new Color(0.02f, 0.03f, 0.08f), 0f, 0.1f);

        // ---------- Limpieza de lo antiguo ----------
        var posMonedasZona1 = new List<Vector3>();
        var coleccionablesViejos = GameObject.Find("Coleccionables");
        foreach (Transform c in coleccionablesViejos.transform)
            posMonedasZona1.Add(new Vector3(c.position.x, 0.65f, c.position.z));
        Object.DestroyImmediate(coleccionablesViejos);
        Object.DestroyImmediate(GameObject.Find("Canvas"));
        Object.DestroyImmediate(GameObject.Find("Pared3S"));

        // ---------- Jugador ----------
        var jugador = GameObject.Find("Jugador");
        jugador.tag = "Player";
        jugador.transform.position = new Vector3(0f, 0.5f, -4f);
        jugador.GetComponent<Renderer>().sharedMaterial = jugadorMat;
        var rb = jugador.GetComponent<Rigidbody>();
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        var movimiento = jugador.GetComponent<Movimiento>();

        // ---------- ZONA 1 (escenario de clases) ----------
        GameObject.Find("Suelo").GetComponent<Renderer>().sharedMaterial = suelo1;
        var paredes = GameObject.Find("Paredes").transform;
        // La pared norte se divide en dos para dejar el hueco de la puerta
        Caja("Pared3S_Izq", paredes, new Vector3(-5.875f, 0f, 10f), new Vector3(8.75f, 2f, 0.5f), fondo);
        Caja("Pared3S_Der", paredes, new Vector3(5.875f, 0f, 10f), new Vector3(8.75f, 2f, 0.5f), fondo);

        var obst1 = new GameObject("Obstaculos_Zona1").transform;
        Caja("MuroBajo_Este", obst1, new Vector3(5f, 0.5f, 0f), new Vector3(5f, 1f, 0.6f), obstaculo);
        Caja("MuroBajo_Oeste", obst1, new Vector3(-5f, 0.5f, 2f), new Vector3(0.6f, 1f, 5f), obstaculo);
        Caja("Bloque_Centro", obst1, new Vector3(1.5f, 0.5f, 3.5f), new Vector3(1.5f, 1f, 1.5f), obstaculo);
        Pilar("Pilar1", obst1, new Vector3(6f, 0.75f, 6f), obstaculo);
        Pilar("Pilar2", obst1, new Vector3(-3f, 0.75f, -5f), obstaculo);
        Pilar("Pilar3", obst1, new Vector3(2f, 0.75f, -7.5f), obstaculo);
        Pilar("Pilar4", obst1, new Vector3(-7f, 0.75f, 8f), obstaculo);

        // ---------- Puerta + marco ----------
        var conexion = new GameObject("Conexion").transform;
        Caja("Marco_Izq", conexion, new Vector3(-1.75f, 0.5f, 10f), new Vector3(0.5f, 3f, 0.8f), marco);
        Caja("Marco_Der", conexion, new Vector3(1.75f, 0.5f, 10f), new Vector3(0.5f, 3f, 0.8f), marco);
        var puertaGO = Caja("Puerta", conexion, new Vector3(0f, 1f, 10f), new Vector3(3f, 2f, 0.4f), puertaMat);
        var puerta = puertaGO.AddComponent<Puerta>();

        // ---------- Pasarela ----------
        Caja("Pasarela_Piso", conexion, new Vector3(0f, -0.1f, 15f), new Vector3(3.2f, 0.2f, 10.4f), pasarela);
        Caja("Baranda_Izq", conexion, new Vector3(-1.75f, 0.4f, 15f), new Vector3(0.3f, 0.8f, 9.5f), marco);
        Caja("Baranda_Der", conexion, new Vector3(1.75f, 0.4f, 15f), new Vector3(0.3f, 0.8f, 9.5f), marco);
        var fondoAbismo = GameObject.CreatePrimitive(PrimitiveType.Plane);
        fondoAbismo.name = "Abismo";
        fondoAbismo.transform.SetParent(conexion);
        fondoAbismo.transform.position = new Vector3(0f, -4f, 15f);
        fondoAbismo.transform.localScale = new Vector3(10f, 1f, 10f);
        fondoAbismo.GetComponent<Renderer>().sharedMaterial = abismo;
        Object.DestroyImmediate(fondoAbismo.GetComponent<Collider>());

        // ---------- ZONA 2 ----------
        var zona2 = new GameObject("Zona2").transform;
        var suelo2GO = GameObject.CreatePrimitive(PrimitiveType.Plane);
        suelo2GO.name = "Suelo_Zona2";
        suelo2GO.transform.SetParent(zona2);
        suelo2GO.transform.position = new Vector3(0f, 0f, 30f);
        suelo2GO.transform.localScale = new Vector3(2f, 1f, 2f);
        suelo2GO.GetComponent<Renderer>().sharedMaterial = suelo2;

        var paredes2 = new GameObject("Paredes_Zona2").transform;
        paredes2.SetParent(zona2);
        Caja("Pared_Oeste", paredes2, new Vector3(-10f, 0f, 30f), new Vector3(0.5f, 2f, 20.5f), paredZ2);
        Caja("Pared_Este", paredes2, new Vector3(10f, 0f, 30f), new Vector3(0.5f, 2f, 20.5f), paredZ2);
        Caja("Pared_Norte", paredes2, new Vector3(0f, 0f, 40f), new Vector3(20.5f, 2f, 0.5f), paredZ2);
        Caja("Pared_Sur_Izq", paredes2, new Vector3(-5.875f, 0f, 20f), new Vector3(8.75f, 2f, 0.5f), paredZ2);
        Caja("Pared_Sur_Der", paredes2, new Vector3(5.875f, 0f, 20f), new Vector3(8.75f, 2f, 0.5f), paredZ2);

        var obst2 = new GameObject("Obstaculos_Zona2").transform;
        obst2.SetParent(zona2);
        var barrera1 = Caja("Barrera_Movil_X", obst2, new Vector3(0f, 0.5f, 25f), new Vector3(4f, 1f, 0.6f), obstaculoMovil);
        HacerMovil(barrera1, new Vector3(5.5f, 0f, 0f), 0.35f);
        var barrera2 = Caja("Barrera_Movil_Z", obst2, new Vector3(-5.5f, 0.5f, 35.5f), new Vector3(0.6f, 1f, 3f), obstaculoMovil);
        HacerMovil(barrera2, new Vector3(0f, 0f, 2f), 0.45f);
        Pilar("Eje_Molinete", obst2, new Vector3(0f, 0.6f, 31f), marco).transform.localScale = new Vector3(0.9f, 0.6f, 0.9f);
        var molinete = Caja("Molinete", obst2, new Vector3(0f, 0.5f, 31f), new Vector3(8f, 0.6f, 0.6f), obstaculoMovil);
        var rbMol = molinete.AddComponent<Rigidbody>();
        rbMol.isKinematic = true;
        rbMol.interpolation = RigidbodyInterpolation.Interpolate;
        molinete.AddComponent<ObstaculoGiratorio>().gradosPorSegundo = 50f;
        Caja("Bloque_Este", obst2, new Vector3(6f, 0.5f, 34f), new Vector3(2f, 1f, 2f), obstaculo);
        Caja("Muro_Oeste", obst2, new Vector3(-8.4f, 0.5f, 31f), new Vector3(2.5f, 1f, 0.6f), obstaculo);

        // Trigger de entrada a la zona 2 + punto de reaparicion
        var triggerGO = new GameObject("Trigger_Zona2");
        triggerGO.transform.SetParent(zona2);
        triggerGO.transform.position = new Vector3(0f, 1f, 30.5f);
        var bc = triggerGO.AddComponent<BoxCollider>();
        bc.isTrigger = true;
        bc.size = new Vector3(19f, 2f, 19f);
        var spawn = new GameObject("PuntoReaparicion_Zona2").transform;
        spawn.SetParent(zona2);
        spawn.position = new Vector3(0f, 0.5f, 21.5f);
        var zt = triggerGO.AddComponent<ZonaTrigger>();
        zt.numeroZona = 2;
        zt.puntoReaparicion = spawn;

        // ---------- Prefab moneda ----------
        var prefab = CrearPrefabMoneda(oro, oroOscuro);
        var monedas1 = new GameObject("Monedas_Zona1").transform;
        int i = 1;
        foreach (var p in posMonedasZona1) Moneda(prefab, monedas1, p, i++);
        var monedas2 = new GameObject("Monedas_Zona2").transform;
        Vector3[] posZ2 = {
            new Vector3(-7f, 0.65f, 23f), new Vector3(7f, 0.65f, 23f),
            new Vector3(-5f, 0.65f, 28.5f), new Vector3(6f, 0.65f, 30f),
            new Vector3(0f, 0.65f, 36.5f), new Vector3(-8f, 0.65f, 38f),
            new Vector3(8f, 0.65f, 37.5f), new Vector3(3f, 0.65f, 38.5f) };
        i = 1;
        foreach (var p in posZ2) Moneda(prefab, monedas2, p, i++);

        // ---------- UI ----------
        var ui = CrearUI();

        // ---------- GameManager ----------
        var gmGO = new GameObject("GameManager");
        var temporizador = gmGO.AddComponent<Temporizador>();
        temporizador.textoTiempo = ui.tiempo;
        var gm = gmGO.AddComponent<GameManager>();
        gm.monedasZona1 = monedas1;
        gm.monedasZona2 = monedas2;
        gm.jugador = movimiento;
        gm.puerta = puerta;
        gm.temporizador = temporizador;
        gm.textoMonedas = ui.monedas;
        gm.textoObjetivo = ui.objetivo;
        gm.textoAviso = ui.aviso;
        gm.grupoAviso = ui.grupoAviso;
        gm.panelVictoria = ui.panelVictoria;
        gm.textoVictoria = ui.victoria;
        gm.textoDetalleVictoria = ui.detalle;

        EditorSceneManager.MarkSceneDirty(escena);
        EditorSceneManager.SaveScene(escena);
        AssetDatabase.SaveAssets();
        Debug.Log("[ConstructorNivel] Nivel construido OK");
    }

    // ================= Helpers de geometria =================

    static GameObject Caja(string nombre, Transform padre, Vector3 pos, Vector3 escala, Material mat)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = nombre;
        go.transform.SetParent(padre);
        go.transform.position = pos;
        go.transform.localScale = escala;
        go.GetComponent<Renderer>().sharedMaterial = mat;
        go.isStatic = true;
        return go;
    }

    static GameObject Pilar(string nombre, Transform padre, Vector3 pos, Material mat)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        go.name = nombre;
        go.transform.SetParent(padre);
        go.transform.position = pos;
        go.transform.localScale = new Vector3(1.2f, 0.75f, 1.2f);
        go.GetComponent<Renderer>().sharedMaterial = mat;
        go.isStatic = true;
        return go;
    }

    static void HacerMovil(GameObject go, Vector3 desplazamiento, float velocidad)
    {
        go.isStatic = false;
        var rb = go.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        var om = go.AddComponent<ObstaculoMovil>();
        om.desplazamiento = desplazamiento;
        om.velocidad = velocidad;
    }

    static GameObject CrearPrefabMoneda(Material oro, Material borde)
    {
        var moneda = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        moneda.name = "Moneda";
        moneda.tag = "Coleccionable";
        moneda.transform.rotation = Quaternion.Euler(90f, 0f, 0f); // de canto, como moneda parada
        moneda.transform.localScale = new Vector3(0.8f, 0.05f, 0.8f);
        moneda.GetComponent<Renderer>().sharedMaterial = borde;
        Object.DestroyImmediate(moneda.GetComponent<Collider>());
        var col = moneda.AddComponent<BoxCollider>();
        col.isTrigger = true;
        col.size = new Vector3(1.2f, 6f, 1.2f);
        var rb = moneda.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;
        moneda.AddComponent<Rotador>();

        // Cara interior en relieve (mas clara) para que parezca acuñada
        var cara = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        cara.name = "Cara";
        Object.DestroyImmediate(cara.GetComponent<Collider>());
        cara.transform.SetParent(moneda.transform, false);
        cara.transform.localScale = new Vector3(0.78f, 1.25f, 0.78f);
        cara.GetComponent<Renderer>().sharedMaterial = oro;

        var prefab = PrefabUtility.SaveAsPrefabAsset(moneda, RutaPrefab);
        Object.DestroyImmediate(moneda);
        return prefab;
    }

    static void Moneda(GameObject prefab, Transform padre, Vector3 pos, int n)
    {
        var m = (GameObject)PrefabUtility.InstantiatePrefab(prefab, padre);
        m.name = "Moneda " + n;
        m.transform.position = pos;
    }

    // ================= Materiales =================

    static Material Mat(string nombre, Color color, float metal, float suavidad, Color? emision = null)
    {
        string ruta = RutaMateriales + nombre + ".mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(ruta);
        if (m == null)
        {
            m = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(m, ruta);
        }
        Configurar(m, color, metal, suavidad, emision);
        return m;
    }

    static void Configurar(Material m, Color color, float metal, float suavidad, Color? emision = null)
    {
        m.SetColor("_BaseColor", color);
        m.SetFloat("_Metallic", metal);
        m.SetFloat("_Smoothness", suavidad);
        if (emision.HasValue)
        {
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", emision.Value);
            m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
        }
        EditorUtility.SetDirty(m);
    }

    // ================= UI =================

    class RefsUI
    {
        public TMP_Text monedas, tiempo, objetivo, aviso, victoria, detalle;
        public CanvasGroup grupoAviso;
        public GameObject panelVictoria;
    }

    static RefsUI CrearUI()
    {
        var r = new RefsUI();
        var sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        var knob = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");
        var panelColor = new Color(0.05f, 0.07f, 0.12f, 0.75f);
        var dorado = new Color(1f, 0.82f, 0.25f);

        var canvasGO = new GameObject("Canvas HUD", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasGO.layer = LayerMask.NameToLayer("UI");
        canvasGO.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGO.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;
        var canvas = canvasGO.transform;

        // Panel monedas (arriba-izquierda)
        var pm = Panel("Panel Monedas", canvas, new Vector2(0, 1), new Vector2(0, 1), new Vector2(30, -30), new Vector2(340, 110), sprite, panelColor);
        var icono = Panel("Icono Moneda", pm, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(20, 0), new Vector2(70, 70), knob, dorado);
        icono.pivot = new Vector2(0, 0.5f); icono.anchoredPosition = new Vector2(20, 0);
        Texto("Etiqueta Monedas", pm, "MONEDAS", 22, new Color(1, 1, 1, 0.7f), TextAlignmentOptions.Left, new Vector2(110, -14), new Vector2(210, 30), FontStyles.Bold);
        r.monedas = Texto("Texto Monedas", pm, "0 / 0", 52, dorado, TextAlignmentOptions.Left, new Vector2(110, -40), new Vector2(220, 60), FontStyles.Bold);

        // Panel tiempo (arriba-derecha)
        var pt = Panel("Panel Tiempo", canvas, new Vector2(1, 1), new Vector2(1, 1), new Vector2(-30, -30), new Vector2(300, 110), sprite, panelColor);
        pt.pivot = new Vector2(1, 1); pt.anchoredPosition = new Vector2(-30, -30);
        Texto("Etiqueta Tiempo", pt, "TIEMPO", 22, new Color(1, 1, 1, 0.7f), TextAlignmentOptions.Left, new Vector2(28, -14), new Vector2(250, 30), FontStyles.Bold);
        r.tiempo = Texto("Texto Tiempo", pt, "00:00.0", 52, Color.white, TextAlignmentOptions.Left, new Vector2(28, -40), new Vector2(250, 60), FontStyles.Bold);

        // Objetivo (arriba-centro)
        var po = Panel("Panel Objetivo", canvas, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -30), new Vector2(820, 64), sprite, panelColor);
        po.pivot = new Vector2(0.5f, 1); po.anchoredPosition = new Vector2(0, -30);
        r.objetivo = Texto("Texto Objetivo", po, "", 28, Color.white, TextAlignmentOptions.Center, Vector2.zero, Vector2.zero, FontStyles.Normal);
        Estirar(r.objetivo.rectTransform);

        // Aviso central temporal
        var pa = Panel("Panel Aviso", canvas, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 220), new Vector2(1100, 90), sprite, new Color(0.05f, 0.07f, 0.12f, 0.8f));
        pa.pivot = new Vector2(0.5f, 0.5f); pa.anchoredPosition = new Vector2(0, 220);
        r.grupoAviso = pa.gameObject.AddComponent<CanvasGroup>();
        r.grupoAviso.blocksRaycasts = false;
        r.aviso = Texto("Texto Aviso", pa, "", 38, dorado, TextAlignmentOptions.Center, Vector2.zero, Vector2.zero, FontStyles.Bold);
        Estirar(r.aviso.rectTransform);

        // Ayuda de controles (abajo-izquierda)
        var pc = Panel("Panel Controles", canvas, Vector2.zero, Vector2.zero, Vector2.zero, new Vector2(470, 50), sprite, panelColor);
        pc.pivot = Vector2.zero; pc.anchoredPosition = new Vector2(30, 24);
        var ayuda = Texto("Texto Controles", pc, "WASD / Flechas: mover     R: reiniciar", 24, new Color(1, 1, 1, 0.85f), TextAlignmentOptions.Center, Vector2.zero, Vector2.zero, FontStyles.Normal);
        Estirar(ayuda.rectTransform);

        // Panel de victoria (oculto al inicio, se activa por codigo)
        var pv = Panel("Panel Victoria", canvas, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, null, new Color(0, 0, 0, 0.7f));
        Estirar(pv);
        var tarjeta = Panel("Tarjeta", pv, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1200, 420), sprite, new Color(0.07f, 0.1f, 0.2f, 0.97f));
        tarjeta.pivot = new Vector2(0.5f, 0.5f); tarjeta.anchoredPosition = Vector2.zero;
        var borde = Panel("Franja", tarjeta, new Vector2(0, 1), new Vector2(1, 1), Vector2.zero, new Vector2(0, 10), null, dorado);
        borde.pivot = new Vector2(0.5f, 1); borde.offsetMin = new Vector2(0, -10); borde.offsetMax = Vector2.zero;
        r.victoria = Texto("Texto Victoria", tarjeta, "¡Ganaste! Monedas recolectadas: 0", 62, dorado, TextAlignmentOptions.Center, Vector2.zero, Vector2.zero, FontStyles.Bold);
        var vrt = r.victoria.rectTransform;
        vrt.anchorMin = new Vector2(0, 0.5f); vrt.anchorMax = new Vector2(1, 1); vrt.offsetMin = new Vector2(30, 0); vrt.offsetMax = new Vector2(-30, -20);
        r.detalle = Texto("Texto Detalle", tarjeta, "", 42, Color.white, TextAlignmentOptions.Center, Vector2.zero, Vector2.zero, FontStyles.Normal);
        var drt = r.detalle.rectTransform;
        drt.anchorMin = new Vector2(0, 0); drt.anchorMax = new Vector2(1, 0.5f); drt.offsetMin = new Vector2(30, 30); drt.offsetMax = new Vector2(-30, 0);
        r.panelVictoria = pv.gameObject;
        pv.gameObject.SetActive(false);

        return r;
    }

    static RectTransform Panel(string nombre, Transform padre, Vector2 aMin, Vector2 aMax, Vector2 pos, Vector2 tam, Sprite sprite, Color color)
    {
        var go = new GameObject(nombre, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.layer = LayerMask.NameToLayer("UI");
        var rt = go.GetComponent<RectTransform>();
        rt.SetParent(padre, false);
        rt.anchorMin = aMin; rt.anchorMax = aMax; rt.pivot = new Vector2(0, 1);
        rt.anchoredPosition = pos; rt.sizeDelta = tam;
        var img = go.GetComponent<Image>();
        img.color = color;
        img.raycastTarget = false;
        if (sprite != null) { img.sprite = sprite; img.type = Image.Type.Sliced; }
        return rt;
    }

    static TMP_Text Texto(string nombre, Transform padre, string texto, float tam, Color color, TextAlignmentOptions alin, Vector2 pos, Vector2 size, FontStyles estilo)
    {
        var go = new GameObject(nombre, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        go.layer = LayerMask.NameToLayer("UI");
        var rt = go.GetComponent<RectTransform>();
        rt.SetParent(padre, false);
        rt.anchorMin = rt.anchorMax = new Vector2(0, 1); rt.pivot = new Vector2(0, 1);
        rt.anchoredPosition = pos; rt.sizeDelta = size;
        var t = go.GetComponent<TextMeshProUGUI>();
        t.text = texto; t.fontSize = tam; t.color = color; t.alignment = alin; t.fontStyle = estilo;
        t.raycastTarget = false;
        t.textWrappingMode = TextWrappingModes.NoWrap;
        return t;
    }

    static void Estirar(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
    }
}

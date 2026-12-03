using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Menu "A3 > Montar cena do Quarto Gamer".
/// Monta a cena a partir do FBX exportado do Blender: colisores, jogador, luzes,
/// as 6 interações e a interface. Pode rodar de novo sempre que o FBX mudar.
/// </summary>
public static class A3SceneBuilder
{
    [MenuItem("A3/Montar cena do Quarto Gamer")]
    public static void Build()
    {
        // ------------------------------------------------ 1. encontrar e configurar o FBX
        string fbxPath = AssetDatabase.FindAssets("QuartoGamer t:Model")
            .Select(AssetDatabase.GUIDToAssetPath)
            .FirstOrDefault(p => p.EndsWith("QuartoGamer.fbx"));
        if (fbxPath == null) { EditorUtility.DisplayDialog("A3", "Não encontrei QuartoGamer.fbx em Assets.", "OK"); return; }
        string baseDir = fbxPath.Substring(0, fbxPath.LastIndexOf("/Modelos/"));

        var importer = (ModelImporter)AssetImporter.GetAtPath(fbxPath);
        if (!importer.addCollider || !importer.bakeAxisConversion || importer.importLights || importer.importCameras)
        {
            importer.addCollider = true;          // cria um Mesh Collider para cada malha
            importer.bakeAxisConversion = true;   // corrige Z para cima (Blender) -> Y para cima (Unity)
            importer.importLights = false;
            importer.importCameras = false;
            importer.SaveAndReimport();
        }

        // ------------------------------------------------ 2. cena nova com o modelo
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var room = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(fbxPath));
        PrefabUtility.UnpackPrefabInstance(room, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
        room.name = "QuartoGamer";
        foreach (var r in room.GetComponentsInChildren<Renderer>())
            r.shadowCastingMode = ShadowCastingMode.TwoSided;

        Bounds roomB = BoundsOf(Find(room, "Piso_Paredes"));
        Vector3 center = roomB.center;
        float floorY = roomB.min.y;
        var glass = Find(room, "Vidro_Janela");
        glass.GetComponent<Renderer>().enabled = false; // vidro invisível, mas continua com colisão

        // ------------------------------------------------ 3. materiais "ligado" e "desligado"
        string matDir = EnsureFolder(baseDir, "MateriaisGerados");
        string tex = baseDir + "/Texturas/";
        Material telaJogo = Unlit(matDir, "Tela_Jogo_Ligada", Color.white, Tex(tex + "tela_jogo.png"));
        Material telaCodigo = Unlit(matDir, "Tela_Codigo_Ligada", Color.white, Tex(tex + "tela_codigo.png"));
        Material telaVideo = Unlit(matDir, "Tela_Video_Ligada", Color.white, Tex(tex + "tela_video.png"));
        Material telaOff = Unlit(matDir, "Tela_Desligada", new Color(0.02f, 0.02f, 0.03f), null);
        Material lampOn = Unlit(matDir, "Luminaria_Acesa", new Color(1f, 0.96f, 0.85f), null);
        Material lampOff = Unlit(matDir, "Luminaria_Apagada", new Color(0.55f, 0.55f, 0.55f), null);
        Material ledOn = Unlit(matDir, "LED_Ligado", new Color(1f, 0.3f, 0.75f), null);
        Material ledOff = Unlit(matDir, "LED_Desligado", new Color(0.3f, 0.3f, 0.32f), null);
        Material neon = Unlit(matDir, "Neon_Aceso", new Color(1f, 0.25f, 0.75f), null);

        // ------------------------------------------------ 4. luzes
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.08f, 0.08f, 0.11f);
        RenderSettings.skybox = AssetDatabase.GetBuiltinExtraResource<Material>("Default-Skybox.mat");

        var sun = NewLight("Sol", LightType.Directional, new Color(1f, 0.97f, 0.92f), 1.6f, 0f);
        Vector3 outward = Flat(BoundsOf(glass).center - center).normalized;
        sun.transform.rotation = Quaternion.LookRotation(-outward * 0.8f + Vector3.down * 0.6f); // entra pela janela
        sun.shadows = LightShadows.Soft;

        var teto = NewLight("Luz_Teto", LightType.Point, new Color(1f, 0.93f, 0.82f), 3.2f, 9f);
        teto.transform.position = Find(room, "A3_LuzTeto_Pos").transform.position;
        teto.shadows = LightShadows.Soft;

        Vector3 monPos = BoundsOf(Find(room, "Monitor_Centro")).center;
        var monLight = NewLight("Luz_Monitores", LightType.Point, new Color(0.55f, 0.75f, 1f), 0.9f, 2.6f);
        monLight.transform.position = monPos + Flat(center - monPos).normalized * 0.5f;

        Bounds ledB = BoundsOf(Find(room, "A3_LED_Mesa"));
        var ledLight = NewLight("Luz_LED", LightType.Point, new Color(1f, 0.3f, 0.75f), 1.5f, 3f);
        ledLight.transform.position = ledB.center + Flat(center - ledB.center).normalized * 0.3f;

        var neonPlate = Find(room, "A3_Neon_Placa");
        Bounds neonB = BoundsOf(neonPlate);
        var neonLight = NewLight("Luz_Neon", LightType.Point, new Color(1f, 0.3f, 0.75f), 1.2f, 3.2f);
        neonLight.transform.position = neonB.center + Flat(center - neonB.center).normalized * 0.45f;
        foreach (var r in Renderers(Find(room, "A3_Neon"))) r.sharedMaterial = neon; // neon sempre aceso

        // ------------------------------------------------ 5. as 6 interações
        // 5.1 interruptor -> luz do quarto
        var luz = Find(room, "A3_Interruptor").AddComponent<ToggleInteractable>();
        luz.promptWhenOn = "Apagar a luz"; luz.promptWhenOff = "Acender a luz";
        luz.targets = Renderers(Find(room, "A3_Luminaria"));
        luz.materialNameKeys = new[] { "Luz_Luminaria" };
        luz.onMaterials = new[] { lampOn }; luz.offMaterial = lampOff;
        luz.lights = new[] { teto };
        luz.controlsAmbient = true;
        luz.questId = "luz";

        // 5.2 controle branco -> fitas de LED
        var led = Find(room, "A3_ControleLED").AddComponent<ToggleInteractable>();
        led.promptWhenOn = "Desligar o LED"; led.promptWhenOff = "Ligar o LED";
        led.targets = room.GetComponentsInChildren<Renderer>().Where(r => r.name.StartsWith("A3_LED_")).ToArray();
        led.materialNameKeys = new[] { "LED_Fita" };
        led.onMaterials = new[] { ledOn }; led.offMaterial = ledOff;
        led.lights = new[] { ledLight };
        led.questId = "led";

        // 5.3 monitores -> computador
        var pc = Find(room, "Monitores_Teclado").AddComponent<ToggleInteractable>();
        pc.promptWhenOn = "Desligar o computador"; pc.promptWhenOff = "Ligar o computador";
        pc.targets = Renderers(Find(room, "Monitores_Teclado"));
        pc.materialNameKeys = new[] { "Tela_Jogo", "Tela_Codigo", "Tela_Video" };
        pc.onMaterials = new[] { telaJogo, telaCodigo, telaVideo }; pc.offMaterial = telaOff;
        pc.lights = new[] { monLight };
        pc.questId = "computador";

        // 5.4 cadeira gamer
        Bounds chairB = BoundsOf(Find(room, "Cadeira"));
        var chair = Find(room, "Cadeira").AddComponent<SeatInteractable>();
        chair.seatName = "cadeira";
        chair.eyePosition = new Vector3(chairB.center.x, floorY + 1.2f, chairB.center.z);
        chair.lookAt = monPos;
        chair.questId = "cadeira";

        // 5.5 pufe
        Bounds pufeB = BoundsOf(Find(room, "A3_Pufe"));
        var pufe = Find(room, "A3_Pufe").AddComponent<SeatInteractable>();
        pufe.seatName = "pufe";
        pufe.eyePosition = new Vector3(pufeB.center.x, floorY + 0.95f, pufeB.center.z);
        pufe.lookAt = monPos;
        pufe.questId = "pufe";

        // 5.6 persiana
        Find(room, "Persiana").AddComponent<BlindsToggle>();

        // ------------------------------------------------ 6. jogador em primeira pessoa
        var player = new GameObject("Jogador");
        player.transform.position = Find(room, "A3_Spawn").transform.position + Vector3.up * 0.05f;
        player.transform.rotation = Quaternion.LookRotation(Flat(BoundsOf(Find(room, "Mesa")).center - player.transform.position));
        var cc = player.AddComponent<CharacterController>();
        cc.height = 1.7f; cc.radius = 0.25f; cc.center = new Vector3(0, 0.85f, 0); cc.stepOffset = 0.25f;

        var camGO = new GameObject("Camera");
        camGO.tag = "MainCamera";
        camGO.transform.SetParent(player.transform, false);
        camGO.transform.localPosition = new Vector3(0, 1.6f, 0); // altura dos olhos
        var cam = camGO.AddComponent<Camera>();
        cam.nearClipPlane = 0.03f;
        cam.fieldOfView = 70f;
        camGO.AddComponent<AudioListener>();

        player.AddComponent<FirstPersonController>().cameraTransform = camGO.transform;
        var interactor = player.AddComponent<PlayerInteractor>();
        interactor.cam = cam;

        // ------------------------------------------------ 7. interface e objetivos
        var game = new GameObject("Jogo");
        var quests = game.AddComponent<QuestManager>();
        var hud = game.AddComponent<HUD>();
        hud.interactor = interactor;
        hud.quests = quests;

        // ------------------------------------------------ 8. salvar
        string scenePath = EnsureFolder(baseDir, "Cenas") + "/QuartoGamer.unity";
        EditorSceneManager.SaveScene(scene, scenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(scenePath, true) };
        Selection.activeGameObject = game;
        EditorUtility.DisplayDialog("A3", "Cena montada!\n\n1) Selecione 'Jogo' e coloque os nomes da equipe no HUD.\n2) Aperte Play e clique na tela.", "OK");
    }

    // ==================================================================== utilitários
    static GameObject Find(GameObject root, string name)
    {
        foreach (var t in root.GetComponentsInChildren<Transform>(true))
            if (t.name == name) return t.gameObject;
        throw new System.Exception("[A3] Objeto não encontrado no modelo: " + name);
    }

    static Renderer[] Renderers(GameObject go) { return go.GetComponentsInChildren<Renderer>(true); }

    static Bounds BoundsOf(GameObject go)
    {
        var rs = Renderers(go);
        Bounds b = rs[0].bounds;
        foreach (var r in rs) b.Encapsulate(r.bounds);
        return b;
    }

    static Vector3 Flat(Vector3 v) { v.y = 0; return v; }

    static Light NewLight(string name, LightType type, Color color, float intensity, float range)
    {
        var l = new GameObject(name).AddComponent<Light>();
        l.type = type; l.color = color; l.intensity = intensity;
        if (range > 0) l.range = range;
        return l;
    }

    static Texture2D Tex(string path) { return AssetDatabase.LoadAssetAtPath<Texture2D>(path); }

    static string EnsureFolder(string parent, string name)
    {
        string path = parent + "/" + name;
        if (!AssetDatabase.IsValidFolder(path)) AssetDatabase.CreateFolder(parent, name);
        return path;
    }

    // material que não depende de luz (telas, LEDs, neon, lâmpada)
    static Material Unlit(string dir, string name, Color color, Texture2D tex)
    {
        bool urp = GraphicsSettings.currentRenderPipeline != null;
        Shader sh = urp ? Shader.Find("Universal Render Pipeline/Unlit") : Shader.Find(tex != null ? "Unlit/Texture" : "Unlit/Color");
        var m = new Material(sh) { name = name };
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", color);
        if (m.HasProperty("_Color")) m.SetColor("_Color", color);
        if (tex != null)
        {
            if (m.HasProperty("_BaseMap")) m.SetTexture("_BaseMap", tex);
            if (m.HasProperty("_MainTex")) m.SetTexture("_MainTex", tex);
        }
        string path = dir + "/" + name + ".mat";
        AssetDatabase.DeleteAsset(path);
        AssetDatabase.CreateAsset(m, path);
        return m;
    }
}

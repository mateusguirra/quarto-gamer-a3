using UnityEngine;

/// <summary>
/// Interface na tela (OnGUI): mira, texto "[E] ação", lista de objetivos, mensagens
/// e tela inicial/pausa com os controles e os nomes da equipe.
/// </summary>
public class HUD : MonoBehaviour
{
    public string projectTitle = "Quarto Gamer";
    public string subtitle = "A3 • Computação Gráfica e Realidade Virtual • UNIFACS";
    [Tooltip("Coloque aqui os nomes dos integrantes da equipe")]
    public string[] team = { "Integrante 1", "Integrante 2", "Integrante 3" };

    public PlayerInteractor interactor;
    public QuestManager quests;

    bool showObjectives = true;
    GUIStyle box, title, text, center, prompt;
    Texture2D dark, white;

    void Update()
    {
        if (InputCompat.ToggleObjectives()) showObjectives = !showObjectives;
    }

    void Styles()
    {
        if (box != null) return;
        dark = MakeTex(new Color(0.05f, 0.05f, 0.09f, 0.82f));
        white = MakeTex(Color.white);
        box = new GUIStyle { normal = { background = dark } };
        title = new GUIStyle { fontSize = 46, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, normal = { textColor = new Color(1f, 0.45f, 0.8f) } };
        text = new GUIStyle { fontSize = 21, wordWrap = true, richText = true, normal = { textColor = Color.white } };
        center = new GUIStyle(text) { alignment = TextAnchor.MiddleCenter };
        prompt = new GUIStyle(center) { fontSize = 24, fontStyle = FontStyle.Bold };
    }

    static Texture2D MakeTex(Color c)
    {
        var t = new Texture2D(1, 1);
        t.SetPixel(0, 0, c);
        t.Apply();
        return t;
    }

    void OnGUI()
    {
        Styles();
        float k = Screen.height / 1080f;                       // escala para qualquer resolução
        GUI.matrix = Matrix4x4.Scale(new Vector3(k, k, 1));
        float W = Screen.width / k, H = 1080f;

        if (Cursor.lockState != CursorLockMode.Locked) { StartScreen(W); return; }

        // mira
        GUI.DrawTexture(new Rect(W / 2 - 3, H / 2 - 3, 6, 6), white);

        // texto de interação
        if (interactor.Current != null)
            Label(new Rect(W / 2 - 300, H / 2 + 40, 600, 52), "<color=#FFD54A>[E]</color> " + interactor.Current.Prompt, prompt);

        // objetivos
        if (showObjectives)
        {
            GUI.Box(new Rect(20, 20, 540, 70 + quests.steps.Count * 34), GUIContent.none, box);
            GUI.Label(new Rect(38, 30, 500, 30), "<b>Objetivos (" + quests.DoneCount() + "/" + quests.steps.Count + ")</b>  <size=16><color=#aaa>Tab esconde</color></size>", text);
            for (int i = 0; i < quests.steps.Count; i++)
            {
                var s = quests.steps[i];
                string line = s.done ? "<color=#5BE37D>[x]</color>  <color=#9a9a9a>" + s.text + "</color>" : "<color=#888>[  ]</color>  " + s.text;
                GUI.Label(new Rect(38, 66 + i * 34, 510, 32), line, text);
            }
        }

        // mensagens
        if (!string.IsNullOrEmpty(quests.Message) && Time.time < quests.MessageUntil)
            Label(new Rect(W / 2 - 450, H - 150, 900, 60), quests.Message, center);
    }

    void Label(Rect r, string s, GUIStyle st)
    {
        GUI.Box(r, GUIContent.none, box);
        GUI.Label(r, s, st);
    }

    void StartScreen(float W)
    {
        GUI.DrawTexture(new Rect(0, 0, W, 1080), dark);
        float cx = W / 2;
        GUI.Label(new Rect(cx - 600, 160, 1200, 70), projectTitle, title);
        GUI.Label(new Rect(cx - 600, 235, 1200, 34), subtitle, center);
        GUI.Label(new Rect(cx - 600, 340, 1200, 110),
            "<b>Controles</b>\nWASD — andar     Shift — correr     Espaço — pular / levantar\nMouse — olhar     E — interagir     Tab — objetivos     Esc — pausar", center);
        GUI.Label(new Rect(cx - 600, 490, 1200, 90), "<b>Equipe</b>\n" + string.Join("   •   ", team), center);
        GUI.Label(new Rect(cx - 600, 640, 1200, 50), "<b><color=#FFD54A>Clique na tela para começar</color></b>", prompt);
    }
}

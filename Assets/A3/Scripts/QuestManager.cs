using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Lista de objetivos da exploração e mensagens na tela.
/// Cada interação chama QuestManager.Complete("id") quando é usada.
/// </summary>
public class QuestManager : MonoBehaviour
{
    [System.Serializable]
    public class Step
    {
        public string id;
        public string text;
        [HideInInspector] public bool done;
    }

    public static QuestManager Instance { get; private set; }

    public List<Step> steps = new List<Step>
    {
        new Step { id = "luz",        text = "Acender a luz (interruptor ao lado da porta)" },
        new Step { id = "led",        text = "Ligar o LED (controle branco na mesa)" },
        new Step { id = "computador", text = "Ligar o computador" },
        new Step { id = "cadeira",    text = "Sentar na cadeira gamer" },
        new Step { id = "pufe",       text = "Sentar no pufe" },
        new Step { id = "persiana",   text = "Fechar ou abrir a persiana" },
    };

    public string Message { get; private set; }
    public float MessageUntil { get; private set; }

    void Awake() { Instance = this; }

    public static void Complete(string id)
    {
        if (Instance == null || string.IsNullOrEmpty(id)) return;
        foreach (var s in Instance.steps)
            if (s.id == id && !s.done)
            {
                s.done = true;
                ShowMessage("Objetivo concluído: " + s.text);
            }
        if (Instance.DoneCount() == Instance.steps.Count)
            ShowMessage("Parabéns! Você explorou todo o quarto.", 8f);
    }

    public static void ShowMessage(string text, float seconds = 4f)
    {
        if (Instance == null) return;
        Instance.Message = text;
        Instance.MessageUntil = Time.time + seconds;
    }

    public int DoneCount()
    {
        int n = 0;
        foreach (var s in steps) if (s.done) n++;
        return n;
    }
}

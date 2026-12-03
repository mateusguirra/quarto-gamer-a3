using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Liga/desliga com a tecla E. Usado na LUZ do quarto, no LED e no COMPUTADOR.
/// Ao ligar: troca o material "desligado" pelo "ligado" e acende as luzes da lista.
/// Os materiais são encontrados pelo nome que veio do Blender (ex.: "Tela_Jogo").
/// </summary>
public class ToggleInteractable : Interactable
{
    [Header("Textos")]
    public string promptWhenOn = "Desligar";
    public string promptWhenOff = "Ligar";

    [Header("O que muda")]
    public Renderer[] targets;            // objetos cujo material muda
    public string[] materialNameKeys;     // nome do material original (vem do Blender)
    public Material[] onMaterials;        // material ligado (mesma ordem dos nomes)
    public Material offMaterial;          // material desligado
    public Light[] lights;                // luzes que acendem/apagam

    [Header("Luz ambiente (só no interruptor do quarto)")]
    public bool controlsAmbient;
    public Color ambientOn = new Color(0.42f, 0.42f, 0.45f);
    public Color ambientOff = new Color(0.08f, 0.08f, 0.11f);

    [Header("Objetivo")]
    public string questId;

    bool isOn;
    readonly List<Slot> slots = new List<Slot>();
    struct Slot { public Renderer r; public int index; public int key; }

    public override string Prompt { get { return isOn ? promptWhenOn : promptWhenOff; } }

    void Start()
    {
        // guarda quais materiais de quais objetos serão trocados
        foreach (var r in targets)
        {
            var mats = r.sharedMaterials;
            for (int i = 0; i < mats.Length; i++)
                for (int k = 0; k < materialNameKeys.Length; k++)
                    if (mats[i] != null && mats[i].name.Contains(materialNameKeys[k]))
                        slots.Add(new Slot { r = r, index = i, key = k });
        }
        Apply(false); // tudo começa desligado
    }

    public override void Interact()
    {
        Apply(!isOn);
        QuestManager.Complete(questId);
    }

    void Apply(bool on)
    {
        isOn = on;
        foreach (var s in slots)
        {
            var mats = s.r.sharedMaterials;
            mats[s.index] = on ? onMaterials[s.key] : offMaterial;
            s.r.sharedMaterials = mats;
        }
        foreach (var l in lights) l.enabled = on;
        if (controlsAmbient) RenderSettings.ambientLight = on ? ambientOn : ambientOff;
    }
}

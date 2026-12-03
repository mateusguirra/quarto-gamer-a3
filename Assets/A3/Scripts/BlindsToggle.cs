using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Persiana: E fecha/abre girando cada lâmina em volta do próprio eixo comprido.
/// As lâminas começam abertas (na horizontal).
/// </summary>
public class BlindsToggle : Interactable
{
    public float closedAngle = 80f;   // quanto cada lâmina gira para fechar
    public float speed = 4f;
    public string questId = "persiana";

    class Slat { public Transform t; public Vector3 axis, center, startPos; public Quaternion startRot; }
    readonly List<Slat> slats = new List<Slat>();
    bool closed;
    float current;

    public override string Prompt { get { return closed ? "Abrir persiana" : "Fechar persiana"; } }

    void Start()
    {
        foreach (var r in GetComponentsInChildren<Renderer>())
        {
            Bounds b = r.bounds;
            // o eixo de giro é o lado mais comprido da lâmina
            Vector3 s = b.size;
            Vector3 axis = s.x >= s.y && s.x >= s.z ? Vector3.right : (s.z >= s.y ? Vector3.forward : Vector3.up);
            slats.Add(new Slat { t = r.transform, axis = axis, center = b.center, startPos = r.transform.position, startRot = r.transform.rotation });
        }
    }

    public override void Interact()
    {
        closed = !closed;
        QuestManager.Complete(questId);
    }

    void Update()
    {
        // aproxima o ângulo atual do ângulo alvo (animação suave)
        float target = closed ? closedAngle : 0f;
        current = Mathf.Lerp(current, target, Time.deltaTime * speed);
        foreach (var s in slats)
        {
            Quaternion q = Quaternion.AngleAxis(current, s.axis);
            s.t.SetPositionAndRotation(s.center + q * (s.startPos - s.center), q * s.startRot);
        }
    }
}

using UnityEngine;

/// <summary>
/// Lugar para sentar (cadeira gamer e pufe). E senta; Espaço ou WASD levanta.
/// Sentar = mover a câmera para a altura dos olhos sentado, olhando para um ponto.
/// </summary>
public class SeatInteractable : Interactable
{
    public string seatName = "cadeira";
    public Vector3 eyePosition;   // onde ficam os olhos sentado
    public Vector3 lookAt;        // para onde olha ao sentar
    public string questId;

    public override string Prompt { get { return "Sentar no(a) " + seatName; } }

    public override void Interact()
    {
        var player = FirstPersonController.Instance;
        if (player.IsSeated) return;
        player.SitDown(eyePosition, lookAt);
        QuestManager.Complete(questId);
        QuestManager.ShowMessage("Sentado. Espaço ou WASD para levantar.");
    }
}

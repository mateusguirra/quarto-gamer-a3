using UnityEngine;

/// <summary>
/// Base de tudo que pode ser usado com a tecla E.
/// O PlayerInteractor procura este componente no objeto mirado (ou em algum "pai" dele).
/// </summary>
public abstract class Interactable : MonoBehaviour
{
    /// <summary>Texto mostrado na tela, ex.: "Abrir porta".</summary>
    public abstract string Prompt { get; }

    public abstract void Interact();
}

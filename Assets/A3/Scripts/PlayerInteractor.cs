using UnityEngine;

/// <summary>
/// Lança um raio (raycast) do centro da câmera. Se acertar um objeto interativo,
/// mostra "[E] ..." na tela e executa a ação quando o jogador aperta E.
/// </summary>
public class PlayerInteractor : MonoBehaviour
{
    public Camera cam;
    public float reach = 2.6f;   // alcance do braço, em metros

    public Interactable Current { get; private set; }

    void Update()
    {
        Current = null;
        if (Cursor.lockState != CursorLockMode.Locked) return;

        Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f)); // centro da tela
        if (Physics.Raycast(ray, out RaycastHit hit, reach))
            Current = hit.collider.GetComponentInParent<Interactable>();

        if (Current != null && InputCompat.Interact())
            Current.Interact();
    }
}

using UnityEngine;
using UnityEngine.UI;

public class CambiarImagenAlCompletarPuzzle : MonoBehaviour
{
    [Header("Imagen Objetivo")]
    [Tooltip("Componente Image UI cuyo sprite cambiará al completarse el puzzle.")]
    [SerializeField] private Image imagenObjetivo;
    [Tooltip("Nuevo Sprite que se asignará al completar el puzzle.")]
    [SerializeField] private Sprite spriteAlCompletar;
    [Tooltip("Si está activo, ajusta el tamaño de la Image al tamaño nativo del nuevo Sprite.")]
    [SerializeField] private bool ajustarTamanoNativo = false;

    [Header("Filtro de Puzzle Específico (Opcional)")]
    [Tooltip("Si se especifica un ID, solo cambiará la imagen si coincide con este ID (o si se llama directamente sin filtro).")]
    [SerializeField] private string idPuzzleEspecifico = "";
    [Tooltip("Si está activo, comprueba en Start() si este puzzle ya estaba completado en GameManager.")]
    [SerializeField] private bool aplicarSiYaEstabaCompletado = true;

    private bool imagenAplicada = false;

    private void Awake()
    {
        if (imagenObjetivo == null)
        {
            imagenObjetivo = GetComponent<Image>();
        }
    }

    private void Start()
    {
        if (!aplicarSiYaEstabaCompletado || imagenAplicada) return;
        if (string.IsNullOrWhiteSpace(idPuzzleEspecifico)) return;

        if (GameManager.Instance != null && GameManager.Instance.EsPuzzleCompletado(idPuzzleEspecifico))
        {
            AplicarCambioImagen();
        }
    }

    public void CambiarImagen()
    {
        AplicarCambioImagen();
    }

    public void CambiarImagenSiCoincideID(string idPuzzleCompletado)
    {
        if (string.IsNullOrWhiteSpace(idPuzzleEspecifico) || idPuzzleCompletado == idPuzzleEspecifico)
        {
            AplicarCambioImagen();
        }
    }

    public void AplicarCambioImagen()
    {
        if (imagenObjetivo == null)
        {
            imagenObjetivo = GetComponent<Image>();
        }

        if (imagenObjetivo == null)
        {
            Debug.LogWarning($"[CambiarImagenAlCompletarPuzzle] No hay componente Image asignado en '{gameObject.name}'.", this);
            return;
        }

        if (spriteAlCompletar == null)
        {
            Debug.LogWarning($"[CambiarImagenAlCompletarPuzzle] No hay Sprite Al Completar asignado en '{gameObject.name}'.", this);
            return;
        }

        imagenObjetivo.sprite = spriteAlCompletar;
        imagenAplicada = true;

        if (ajustarTamanoNativo)
        {
            imagenObjetivo.SetNativeSize();
        }
    }
}
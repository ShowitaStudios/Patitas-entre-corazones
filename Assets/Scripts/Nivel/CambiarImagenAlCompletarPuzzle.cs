using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CambiarImagenAlCompletarPuzzle : MonoBehaviour
{
    private static readonly List<CambiarImagenAlCompletarPuzzle> todasLasInstancias = new List<CambiarImagenAlCompletarPuzzle>();

    [Header("Habitación")]
    [Tooltip("Identificador de la habitación a la que pertenece este ícono (ej: 'Habitacion_1').")]
    [SerializeField] private string idHabitacion = "";
    [Tooltip("Si está activo, oculta o limpia la imagen al inicio hasta que se active su habitación (o se complete el puzzle).")]
    [SerializeField] private bool ocultarAlIniciarSiNoEsHabitacionActiva = false;
    [Tooltip("Si está activo, desactiva el GameObject de la Image al ocultar; si está apagado, limpia el sprite o desactiva el componente.")]
    [SerializeField] private bool desactivarGameObjectAlOcultar = false;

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

    private Sprite spriteInicial;
    private Vector2 tamanoInicial;
    private bool puzzleResuelto = false;

    public string IdHabitacion => idHabitacion;
    public bool PuzzleResuelto => puzzleResuelto;

    private void OnEnable()
    {
        if (!todasLasInstancias.Contains(this))
        {
            todasLasInstancias.Add(this);
        }
    }

    private void OnDisable()
    {
        todasLasInstancias.Remove(this);
    }

    private void Awake()
    {
        AsegurarImagenObjetivo();

        if (imagenObjetivo != null)
        {
            spriteInicial = imagenObjetivo.sprite;
            tamanoInicial = imagenObjetivo.rectTransform.sizeDelta;
        }
    }

    private void Start()
    {
        if (aplicarSiYaEstabaCompletado && !string.IsNullOrWhiteSpace(idPuzzleEspecifico))
        {
            if (GameManager.Instance != null && GameManager.Instance.EsPuzzleCompletado(idPuzzleEspecifico))
            {
                puzzleResuelto = true;
                AplicarCambioImagen();
                return;
            }
        }

        if (ocultarAlIniciarSiNoEsHabitacionActiva && !puzzleResuelto)
        {
            OcultarIcono();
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
        AsegurarImagenObjetivo();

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

        puzzleResuelto = true;
        MostrarIcono();
    }

    public void MostrarIcono()
    {
        AsegurarImagenObjetivo();
        if (imagenObjetivo == null || !puzzleResuelto) return;

        if (desactivarGameObjectAlOcultar)
        {
            imagenObjetivo.gameObject.SetActive(true);
        }
        else
        {
            imagenObjetivo.enabled = true;
        }

        if (spriteAlCompletar != null)
        {
            imagenObjetivo.sprite = spriteAlCompletar;
        }

        if (ajustarTamanoNativo && spriteAlCompletar != null)
        {
            imagenObjetivo.SetNativeSize();
        }
    }

    public void OcultarIcono()
    {
        AsegurarImagenObjetivo();
        if (imagenObjetivo == null) return;

        if (desactivarGameObjectAlOcultar)
        {
            imagenObjetivo.gameObject.SetActive(false);
        }
        else
        {
            imagenObjetivo.sprite = spriteInicial;
            imagenObjetivo.enabled = spriteInicial != null;
            if (ajustarTamanoNativo)
            {
                imagenObjetivo.rectTransform.sizeDelta = tamanoInicial;
            }
        }
    }

    public static void ActivarHabitacion(string nuevoIdHabitacion)
    {
        for (int i = 0; i < todasLasInstancias.Count; i++)
        {
            CambiarImagenAlCompletarPuzzle item = todasLasInstancias[i];
            if (item == null) continue;

            if (!string.IsNullOrWhiteSpace(nuevoIdHabitacion) && item.idHabitacion == nuevoIdHabitacion)
            {
                if (item.puzzleResuelto)
                {
                    item.MostrarIcono();
                }
                else
                {
                    item.OcultarIcono();
                }
            }
            else
            {
                item.OcultarIcono();
            }
        }
    }

    private void AsegurarImagenObjetivo()
    {
        if (imagenObjetivo == null)
        {
            imagenObjetivo = GetComponent<Image>();
        }
    }
}
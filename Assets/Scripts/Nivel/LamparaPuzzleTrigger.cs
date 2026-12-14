using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Collider))]
public class LamparaPuzzleTrigger : MonoBehaviour
{
    [Header("Detección")]
    [SerializeField] private string tagLampara = "Lampara";
    [Tooltip("Si está activo, cada lámpara solo se cuenta una vez.")]
    [SerializeField] private bool contarSoloUnaVezPorLampara = true;
    [Tooltip("Si está activo, el trigger se desactiva tras contar una lámpara.")]
    [SerializeField] private bool desactivarAlContar = false;

    [Header("Soltar Lámpara Automáticamente")]
    [Tooltip("Suelta la lámpara al entrar al trigger (desenparenta y habilita física).")]
    [SerializeField] private bool soltarLamparaAlEntrar = true;
    [Tooltip("Si queda vacío, deja la lámpara en la raíz de la escena al soltarla.")]
    [SerializeField] private Transform nuevoPadreAlSoltar;
    [Tooltip("Habilita isKinematic = false y useGravity = true en el Rigidbody al soltar.")]
    [SerializeField] private bool activarFisicaAlSoltar = true;

    [Header("Identificador y Progreso Global")]
    [Tooltip("ID único opcional para persistencia en GameManager (ej: 'Puzzle_Lampara_Sala1').")]
    [SerializeField] private string idUnicoPuzzle;
    [Tooltip("Marca si contar/completar este puzzle suma a los puzzles globales en LevelProgressManager.")]
    [SerializeField] private bool cuentaComoObjetivoNivel = true;
    [Tooltip("Si está activo, suma al progreso global solo al alcanzar lamparasNecesariasParaCompletar; si está desactivado, suma cada vez que entra una lámpara válida.")]
    [SerializeField] private bool sumarGlobalSoloAlCompletarPuzzle = false;

    [Header("Zona de Puzzles (Opcional)")]
    [Tooltip("Zona de puzzles a sumar. Si queda vacío, busca un PuzzleZonaTrigger en la escena.")]
    [SerializeField] private PuzzleZonaTrigger zonaObjetivo;
    [SerializeField] private bool mostrarProgresoEnUI = true;

    [Header("Al Completar el Puzzle")]
    [Tooltip("Cantidad de lámparas necesarias para considerar completado este puzzle.")]
    [Min(1)]
    [SerializeField] private int lamparasNecesariasParaCompletar = 1;
    [Tooltip("Si está activo, solo ejecuta el evento de completado una vez.")]
    [SerializeField] private bool ejecutarCompletadoSoloUnaVez = true;
    [Tooltip("Acciones que ocurren al completar el puzzle.")]
    [SerializeField] private UnityEvent alCompletarPuzzle;

    private readonly HashSet<int> lamparasContadas = new HashSet<int>();
    private int totalContadas = 0;
    private bool puzzleCompletado = false;
    private bool progresoGlobalRegistrado = false;

    private void Awake()
    {
        Collider col = GetComponent<Collider>();
        if (col != null && !col.isTrigger)
        {
            col.isTrigger = true;
        }

        if (zonaObjetivo == null)
        {
#if UNITY_2023_1_OR_NEWER
            zonaObjetivo = Object.FindFirstObjectByType<PuzzleZonaTrigger>(FindObjectsInactive.Include);
#else
            zonaObjetivo = Object.FindObjectOfType<PuzzleZonaTrigger>(true);
#endif
        }
    }

    private void Start()
    {
        if (!string.IsNullOrEmpty(idUnicoPuzzle) && GameManager.Instance != null)
        {
            if (GameManager.Instance.EsPuzzleCompletado(idUnicoPuzzle))
            {
                puzzleCompletado = true;
                progresoGlobalRegistrado = true;

                if (desactivarAlContar)
                {
                    gameObject.SetActive(false);
                }
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(tagLampara)) return;

        Transform objetoLampara = other.attachedRigidbody != null
            ? other.attachedRigidbody.transform
            : other.transform;

        int idObjeto = objetoLampara.gameObject.GetInstanceID();

        if (contarSoloUnaVezPorLampara && !lamparasContadas.Add(idObjeto))
        {
            return;
        }

        if (soltarLamparaAlEntrar)
        {
            SoltarLampara(objetoLampara);
        }

        if (zonaObjetivo == null)
        {
#if UNITY_2023_1_OR_NEWER
            zonaObjetivo = Object.FindFirstObjectByType<PuzzleZonaTrigger>(FindObjectsInactive.Include);
#else
            zonaObjetivo = Object.FindObjectOfType<PuzzleZonaTrigger>(true);
#endif
        }

        if (zonaObjetivo != null)
        {
            zonaObjetivo.RegistrarPuzzleZona(mostrarProgresoEnUI);
        }

        totalContadas++;

        if (!sumarGlobalSoloAlCompletarPuzzle)
        {
            RegistrarProgresoGlobal();
        }

        EvaluarCompletadoPuzzle();

        if (desactivarAlContar)
        {
            gameObject.SetActive(false);
        }
    }

    private void SoltarLampara(Transform lampara)
    {
        if (lampara == null) return;

        if (lampara.parent != null)
        {
            lampara.parent.SendMessage("SoltarObjeto", lampara.gameObject, SendMessageOptions.DontRequireReceiver);
            lampara.parent.SendMessage("Soltar", SendMessageOptions.DontRequireReceiver);
        }

        lampara.SendMessage("Soltar", SendMessageOptions.DontRequireReceiver);
        lampara.SetParent(nuevoPadreAlSoltar, true);

        if (activarFisicaAlSoltar)
        {
            Rigidbody rbLampara = lampara.GetComponent<Rigidbody>();
            if (rbLampara == null)
            {
                rbLampara = lampara.GetComponentInChildren<Rigidbody>();
            }

            if (rbLampara != null)
            {
                rbLampara.isKinematic = false;
                rbLampara.useGravity = true;
            }
        }
    }

    private void EvaluarCompletadoPuzzle()
    {
        if (ejecutarCompletadoSoloUnaVez && puzzleCompletado) return;

        if (totalContadas >= lamparasNecesariasParaCompletar)
        {
            puzzleCompletado = true;

            if (sumarGlobalSoloAlCompletarPuzzle)
            {
                RegistrarProgresoGlobal();
            }

            alCompletarPuzzle?.Invoke();
        }
    }

    private void RegistrarProgresoGlobal()
    {
        if (progresoGlobalRegistrado) return;
        progresoGlobalRegistrado = true;

        if (!string.IsNullOrEmpty(idUnicoPuzzle) && GameManager.Instance != null)
        {
            GameManager.Instance.RegistrarPuzzleCompletado(idUnicoPuzzle);
        }

        if (cuentaComoObjetivoNivel && LevelProgressManager.Instance != null)
        {
            LevelProgressManager.Instance.RegistrarPuzzleResuelto();
        }
    }
}
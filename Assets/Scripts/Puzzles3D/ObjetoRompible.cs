using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using FMODUnity;

[RequireComponent(typeof(Rigidbody))]
public class ObjetoRompible : MonoBehaviour
{
    [Header("Configuración de Fragilidad")]
    [SerializeField] private bool esRompible = true;
    [SerializeField] private float velocidadMinimaRuptura = 3.0f;

    [Header("Identificador para Persistencia")]
    [SerializeField] private string idUnicoObjeto;

    [Header("Progreso del Nivel")]
    [SerializeField] private bool cuentaComoObjetivoNivel = false;

    [Header("Zona de Puzzles (Opcional)")]
    [SerializeField] private PuzzleZonaTrigger zonaTriggerAsociada;

    [Header("Efectos al Romperse")]
    [SerializeField] private GameObject prefabObjetoRoto;
    [SerializeField] private StudioEventEmitter sonidoRuptura;

    [Header("Al Romperse")]
    [Min(0f)]
    [SerializeField] private float delayEventosAlRomperse = 0f;
    [SerializeField] private UnityEvent alRomperse;

    private Rigidbody rb;
    private bool yaSeRompio = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Start()
    {
        if (!string.IsNullOrEmpty(idUnicoObjeto) && GameManager.Instance != null)
        {
            if (GameManager.Instance.EsPuzzleCompletado(idUnicoObjeto))
            {
                Destroy(gameObject);
            }
        }
    }

    private void OnCollisionEnter(Collision colision)
    {
        if (!esRompible || yaSeRompio) return;

        if (colision.relativeVelocity.magnitude >= velocidadMinimaRuptura)
        {
            RomperObjeto();
        }
    }

    public void RomperObjeto()
    {
        if (yaSeRompio) return;
        yaSeRompio = true;

        if (!string.IsNullOrEmpty(idUnicoObjeto) && GameManager.Instance != null)
        {
            GameManager.Instance.RegistrarPuzzleCompletado(idUnicoObjeto);
        }

        if (cuentaComoObjetivoNivel && LevelProgressManager.Instance != null)
        {
            LevelProgressManager.Instance.RegistrarPuzzleResuelto();
        }

        if (zonaTriggerAsociada != null)
        {
            zonaTriggerAsociada.RegistrarPuzzleZona();
        }

        if (sonidoRuptura != null)
        {
            sonidoRuptura.Play();
        }

        if (prefabObjetoRoto != null)
        {
            Instantiate(prefabObjetoRoto, transform.position, transform.rotation);
        }

        if (delayEventosAlRomperse > 0f)
        {
            OcultarYDesactivarFisicas();
            StartCoroutine(EjecutarEventosConDelay());
        }
        else
        {
            alRomperse?.Invoke();
            Destroy(gameObject);
        }
    }

    private void OcultarYDesactivarFisicas()
    {
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
        }

        foreach (Collider col in GetComponentsInChildren<Collider>())
        {
            col.enabled = false;
        }

        foreach (Renderer rend in GetComponentsInChildren<Renderer>())
        {
            rend.enabled = false;
        }
    }

    private IEnumerator EjecutarEventosConDelay()
    {
        yield return new WaitForSeconds(delayEventosAlRomperse);
        alRomperse?.Invoke();
        Destroy(gameObject);
    }
}
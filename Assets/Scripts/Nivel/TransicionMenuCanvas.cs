using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(CanvasGroup))]
public class TransicionMenuCanvas : MonoBehaviour
{
    [Header("Referencias")]
    [Tooltip("Si queda vacío, toma el CanvasGroup de este mismo GameObject.")]
    [SerializeField] private CanvasGroup canvasGroup;
    [Tooltip("Texto opcional a mostrar al aparecer el canvas.")]
    [SerializeField] private TMP_Text textoPantalla;

    [Header("Tiempos de Transición")]
    [Tooltip("Duración del fade in en segundos.")]
    [Min(0.01f)]
    [SerializeField] private float duracionFadeIn = 1.0f;
    [Tooltip("Segundos de espera una vez que el alpha llega a 1.")]
    [Min(0f)]
    [SerializeField] private float esperaTrasAparecer = 3.0f;
    [Tooltip("Usa tiempo real para no depender de Time.timeScale.")]
    [SerializeField] private bool usarTiempoReal = true;

    [Header("Destino / Regreso al Menú")]
    [Tooltip("Nombre exacto de la escena del menú en Build Settings.")]
    [SerializeField] private string nombreEscenaMenu = "Menu";
    [Tooltip("Si está activo, carga la escena del menú al terminar la espera.")]
    [SerializeField] private bool cargarEscenaMenu = true;
    [Tooltip("Si está activo, inicia automáticamente al activar este objeto.")]
    [SerializeField] private bool iniciarAlActivar = false;

    [Header("Eventos Opcionales")]
    public UnityEvent onTerminarEsperaAntesDeMenu;

    private Coroutine rutinaTransicion;

    private void Awake()
    {
        AsegurarReferencias();
        PrepararEstadoInicial();
    }

    private void OnEnable()
    {
        if (iniciarAlActivar)
        {
            IniciarTransicion();
        }
    }

    private void AsegurarReferencias()
    {
        if (canvasGroup == null)
        {
            canvasGroup = GetComponent<CanvasGroup>();
        }

        if (textoPantalla == null)
        {
            textoPantalla = GetComponentInChildren<TMP_Text>(true);
        }
    }

    private void PrepararEstadoInicial()
    {
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
        }
    }

    public void IniciarTransicion()
    {
        AsegurarReferencias();

        if (rutinaTransicion != null)
        {
            StopCoroutine(rutinaTransicion);
        }

        gameObject.SetActive(true);
        rutinaTransicion = StartCoroutine(SecuenciaAparicionYMenu());
    }

    public void IniciarTransicionConTexto(string mensaje)
    {
        AsegurarReferencias();
        if (textoPantalla != null)
        {
            textoPantalla.text = mensaje;
        }
        IniciarTransicion();
    }

    private IEnumerator SecuenciaAparicionYMenu()
    {
        if (canvasGroup == null)
        {
            yield break;
        }

        canvasGroup.alpha = 0f;
        canvasGroup.blocksRaycasts = true;
        canvasGroup.interactable = true;

        float transcurrido = 0f;
        while (transcurrido < duracionFadeIn)
        {
            transcurrido += usarTiempoReal ? Time.unscaledDeltaTime : Time.deltaTime;
            float t = Mathf.Clamp01(transcurrido / duracionFadeIn);
            canvasGroup.alpha = t;
            yield return null;
        }

        canvasGroup.alpha = 1f;

        if (esperaTrasAparecer > 0f)
        {
            if (usarTiempoReal)
            {
                yield return new WaitForSecondsRealtime(esperaTrasAparecer);
            }
            else
            {
                yield return new WaitForSeconds(esperaTrasAparecer);
            }
        }

        onTerminarEsperaAntesDeMenu?.Invoke();

        if (restaurarCursorParaMenu())
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        if (cargarEscenaMenu && !string.IsNullOrWhiteSpace(nombreEscenaMenu))
        {
            SceneManager.LoadScene(nombreEscenaMenu);
        }

        rutinaTransicion = null;
    }

    private bool restaurarCursorParaMenu()
    {
        return true;
    }
}
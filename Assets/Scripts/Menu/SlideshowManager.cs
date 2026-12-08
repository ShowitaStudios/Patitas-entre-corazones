using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SlideshowManager : MonoBehaviour
{
    [Header("Configuración de Imágenes")]
    [SerializeField] private Image imagenDisplay;
    [SerializeField] private List<Sprite> listaSlides = new List<Sprite>();
    [SerializeField] private float tiempoPorSlide = 3.0f;

    [Header("Fade In / Fade Out")]
    [SerializeField] private CanvasGroup canvasGroupFade;
    [Min(0.01f)]
    [SerializeField] private float duracionFadeIn = 1.0f;
    [Min(0.01f)]
    [SerializeField] private float duracionFadeOut = 1.0f;
    [SerializeField] private bool usarTiempoReal = true;

    [Header("Escena de Destino")]
    [SerializeField] private string nombreEscenaJuego = "CasaCompletaTestScene";

    private int indiceActual = 0;
    private bool reproduciendo = false;

    private void Awake()
    {
        AsegurarCanvasGroup();

        if (canvasGroupFade != null)
        {
            canvasGroupFade.alpha = 0f;
        }
    }

    private void AsegurarCanvasGroup()
    {
        if (canvasGroupFade != null) return;

        if (imagenDisplay != null)
        {
            canvasGroupFade = imagenDisplay.GetComponent<CanvasGroup>();
        }

        if (canvasGroupFade == null)
        {
            canvasGroupFade = GetComponent<CanvasGroup>();
        }

        if (canvasGroupFade == null && imagenDisplay != null)
        {
            canvasGroupFade = imagenDisplay.gameObject.AddComponent<CanvasGroup>();
        }
    }

    private void Start()
    {
        if (listaSlides.Count > 0 && imagenDisplay != null)
        {
            StartCoroutine(EjecutarSlideshow());
        }
        else
        {
            Debug.LogWarning("[SlideshowManager] Faltan imágenes o el componente Image de UI no está asignado.");
            ContinuarAlJuego();
        }
    }

    private IEnumerator EjecutarSlideshow()
    {
        reproduciendo = true;

        if (listaSlides.Count > 0)
        {
            indiceActual = 0;
            imagenDisplay.sprite = listaSlides[0];
            yield return StartCoroutine(HacerFade(0f, 1f, duracionFadeIn));
            yield return StartCoroutine(Esperar(tiempoPorSlide));
        }

        for (int i = 1; i < listaSlides.Count; i++)
        {
            indiceActual = i;
            imagenDisplay.sprite = listaSlides[indiceActual];
            yield return StartCoroutine(Esperar(tiempoPorSlide));
        }

        yield return StartCoroutine(HacerFade(1f, 0f, duracionFadeOut));

        reproduciendo = false;
        ContinuarAlJuego();
    }

    private IEnumerator HacerFade(float alphaInicial, float alphaFinal, float duracion)
    {
        if (canvasGroupFade == null)
        {
            yield break;
        }

        canvasGroupFade.alpha = alphaInicial;

        float transcurrido = 0f;
        while (transcurrido < duracion)
        {
            transcurrido += usarTiempoReal ? Time.unscaledDeltaTime : Time.deltaTime;
            float t = Mathf.Clamp01(transcurrido / duracion);
            canvasGroupFade.alpha = Mathf.Lerp(alphaInicial, alphaFinal, t);
            yield return null;
        }

        canvasGroupFade.alpha = alphaFinal;
    }

    private IEnumerator Esperar(float segundos)
    {
        if (segundos <= 0f) yield break;

        if (usarTiempoReal)
        {
            yield return new WaitForSecondsRealtime(segundos);
        }
        else
        {
            yield return new WaitForSeconds(segundos);
        }
    }

    private void ContinuarAlJuego()
    {
        SceneManager.LoadScene(nombreEscenaJuego);
    }

    private void Update()
    {
        if (reproduciendo && (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0)))
        {
            // Aqui puedo poner uhh mas cosas
        }
    }
}
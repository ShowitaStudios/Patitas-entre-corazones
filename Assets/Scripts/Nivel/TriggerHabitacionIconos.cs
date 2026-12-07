using UnityEngine;

[RequireComponent(typeof(Collider))]
public class TriggerHabitacionIconos : MonoBehaviour
{
    [Header("Configuración de Habitación")]
    [Tooltip("Debe coincidir con el ID del Empty de esta habitación.")]
    [SerializeField] private string idHabitacion = "Habitacion_1";
    [SerializeField] private string tagJugador = "Player";
    [SerializeField] private bool activarAlEntrarTrigger = true;

    private void Reset()
    {
        Collider col = GetComponent<Collider>();
        if (col != null)
        {
            col.isTrigger = true;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!activarAlEntrarTrigger) return;

        if (!string.IsNullOrWhiteSpace(tagJugador) && !other.CompareTag(tagJugador))
        {
            return;
        }

        ActivarEstaHabitacion();
    }

    public void ActivarEstaHabitacion()
    {
        ContenedorIconosHabitacion.ActivarHabitacion(idHabitacion);
    }
}
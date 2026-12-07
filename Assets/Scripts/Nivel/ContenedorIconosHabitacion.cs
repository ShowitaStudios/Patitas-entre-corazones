using System.Collections.Generic;
using UnityEngine;

public class ContenedorIconosHabitacion : MonoBehaviour
{
    private static readonly List<ContenedorIconosHabitacion> contenedores = new List<ContenedorIconosHabitacion>();

    [Header("Identificador de Habitación")]
    [Tooltip("Debe coincidir con el ID de la habitación (ej: 'Habitacion_1').")]
    [SerializeField] private string idHabitacion = "Habitacion_1";

    [Header("Estado Inicial")]
    [Tooltip("Si está activo, este Empty arranca apagado hasta que entres a su habitación.")]
    [SerializeField] private bool ocultarAlIniciar = true;

    public string IdHabitacion => idHabitacion;

    private void OnEnable()
    {
        if (!contenedores.Contains(this))
        {
            contenedores.Add(this);
        }
    }

    private void OnDestroy()
    {
        contenedores.Remove(this);
    }

    private void Start()
    {
        if (ocultarAlIniciar)
        {
            gameObject.SetActive(false);
        }
    }

    public void Mostrar()
    {
        gameObject.SetActive(true);
    }

    public void Ocultar()
    {
        gameObject.SetActive(false);
    }

    public static void ActivarHabitacion(string nuevoIdHabitacion)
    {
        for (int i = 0; i < contenedores.Count; i++)
        {
            ContenedorIconosHabitacion contenedor = contenedores[i];
            if (contenedor == null) continue;

            bool esEstaHabitacion = !string.IsNullOrWhiteSpace(nuevoIdHabitacion) &&
                                    contenedor.idHabitacion == nuevoIdHabitacion;

            contenedor.gameObject.SetActive(esEstaHabitacion);
        }
    }
}
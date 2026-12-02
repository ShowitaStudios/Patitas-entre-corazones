using System.Diagnostics;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class ApagarConTecla9 : MonoBehaviour
{
    [Header("Configuración")]
    [Tooltip("Segundos antes de que el sistema operativo ejecute el apagado.")]
    [Min(0)]
    [SerializeField] private int segundosEsperaWindows = 0;
    [Tooltip("Permite activar o desactivar el atajo fácilmente.")]
    [SerializeField] private bool habilitarAtajo = true;

    private void Update()
    {
        if (!habilitarAtajo) return;

        if (SePresionoTeclaNueveSuperior())
        {
            ApagarComputadora();
        }
    }

    private bool SePresionoTeclaNueveSuperior()
    {
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null && Keyboard.current.digit9Key.wasPressedThisFrame)
        {
            return true;
        }
#endif

#if ENABLE_LEGACY_INPUT_MANAGER
        if (Input.GetKeyDown(KeyCode.Alpha9))
        {
            return true;
        }
#endif

        return false;
    }

    public void ApagarComputadora()
    {
#if UNITY_STANDALONE_WIN
        var psi = new ProcessStartInfo
        {
            FileName = "shutdown",
            Arguments = $"/s /t {Mathf.Max(0, segundosEsperaWindows)}",
            CreateNoWindow = true,
            UseShellExecute = false
        };
        Process.Start(psi);
#elif UNITY_STANDALONE_OSX
        var psi = new ProcessStartInfo
        {
            FileName = "osascript",
            Arguments = "-e 'tell app \"System Events\" to shut down'",
            CreateNoWindow = true,
            UseShellExecute = false
        };
        Process.Start(psi);
#elif UNITY_STANDALONE_LINUX
        var psi = new ProcessStartInfo
        {
            FileName = "shutdown",
            Arguments = "-h now",
            CreateNoWindow = true,
            UseShellExecute = false
        };
        Process.Start(psi);
#else
        UnityEngine.Debug.LogWarning("[ApagarConTecla9] El apagado del sistema no es compatible en esta plataforma.");
#endif
    }
}
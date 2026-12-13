using Proyecto.Compartido;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

namespace Proyecto.Emergencia
{
    /// <summary>
    /// Bloquea el acceso al ascensor durante una emergencia de incendio mediante NavMeshObstacle (carving)
    /// y muestra un aviso de seguridad al intentar usarlo con la tecla E.
    /// </summary>
    public class BloqueoAscensor : MonoBehaviour, IInteractuable
    {
        [Header("Referencias de bloqueo y aviso")]
        public NavMeshObstacle obstaculoAscensor;
        public GameObject barreraVisual;
        public TMP_Text textoAviso;

        [Header("Configuración")]
        public string mensajeAlerta = "PELIGRO: Ascensor bloqueado por incendio. Use las escaleras.";
        [SerializeField] bool activarConAlarma = true;
        [SerializeField] bool ocultarBarreraAlInicio = true;
        [SerializeField] float distanciaDeteccion = 3.5f;
        [SerializeField] float duracionAviso = 4f;

        bool bloqueoActivo;
        float ocultarEn;

        public string Indicacion => bloqueoActivo ? "Ascensor bloqueado por incendio [E]" : "[E] Usar ascensor";

        void Awake()
        {
            if (obstaculoAscensor != null)
            {
                obstaculoAscensor.carving = false;
                obstaculoAscensor.enabled = false;
            }
            if (barreraVisual != null && ocultarBarreraAlInicio)
                barreraVisual.SetActive(false);
            if (textoAviso != null)
                textoAviso.gameObject.SetActive(false);
        }

        void OnEnable()
        {
            if (activarConAlarma)
                Simulacro.AlAlarma += ActivarBloqueoIncendio;
        }

        void OnDisable()
        {
            if (activarConAlarma)
                Simulacro.AlAlarma -= ActivarBloqueoIncendio;
        }

        void Update()
        {
            if (textoAviso != null && textoAviso.gameObject.activeSelf && duracionAviso > 0f && Time.time >= ocultarEn)
                textoAviso.gameObject.SetActive(false);

            bool enEmergencia = bloqueoActivo || Simulacro.Fase == FaseSimulacro.Emergencia;
            if (!enEmergencia) return;

            var teclado = Keyboard.current;
            if (teclado != null && teclado.eKey.wasPressedThisFrame && JugadorCerca())
                MostrarMensajeSeguridad();
        }

        /// <summary>Activa el bloqueo físico/NavMesh del ascensor y la barrera visual ante incendio.</summary>
        public void ActivarBloqueoIncendio()
        {
            if (bloqueoActivo) return;
            bloqueoActivo = true;

            if (obstaculoAscensor != null)
            {
                obstaculoAscensor.enabled = true;
                obstaculoAscensor.carving = true;
            }

            if (barreraVisual != null)
                barreraVisual.SetActive(true);

            MostrarMensajeSeguridad();
        }

        public void Interactuar()
        {
            if (bloqueoActivo || Simulacro.Fase == FaseSimulacro.Emergencia)
                MostrarMensajeSeguridad();
        }

        void MostrarMensajeSeguridad()
        {
            if (textoAviso != null)
            {
                textoAviso.text = mensajeAlerta;
                textoAviso.gameObject.SetActive(true);
                ocultarEn = Time.time + duracionAviso;
            }
            Simulacro.Alerta(mensajeAlerta);
        }

        bool JugadorCerca()
        {
            if (distanciaDeteccion <= 0f) return true;
            var cam = Camera.main;
            if (cam == null) return true;
            return Vector3.Distance(cam.transform.position, transform.position) <= distanciaDeteccion;
        }
    }
}

using UnityEngine;

namespace Proyecto.Personajes
{
    public enum TipoAlertaPersona
    {
        Herido,
        Desorientado
    }

    /// <summary>
    /// Genera en tiempo de ejecución una flecha/diamante 3D emisivo sobre la cabeza de personas
    /// heridas o desorientadas para ubicarlas fácilmente entre el humo.
    /// </summary>
    public class IndicadorPersonaAlerta : MonoBehaviour
    {
        [Header("Clasificación y color emisivo")]
        [SerializeField] TipoAlertaPersona tipoAlerta = TipoAlertaPersona.Herido;
        [SerializeField] Color colorHerido = new Color(1f, 0.16f, 0.12f, 1f);
        [SerializeField] Color colorDesorientado = new Color(1f, 0.82f, 0.12f, 1f);
        [SerializeField] float intensidadEmision = 2.5f;

        [Header("Posición y animación")]
        [SerializeField] float alturaSobreCabeza = 2.35f;
        [SerializeField] float alturaDesmayado = 1.15f;
        [SerializeField] float escala = 0.28f;
        [SerializeField] float amplitudFlotacion = 0.14f;
        [SerializeField] float velocidadFlotacion = 2.6f;
        [SerializeField] float velocidadRotacion = 90f;

        [Header("Comportamiento")]
        [SerializeField] bool ocultarAlRescatar = true;

        GameObject indicador;
        Material materialEmisivo;
        Mesh mallaDiamante;
        Persona persona;
        float faseInicial;
        bool oculto;

        void Start()
        {
            persona = GetComponent<Persona>();
            if (persona != null)
            {
                if (persona.conducta == Conducta.Desorientada)
                    tipoAlerta = TipoAlertaPersona.Desorientado;
                else if (persona.conducta == Conducta.Herida)
                    tipoAlerta = TipoAlertaPersona.Herido;
            }

            faseInicial = Random.Range(0f, Mathf.PI * 2f);
            CrearIndicador();
        }

        void Update()
        {
            if (oculto || indicador == null) return;

            if (ocultarAlRescatar && persona != null && (persona.Siguiendo || persona.Fuera))
            {
                OcultarIndicador();
                return;
            }

            float alturaBase = (persona != null && persona.Desmayada) ? alturaDesmayado : alturaSobreCabeza;
            float desplazamiento = Mathf.Sin(Time.time * velocidadFlotacion + faseInicial) * amplitudFlotacion;

            indicador.transform.localPosition = new Vector3(0f, alturaBase + desplazamiento, 0f);
            indicador.transform.Rotate(Vector3.up, velocidadRotacion * Time.deltaTime, Space.World);
        }

        /// <summary>Apaga el indicador cuando la persona ya fue rescatada o guiada.</summary>
        public void OcultarIndicador()
        {
            oculto = true;
            if (indicador != null)
                indicador.SetActive(false);
        }

        /// <summary>Vuelve a mostrar el indicador y actualiza su color si cambió el tipo.</summary>
        public void MostrarIndicador()
        {
            oculto = false;
            if (indicador == null)
                CrearIndicador();
            else
                indicador.SetActive(true);
        }

        void CrearIndicador()
        {
            indicador = new GameObject("IndicadorAlerta3D");
            indicador.transform.SetParent(transform, false);
            indicador.transform.localPosition = new Vector3(0f, alturaSobreCabeza, 0f);
            indicador.transform.localScale = Vector3.one * escala;

            var filtro = indicador.AddComponent<MeshFilter>();
            mallaDiamante = CrearMallaFlechaDiamante();
            filtro.sharedMesh = mallaDiamante;

            var renderer = indicador.AddComponent<MeshRenderer>();
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;

            Color colorBase = tipoAlerta == TipoAlertaPersona.Herido ? colorHerido : colorDesorientado;
            materialEmisivo = CrearMaterialEmisivo(colorBase);
            renderer.sharedMaterial = materialEmisivo;
        }

        Material CrearMaterialEmisivo(Color color)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Universal Render Pipeline/Simple Lit");
            if (shader == null) shader = Shader.Find("Standard");
            if (shader == null) shader = Shader.Find("Sprites/Default");

            var mat = new Material(shader);
            mat.color = color;
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
            if (mat.HasProperty("_EmissionColor"))
            {
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", color * intensidadEmision);
            }
            return mat;
        }

        static Mesh CrearMallaFlechaDiamante()
        {
            // Diamante alargado hacia abajo (punta inferior marcada para señalar al personaje)
            Vector3[] vertices =
            {
                new Vector3(0f,  0.65f,  0f),   // 0: cima
                new Vector3(0f, -1.00f,  0f),   // 1: punta inferior
                new Vector3(0f,  0.15f,  0.5f), // 2: frente
                new Vector3(0.5f, 0.15f, 0f),   // 3: derecha
                new Vector3(0f,  0.15f, -0.5f), // 4: atrás
                new Vector3(-0.5f, 0.15f, 0f),  // 5: izquierda
            };

            int[] triangulos =
            {
                // Pirámide superior
                0, 2, 3,
                0, 3, 4,
                0, 4, 5,
                0, 5, 2,
                // Punta inferior hacia abajo
                1, 3, 2,
                1, 4, 3,
                1, 5, 4,
                1, 2, 5
            };

            var mesh = new Mesh { name = "MallaIndicadorAlerta" };
            mesh.vertices = vertices;
            mesh.triangles = triangulos;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        void OnDestroy()
        {
            if (materialEmisivo != null) Destroy(materialEmisivo);
            if (mallaDiamante != null) Destroy(mallaDiamante);
        }
    }
}

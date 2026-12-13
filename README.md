# Evacuación y Respuesta ante Incendios — Módulo 236 (FICCT)

Proyecto de simulación en primera persona desarrollado en **Unity 6 (6000.4.9f1 - URP)** para la evaluación del Segundo Parcial. El jugador asume el rol de brigadista/estudiante dentro del edificio de 4 niveles de la FICCT, debiendo gestionar una emergencia por incendio: activar la alerta, contener focos menores, rescatar a personas atrapadas o desorientadas y conducirlas hasta la zona segura exterior antes de que el humo y las llamas bloqueen las rutas.

---

## Ejecución del Proyecto

* **Ejecutable independiente (Windows):** Abrir `Build/SimulacroFICCT.exe` (no requiere tener Unity instalado).
* **Desde Unity Editor:** Abrir la escena principal `Assets/_Proyecto/00_Raiz/Escenas/Raiz.unity` y pulsar **Play**.

---

## Esquema de Controles

| Tecla / Entrada | Función en la Simulación |
| :--- | :--- |
| `W`, `A`, `S`, `D` / Flechas | Desplazamiento del personaje |
| `Mouse` | Orientación de cámara |
| `Shift` / `Bloq Mayús` | Correr / Evacuación rápida |
| `C` / `Ctrl` | Agacharse (disminuye la inhalación de humo) |
| `E` | Interactuar (pulsador de alarma, rescatar heridos, guiar desorientados, equipo PC, ascensor, salto) |
| `Clic Izquierdo` | Abrir/cerrar puertas; mantener presionado para accionar el extintor |
| `F` | Finalizar simulación en el punto de encuentro (cierre anticipado) |
| `R` | Reiniciar partida desde la pantalla de evaluación final |
| `Esc` | Liberar el puntero del ratón |

---

## Dinámica de Objetivos y Reglas del Simulacro

### Protocolo Principal
1. **Activación de Alerta:** Accionar cualquiera de los pulsadores de emergencia (de lo contrario, el sistema se dispara automáticamente a los `90 s`).
2. **Rescate de Personas Heridas:** Localizar a las **3 personas** que quedan inconscientes tras el inicio del siniestro (distribuidas en los niveles **1, 2 y 4**), interactuar con ellas (`E`) y escoltarlas hasta el exterior.
3. **Evacuación al Punto de Encuentro:** Alcanzar la zona segura ubicada en el patio lateral (junto al área de parqueo).
4. **Aviso a Bomberos (Opcional):** Utilizar la terminal de computadora ubicada al fondo de la biblioteca (planta baja) presionando `E`. Realizar esta acción antes de los `5:30` evita la pérdida total de la infraestructura (`06_Misiones/Scripts/LlamadaBomberos.cs`).

### Mecánicas Críticas y Eventos Temporizados
* **Personas Desorientadas y Señalización:** Existen **2 personas** que permanecen inmóviles por desorientación hasta recibir guía directa (`E`). El HUD superior izquierdo (*Protocolo de Evacuación*) indica en qué nivel se requiere asistencia y resalta su silueta en el piso actual.
* **Control de Humo y Salud:** Cerrar las puertas de las aulas incendiadas contiene el avance del humo hacia los pasillos. El daño respiratorio se regenera al salir a zonas ventiladas, mientras que el daño físico por fuego o caídas permanece registrado en la barra de salud.
* **Cronología del Siniestro:**
  * `02:00` — Derrumbe estructural que bloquea la salida de emergencia de la galería.
  * `03:00` — Falla eléctrica por calor que deja fuera de servicio el ascensor.
  * `04:00` — Propagación descontrolada de las llamas.
  * `05:30` — Incendio generalizado en todo el bloque (`04_Incendio/Fuego/Scripts/IncendioTotal.cs`).
* **Criterios de Evaluación:** Se logra el **Éxito** al llegar al punto de encuentro con los 3 heridos a salvo dentro del tiempo límite. El **Fracaso** ocurre si la salud llega a cero, se superan los `5:30` o se finaliza con `F` dejando personas atrapadas dentro.

---

## Rutas de Evacuación del Edificio

* **Acceso Principal:** Salida frontal por el hall de ingreso.
* **Salida de Emergencia:** Ruta por galería/hall (disponible hasta el derrumbe del minuto `02:00`).
* **Escaleras Internas:** Conexión vertical segura entre los 4 niveles.
* **Balcón (Nivel 1):** Vía alternativa de escape hacia planta baja con penalización de salud por caída.
* **Ascensor:** Operativo únicamente antes del minuto `03:00`; cuenta con advertencia de seguridad para no utilizarse durante incendios.

---

## Mapa de Implementación Técnica (`Assets/_Proyecto/`)

Cada módulo del proyecto organiza sus escenas, materiales y scripts de forma independiente (identificados en código mediante etiquetas `[REQ`):

### 1. Entorno Arquitectónico (FICCT)
| Requerimiento | Archivo / Ubicación |
| :--- | :--- |
| Modelado de 4 niveles, aulas, laboratorio, patio y colisiones | `02_Edificio/Escenas/Edificio.unity` |
| Mecánica de salto desde el balcón del primer piso | `05_Personajes/Jugador/Scripts/SaltoBalcon.cs` |

### 2. Navegación y Comportamiento de Agentes (`NavMesh`)
| Requerimiento | Archivo / Ubicación |
| :--- | :--- |
| Generación en tiempo de ejecución de la malla de navegación | `05_Personajes/Personas/Scripts/MallaNavegacion.cs` (`Construir()`) |
| Distribución de +20 agentes en aulas y pisos | `05_Personajes/Personas/Scripts/GestorPersonas.cs` (`Crear()`, `personasPorPiso`) |
| Rutinas previas a la alarma | `05_Personajes/Personas/Scripts/Persona.cs` (`Update()`) |
| Desplazamiento hacia punto de encuentro tras alarma | `Persona.cs` (`Alarmar()`, `Evacuar()`, `IrAlPunto()`) |
| Variación de velocidades y selección de rutas | `GestorPersonas.cs` (`CrearPersona()`), `Persona.cs` (`porLaPrincipal`) |
| Agentes desorientados que requieren guía | `GestorPersonas.cs` (`desorientadas`), `Persona.cs` (`Interactuar()`) |

### 3. Sistema de Misiones, Rescate y Evaluación
| Requerimiento | Archivo / Ubicación |
| :--- | :--- |
| Ubicación y gestión de personas heridas | `GestorPersonas.cs` (`heridas`) |
| Animación de desmayo ajustada al entorno sin atravesar mobiliario | `Persona.cs` (`Desmayarse()`), `GestorPersonas.cs` (`LugarParaCaer()`) |
| Detección por mirada/raycast del jugador | `05_Personajes/Jugador/Scripts/ControladorJugador.cs` (`PersonaApuntada()`) |
| Interacción de escolta (`E`) | `Persona.cs` (`Interactuar()`), `01_Compartido/Scripts/IInteractuable.cs` |
| Activación de pulsadores de alarma | `03_Emergencia/Alarma/Scripts/SistemaAlarma.cs` |
| Control de tiempo, objetivos y condiciones de victoria/derrota | `06_Misiones/Scripts/GestorMisiones.cs` |
| Resumen estadístico final y reinicio de escena | `07_Interfaz/Resultados/Scripts/PantallaResultados.cs`, `00_Raiz/Scripts/CargadorEscenas.cs` (`Reiniciar()`) |

### 4. Mecánicas de Incendio, Obstáculos y Señalización
| Requerimiento | Archivo / Ubicación |
| :--- | :--- |
| Extintor con Raycast y sistema de partículas | `04_Incendio/Extintor/Scripts/Extintor.cs` (`Update()`), `GestorExtintores.cs` |
| Diferenciación entre focos extinguibles y fuego mayor | `04_Incendio/Fuego/Scripts/Fuego.cs` (`Rociar()`, `TamGrande`) |
| Expansión temporal de focos mediante corrutinas | `04_Incendio/Fuego/Scripts/PropagacionFuego.cs` (`Propagar()`, `focos`) |
| Cálculo de daño por humo según postura (de pie vs. agachado) | `04_Incendio/Humo/Scripts/GestorHumo.cs` (`danoDePie`, `danoAgachado`) |
| Aislamiento de humo mediante cierre de puertas | `02_Edificio/Scripts/Puerta.cs`, `GestorHumo.cs` (`LlenarAula()`, `Update()`) |
| Retroalimentación al intentar apagar fuego incontrolable | `Extintor.cs` (`segundosParaRendirse`) |
| Evasión dinámica entre jugador y agentes seguidores | `Persona.cs` (`ApartarseDelJugador()`) |
| Señalética identificadora por nivel | `03_Emergencia/Senalizacion/Scripts/Senalizacion.cs` (`LetrerosDePiso()`) |
| Bloqueo dinámico de ruta con recálculo de `NavMesh` | `04_Incendio/RutaBloqueada/Scripts/RutaBloqueada.cs` (`NavMeshObstacle` con *Carve*) |
| Regeneración gradual de salud en zonas libres de humo | `05_Personajes/Jugador/Scripts/SaludJugador.cs` (`Update()`) |
| Falla y bloqueo del ascensor durante el incendio | `04_Incendio/Fuego/Scripts/AveriaAscensor.cs`, `02_Edificio/Scripts/Ascensor.cs` |
| Resaltado visual de personas por rescatar | `05_Personajes/Personas/Materiales/Resalte.shader`, `GestorPersonas.cs` (`Resaltar()`) |
| Material reactivo en Shader Graph para salidas | `03_Emergencia/Senalizacion/Shaders/SenalSalida.shadergraph`, `Materiales/SenalSalida.mat` |
| Cambio de estado visual (normal / emergencia / bloqueada) | `03_Emergencia/Senalizacion/Scripts/Senalizacion.cs` (`Pintar()`, `Estado()`) |
| Corte de suministro eléctrico e iluminación de emergencia | `03_Emergencia/Iluminacion/Scripts/IluminacionEmergencia.cs` (`Cortar()`) |

---

## Personalización Aplicada en esta Versión

* **Identidad Visual Renovada:** Actualización completa de la paleta cromática en los materiales del edificio y vestimenta de personajes (`02_Edificio/Materiales` y `05_Personajes`), acompañada de un ajuste en la iluminación ambiental.
* **Interfaz de Guía Mejorada:** Rediseño del panel de seguimiento bajo el encabezado *Protocolo de Evacuación* y actualización de controles en pantalla.
* **Accesibilidad de Movimiento:** Incorporación de soporte dual (`Shift` y `Bloq Mayús`) para facilitar el desplazamiento rápido durante la evacuación.
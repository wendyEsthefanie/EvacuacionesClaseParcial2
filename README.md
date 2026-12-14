# Simulacro de incendio FICCT — Módulo 236 (UAGRM)

**Segundo Parcial de Computación Gráfica · UAGRM · FICCT**

Simulacro en primera persona en los cuatro niveles del Módulo 236. El jugador activa la alarma, ayuda a evacuar a las personas y busca una salida entre focos de incendio, humo y una ruta bloqueada.

## 1. Ficha técnica

| Componente | Configuración del proyecto |
|---|---|
| Unity 6 | `6000.6.11f1` (revisión `34837772f4f8`) según [ProjectVersion.txt](ProjectSettings/ProjectVersion.txt) |
| Escena | [Assets/Scenes/Escenario.unity](Assets/Scenes/Escenario.unity) |
| Renderizado | Universal Render Pipeline (URP) · `com.unity.render-pipelines.universal` 17.6.0 |
| Navegación | `com.unity.ai.navigation` 2.0.16 |
| Entrada | `com.unity.inputsystem` 1.20.1 |
| Interfaz | `com.unity.ugui` 2.6.0 |

Las versiones de los paquetes están en [Packages/manifest.json](Packages/manifest.json).

## 2. Descargas y cómo ejecutarlo

| Recurso | Descarga en GitHub Releases |
|---|---|
| Ejecutable para Windows | [EvacuacionesFICCT_Windows.zip](https://github.com/wendyEsthefanie/EvacuacionesClaseParcial2/releases/tag/v1.0) |
| Video de la partida completa (2–3 min) | [Ver la publicación v1.0](https://github.com/wendyEsthefanie/EvacuacionesClaseParcial2/releases/tag/v1.0) |

### Windows sin Unity

1. Abre la publicación **v1.0** y descarga `EvacuacionesFICCT_Windows.zip`.
2. Haz clic derecho sobre el ZIP y elige **Extraer todo…**.
3. Abre la carpeta extraída y ejecuta **`EvacuacionesClase.exe`**. Conserva los archivos y carpetas que lo acompañan.

Abrir el ejecutable directamente dentro del ZIP no funciona. La regla `/[Bb]uild/` de [.gitignore](.gitignore) excluye `build/` del repositorio. Descarga el ejecutable desde la publicación.

### Unity Editor

1. Clona el repositorio y abre la raíz del proyecto con Unity **6000.6.11f1**.
2. Espera a que Unity importe los recursos y resuelva los paquetes.
3. Abre `Assets/Scenes/Escenario.unity` y pulsa **Play**.

## 3. Controles

| Entrada | Acción |
|---|---|
| `W` `A` `S` `D` | Avanzar, moverse a la izquierda, retroceder y moverse a la derecha. |
| Ratón | Girar la vista y apuntar desde el centro de la cámara. |
| `Shift` izquierdo | Mantener para correr mientras se está de pie. |
| `C` o `Ctrl` izquierdo | Mantener para agacharse y reducir el daño por humo. |
| `E` | Apuntar a un objetivo a 3 m o menos e interactuar según el aviso. Permite activar la alarma, recoger el extintor, rescatar o guiar. |
| Clic izquierdo | Mantener para disparar el extintor después de recogerlo. |
| `R` | Reiniciar la escena cuando esté visible `PanelResultados`. |

El movimiento y la vista usan [InputSystem_Actions.inputactions](Assets/InputSystem_Actions.inputactions) y [ControladorPrimeraPersona.cs](Assets/Scripts/ControladorPrimeraPersona.cs).

## 4. Objetivo, misiones y resultados

**Meta del parcial:** llegar a `PuntoEncuentro` antes de los **180 s** con **EVACUACIÓN EXITOSA** y **Total: 3/3**. Completa las misiones antes de entrar en la zona, porque la entrada del jugador cierra la partida de inmediato.

La emergencia empieza automáticamente a los **5 s** o antes si activas el pulsador. El cronómetro de evacuación comienza con la emergencia. Aunque ya haya empezado, debes pulsar la alarma para sumar su punto.

### Las tres misiones que puntúan

| Misión | Qué hacer | Puntos |
|---|---|---|
| Rescate | Usa `E` con el `decano` en el decanato del 2.º piso, `Persona_13` en el 3.º y `Persona_18` en el 4.º. Los rescatados te siguen. | 1 al rescatar a los tres |
| Alarma | Apunta al pulsador y pulsa `E` al aparecer el aviso. La escena contiene `Marcador_Alarma` con la etiqueta `PulsadorAlarma` y el objeto `PulsadorAlarma`. | 1 al activar el pulsador |
| Guía | Ayuda a `Persona_3`, desorientada en el 1.er piso. Usa `E` o acércate a 3,2 m durante la emergencia para que se dirija al punto de encuentro. | 1 al registrar la guía |

### Fuego, humo y ruta de evacuación

- **`Fuego_1`**. Recoge `Extintor_recogible` con `E`. Desde una distancia de hasta 6 m, apunta al centro del foco y mantén el clic izquierdo durante **2 s de impacto**. Se puede apagar incluso después de crecer.
- **`Fuego_2`**. Es inextinguible. Rodéalo y busca la salida alternativa.
- **Humo**. Mantén `C` o `Ctrl` izquierdo para reducir a la mitad el daño por humo en esta escena.
- **Ruta bloqueada**. Sigue la señal verde intermitente y evita la salida marcada en rojo.

El manejo del fuego forma parte del ejercicio. El contador de misiones suma únicamente **Rescate, Alarma y Guía**.

### Cómo leer el resultado

[ZonaPuntoEncuentro.cs](Assets/Scripts/Emergencia/ZonaPuntoEncuentro.cs) registra **EVACUACIÓN EXITOSA** cuando entra el jugador, incluso con misiones pendientes. Agotar los 180 s o perder toda la salud produce **EVACUACIÓN FALLIDA**. [GestorEmergencia.cs](Assets/Scripts/Emergencia/GestorEmergencia.cs) muestra en `HUD/PanelResultados` el estado, el tiempo, las personas salvadas y el desglose de misiones. El contador de personas salvadas registra las llegadas de los NPC por separado de los rescates.

## 5. Dónde está implementado cada requerimiento

Las rutas de código de las tablas parten de [Assets/Scripts/](Assets/Scripts/). Las rutas de objetos parten de la raíz de `Escenario.unity`.

### 5.1. Ambiente FICCT

| Elemento | Jerarquía de la escena | Implementación |
|---|---|---|
| Módulo 236 | `Edificio/Remodelacion_236` contiene `Arquitectura_Nivel_1` hasta `Arquitectura_Nivel_4` | `AmbientarModulo236.cs` y generación de geometría en [Assets/Editor/RemodelarModulo236.cs](Assets/Editor/RemodelarModulo236.cs) |
| Decanato del 2.º piso | `Edificio/Identidad_FICCT_236/Letrero_Decanato` y `Edificio/Nivel_2/decano` | `AmbientarModulo236.cs` y ubicación del decano en `Assets/Editor/RemodelarModulo236.cs` |

### 5.2. Personas y decano con NavMesh

| Elemento | Jerarquía de la escena | Implementación |
|---|---|---|
| Navegación de 21 personas | `Edificio` con `NavMeshSurface` y personas distribuidas entre `Nivel_1` y `Nivel_4` | `Emergencia/PersonaEvacuando.cs` usa `NavMeshAgent` para desplazarse. `GenerarCuerpoPersona.cs` genera la representación visual. |
| Tres atrapados | `Edificio/Nivel_2/decano`, `Edificio/Nivel_3/Persona_13`, `Edificio/Nivel_4/Persona_18` | `Emergencia/InteraccionJugador.cs` y `Emergencia/PersonaEvacuando.cs` gestionan el rescate y el seguimiento. |
| Persona desorientada | `Edificio/Nivel_1/Persona_3` | `Emergencia/PersonaEvacuando.cs` permite guiarla por interacción o proximidad. |

### 5.3. Misiones y resultados

| Elemento | Jerarquía de la escena | Implementación |
|---|---|---|
| Activación de alarma | `Edificio/Marcador_Alarma` y `Edificio/Remodelacion_236/Parcial_Completo/PulsadorAlarma` | `Emergencia/InteraccionJugador.cs` llama a `ActivarPulsadorAlarma()` de `Emergencia/GestorEmergencia.cs`. |
| Tiempo, misiones y resultados | `Emergencia/GestorEmergencia`, `HUD` y `HUD/PanelResultados` | `Emergencia/GestorEmergencia.cs` actualiza los contadores y calcula el total. |
| Fin de partida | `Edificio/PuntoEncuentro` y `Jugador` | `Emergencia/ZonaPuntoEncuentro.cs` detecta la llegada y `Emergencia/SaludJugador.cs` detecta la derrota por daño. |

### 5.4. Nuevas implementaciones

| Función | Objetos de la escena | Código y recursos |
|---|---|---|
| Extintor y partículas | `Edificio/Remodelacion_236/Parcial_Completo/Extintor_recogible`, `Jugador/Main Camera/Extintor_en_mano` y `Jugador/Main Camera/Chorro_extintor` | `Emergencia/ExtintorJugador.cs` detecta focos con `SphereCastAll` de radio 0,3 m y comprueba obstáculos con `RaycastAll`. |
| Focos y propagación | `Emergencia/Fuego_1`, `Emergencia/Fuego_2` y `Edificio/Remodelacion_236/Parcial_Completo/Fuego_propagado` | `Emergencia/Fuego.cs` y [Assets/Prefabs/Fuego.prefab](Assets/Prefabs/Fuego.prefab) controlan llamas, humo, luz y sonido. |
| Humo y postura | `Emergencia/HumoAmbiente` y `Jugador` | `Emergencia/HumoAmbiente.cs`, `ControladorPrimeraPersona.cs` y `Emergencia/SaludJugador.cs`. |
| Bloqueo dinámico | `Emergencia/Bloqueo_Ruta_1` | `Emergencia/GestorEmergencia.cs` activa un `NavMeshObstacle` con `carving` para excluir la zona bloqueada de las rutas. |
| Señalización | `Senal_salida_principal` y `Senal_salida_alterna` en `Edificio/Remodelacion_236/Arquitectura_Nivel_1` | `Emergencia/GestorEmergencia.cs` cambia `_Estado`. El shader [Assets/Modulo236Generado/SenalSalida.shader](Assets/Modulo236Generado/SenalSalida.shader) define verde fijo, verde intermitente y rojo. |
| Iluminación de emergencia | `Emergencia/LucesAlarma` y `Luz_emergencia_0` a `Luz_emergencia_3` en `Edificio/Remodelacion_236/Parcial_Completo` | `Emergencia/LucesAlarma.cs` reduce la iluminación normal y hace pulsar las luces de emergencia. |

## 6. Estructura y entregables

### Estructura de `Assets/Scripts/`

```text
Assets/Scripts/
├── AmbientarModulo236.cs
├── ControladorPrimeraPersona.cs
├── GenerarCuerpoPersona.cs
├── LimiteEscenario.cs
└── Emergencia/
    ├── ExtintorJugador.cs
    ├── Fuego.cs
    ├── GestorEmergencia.cs
    ├── HumoAmbiente.cs
    ├── InteraccionJugador.cs
    ├── LucesAlarma.cs
    ├── PersonaEvacuando.cs
    ├── SaludJugador.cs
    └── ZonaPuntoEncuentro.cs
```

### Entregables del Segundo Parcial

| N.º | Entregable | Ubicación |
|---|---|---|
| 1 | Repositorio Git | [EvacuacionesClaseParcial2](https://github.com/wendyEsthefanie/EvacuacionesClaseParcial2) |
| 2 | Ejecutable Windows (.zip) | [EvacuacionesFICCT_Windows.zip](https://github.com/wendyEsthefanie/EvacuacionesClaseParcial2/releases/download/v1.0/EvacuacionesFICCT_Windows.zip)
| 3 | Documentación | [README.md](README.md) |
| 4 | Video de partida completa (2–3 min) | [Ver video](https://github.com/wendyEsthefanie/EvacuacionesClaseParcial2/releases/download/v1.0/Grabacion.de.pantalla.2026-12-14.154010.mp4)

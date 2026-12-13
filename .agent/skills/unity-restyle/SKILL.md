---
name: unity-restyle
description: Personaliza materiales (.mat), textos de guía/HUD, añade lógica de bloqueo de ascensor, indicadores para heridos/desorientados, corrige bloqueos con NPCs seguidores, habilita correr con Shift/Mayús y genera guía de defensa oral en Unity.
---

# Objetivo
Personalizar, ampliar y corregir detalles de jugabilidad en un proyecto Unity modular (`Assets/_Proyecto/00_Raiz` a `07_Interfaz`) sin romper referencias YAML/GUID ni gastar tokens en archivos innecesarios.

# Reglas de ahorro de tokens y seguridad
1. **Nunca leas** archivos `.meta`, `.asset`, `.fbx`, `.png` ni carpetas fuera de `Assets/_Proyecto/`.
2. **Nunca modifiques** referencias `fileID`/`guid` en archivos `.unity` o `.prefab`, ni cambies nombres de clases, métodos públicos o variables serializadas existentes.
3. **No ejecutes** compilaciones ni comandos pesados de terminal.

# Flujo 1: Paleta de colores (`.mat`)
1. Edita únicamente `_BaseColor: {r: ..., g: ..., b: ..., a: 1}` (valores `float` de `0.0` a `1.0`) en los `.mat` de:
   - `Assets/_Proyecto/02_Edificio/Materiales`
   - `Assets/_Proyecto/05_Personajes`
   - `Assets/_Proyecto/01_Compartido` (si existen)
2. Aplica una paleta distinta y coherente.

# Flujo 2: Textos de guía, HUD y balanceo (`.unity` / `.prefab`)
1. En `Assets/_Proyecto/07_Interfaz` y `Assets/_Proyecto/06_Misiones` (`.unity` o `.prefab`), mejora las cadenas visibles (`m_text:`) manteniendo intacto el formato YAML.
2. Ajusta ligeramente valores numéricos serializados seguros sin tocar referencias de componentes.

# Flujo 3: Lógica de bloqueo de ascensor ante incendio
1. Revisa `Assets/_Proyecto/02_Edificio` y `Assets/_Proyecto/03_Emergencia`. Si no existe bloqueo de ascensor, crea `Assets/_Proyecto/03_Emergencia/Scripts/BloqueoAscensor.cs` con `NavMeshObstacle` (`carving = true`), método `ActivarBloqueoIncendio()` y aviso con tecla `E`.

# Flujo 4: Flechas/indicadores visuales para personas heridas y desorientadas
1. Crea `Assets/_Proyecto/05_Personajes/Scripts/IndicadorPersonaAlerta.cs` que genere dinámicamente una flecha/diamante 3D emisivo flotando sobre la cabeza del personaje (sin `Collider`) y lo oculte al rescatar/guiar.

# Flujo 5: Guía de defensa oral y README
1. Lee únicamente los `.cs` en `03_Emergencia`, `04_Incendio`, `05_Personajes` y `06_Misiones` y resume en español sencillo (máximo 4 viñetas por módulo) cómo funciona el sistema y las mejoras añadidas.

# Flujo 6: Corrección de atrapamiento con NPCs seguidores y tecla Shift/Mayús para correr
Cuando el usuario pida corregir el bloqueo con personajes que lo siguen o añadir la tecla Mayús (CapsLock) para correr:
1. **Evitar quedarse atrapado por NPCs seguidores:**
   - Busca en `Assets/_Proyecto/05_Personajes/Scripts` (y en `02_Edificio` / `03_Emergencia` si el jugador está ahí) los scripts que controlan a los NPCs que siguen al jugador (`"Te está siguiendo"`).
   - Sin romper variables serializadas ni referencias:
     a) Cuando el NPC empiece a seguir al jugador, desactiva la colisión física directa entre el `Collider` del NPC y el `Collider`/`CharacterController` del jugador usando `Physics.IgnoreCollision(..., ..., true)` para que el jugador siempre pueda atravesarlos si quedan en una puerta o pasillo estrecho.
     b) Asegura que el `NavMeshAgent` del NPC seguidor tenga un `stoppingDistance` mínimo de `2.0f` (si era menor) y `radius` máximo de `0.28f` para que no tapen puertas de aulas.
2. **Correr con Shift o Mayús (`CapsLock`):**
   - Busca el script de movimiento del jugador en `Assets/_Proyecto` (donde se lee `LeftShift` o `RightShift`).
   - Amplía la condición de correr para que acepte tanto `Shift` (`KeyCode.LeftShift` / `KeyCode.RightShift`) como `Mayús` (`KeyCode.CapsLock`), sin alterar la velocidad ni otras teclas.
   - Si en `Assets/_Proyecto/07_Interfaz` o en el script del HUD aparece el texto `"Shift: correr"`, actualízalo a `"Shift/Mayús: correr"`.
3. Al terminar, muestra una tabla breve con los archivos modificados y qué se corrigió en cada uno.
# Bichoos – Equipo Naranja

**BICHOOS** es un videojuego en el que Bumi explora distintos ecosistemas para recolectar insectos y recursos y desarrollar una cura que salve a su pueblo de una misteriosa enfermedad.

Durante la aventura, el jugador deberá:

- Recolectar especies específicas de insectos.
- Encontrar insectos especiales de nivel poco común.
- Completar el registro de especies descubiertas.
- Llevar los recursos recolectados a la casa de Balu para contribuir al desarrollo de la cura.

Este repositorio integra las estructuras de datos trabajadas durante el curso como una demostración en consola, y muestra para qué sirve cada una dentro del juego y dónde se utiliza.

---

## Versión del motor y dependencias
- Plataforma: .NET 10 (`net10.0`), SDK 10.0.400
- Tipo de proyecto: aplicación de consola (`Bichoos 1.csproj`)
- IDE: Visual Studio Code o Visual Studio con soporte para .NET 10
- Dependencias externas: ninguna

## Cómo abrir y ejecutar
1. Clonar el repositorio (rama `main`):
   ```
   git clone https://github.com/valtllz/Bichoos-1--Naranja--EstructurasDatos.git
   ```
2. Entrar a la carpeta del proyecto:
   ```
   cd Bichoos-1--Naranja--EstructurasDatos
   ```
3. Compilar:
   ```
   dotnet build
   ```
4. Ejecutar:
   ```
   dotnet run
   ```

---

## Controles

### Controles del juego
Corresponden al juego completo descrito en el GDD y mostrado en el video de respaldo. Este repositorio contiene la demostración de las estructuras de datos en consola (ver la siguiente tabla).

| Tecla / botón | Acción |
|---|---|
| W A S D | Mover |
| Shift | Correr |
| Espacio | Esquivar |
| Q | Soltar el último frasco |
| Clic izquierdo | Usar la red |
| Rueda del mouse | Cambiar de herramienta |
| Clic derecho | Linterna |
| E | Interactuar |
| I | Abrir la mochila |
| J | Abrir el registro (navegar con ← →) |
| M | Mapa |
| L | Logros |
| Esc | Pausa |

### Menú de la demostración en consola
Al ejecutar `dotnet run` se muestra un menú. Se elige una opción escribiendo su número y presionando Enter.

| Opción | Acción | Estructura |
|---|---|---|
| 1 | Agregar insecto | Lista enlazada simple |
| 2 | Mostrar insectos | Lista enlazada simple |
| 3 | Buscar insecto | Lista enlazada simple |
| 4 | Eliminar insecto | Lista enlazada simple |
| 5 | Mostrar mapa del bosque | Matriz 2D |
| 6 | Recolectar recurso | Pila (Push) |
| 7 | Ver último recurso | Pila (Peek) |
| 8 | Retirar último recurso | Pila (Pop) |
| 9 | Probar lista doblemente enlazada | Lista doblemente enlazada |
| 10 | Probar List<T> | List<T> |
| 11 | Probar Queue<T> | Cola |
| 12 | Ciclo día/noche | Lista circular |
| 13 | Insectos | Diccionario |
| 14 | Mapa de zonas del bosque | Grafo |
| 0 | Salir | — |

---

## Integrantes y aportaciones
| Integrante | Cuenta de GitHub | Rama | Aportaciones | Ruta en el repo |
|---|---|---|---|---|
| Valeria Téllez Carmona | @valtllz | Abeja, Escarabajo, Mariposa | Matriz 2D, lista enlazada simple, lista doblemente enlazada, List<T>, pila, cola, árbol binario de búsqueda; unificación del menú | `MapaBosque.cs`, `ListaEnlazadaSimple.cs`, `ListaDoble.cs`, `ListaGenerica.cs`, `Mochila.cs`, `ColaGenerica.cs`, `ArbolBinarioBusqueda.cs`, `Program.cs` |
| Maria Fernanda Santos | @mar042599-coder | Fernanda_BICHOS | Lista circular, diccionario, grafo | `ListaCircular.cs`, `DiccionarioBichoos.cs`, `GrafoBosque.cs` |

---

## Estructuras de datos
| Estructura | Mecánica o sistema en el juego | Operaciones | Ruta del código | Responsable |
|---|---|---|---|---|
| Matriz 2D | Mapa del bosque: exploración de ecosistemas | Mostrar mapa (opción 5) | `MapaBosque.cs` | Valeria |
| Lista enlazada simple | Registro de insectos encontrados por Bumi | Agregar, mostrar, buscar, eliminar (opciones 1 a 4) | `ListaEnlazadaSimple.cs`, `Nodo.cs` | Valeria |
| Lista doblemente enlazada | Secuencia recorrible en ambos sentidos, demostrada con valores numéricos | Insertar, buscar, eliminar, mostrar (opción 9) | `ListaDoble.cs` | Valeria |
| Lista circular | Ciclo día/noche (Mañana, Tarde, Noche, Madrugada) | Inicializar, agregar, mostrar, avanzar, buscar (opción 12) | `ListaCircular.cs` | Maria Fernanda |
| List<T> | Enemigos activos | Agregar, mostrar, buscar, eliminar (opción 10) | `ListaGenerica.cs` | Valeria |
| Pila (Stack<T>) | Recursos en la mochila para la cura | Push, Peek, Pop (opciones 6 a 8) | `Mochila.cs` | Valeria |
| Cola (Queue<T>) | Oleadas de enemigos | Agregar, mostrar, ver siguiente, atender (opción 11) | `ColaGenerica.cs` | Valeria |
| Dictionary<K,V> | Catálogo de insectos | Agregar, mostrar (opción 13) | `DiccionarioBichoos.cs` | Maria Fernanda |
| Grafo (lista de adyacencia) | Mapa de zonas del bosque conectadas entre sí | Agregar zona, conectar zonas, mostrar (opción 14) | `GrafoBosque.cs` | Maria Fernanda |
| Árbol binario de búsqueda | Implementado en el proyecto; todavía no tiene opción en el menú de consola | Definidas en `ArbolBinarioBusqueda.cs` | `ArbolBinarioBusqueda.cs` | Valeria |

---

## Pruebas y correcciones

### Pruebas
Cada opción del menú se probó ejecutando `dotnet run`.

| Opción | Prueba | Resultado esperado |
|---|---|---|
| 1, 2, 3 | Agregar un insecto, mostrarlo y buscarlo | El insecto aparece en la lista y la búsqueda lo encuentra |
| 4 | Eliminar un insecto | Ya no aparece al mostrar la lista |
| 5 | Mostrar mapa | Se imprime la matriz del bosque |
| 6, 7, 8 | Recolectar, ver último y retirar recurso | Respeta el orden: el último en entrar es el primero en salir |
| 9 | Lista doble | Muestra 10, 20, 30; busca 20; al eliminarlo quedan 10 y 30 |
| 10 | List<T> | Muestra los enemigos y elimina "Araña" |
| 11 | Queue<T> | Muestra tres oleadas y atiende la primera |
| 12 | Lista circular | Muestra el ciclo y avanza al siguiente momento del día |
| 13 | Diccionario | Muestra los insectos registrados |
| 14 | Grafo | Muestra las zonas y sus conexiones |

### Correcciones realizadas
| Problema encontrado | Corrección |
|---|---|
| Al integrar las ramas había dos programas con punto de entrada (`Main`) y el proyecto no compilaba | Se unificó en un solo `Program.cs` con un menú de 14 opciones |
| Las opciones 1, 2 y 3 del menú de la lista circular chocaban con las del menú principal | Las estructuras de la lista circular, el diccionario y el grafo pasaron a las opciones 12, 13 y 14 |
| `Nodo.cs` tenía dos clases `Nodo` mezcladas y la lista doble definía una tercera con el mismo nombre | Cada estructura tiene su propio nodo: `Nodo`, `NodoCircular` y `NodoDoble` |
| La lista circular se creaba pero no se inicializaba, y fallaba si estaba vacía | Se agregó `Inicializar()` al arrancar y se validó el caso de lista vacía |
| El proyecto apuntaba a `net9.0` y no se podía ejecutar con .NET 10 | Se actualizó a `net10.0` en `Bichoos 1.csproj` |

## Errores conocidos
- El árbol binario de búsqueda (`ArbolBinarioBusqueda.cs`) está implementado en el proyecto, pero todavía no tiene una opción en el menú de consola.
- No se han identificado otros errores a la fecha.

---

## Historial de trabajo
| Rama | Responsable | Contenido | Pull Request | Estado |
|---|---|---|---|---|
| Abeja | Valeria (@valtllz) | Lista enlazada simple, matriz 2D, pila | #3 | Integrado |
| Escarabajo | Valeria (@valtllz) | Estructuras restantes: lista doblemente enlazada, List<T>, cola, árbol binario de búsqueda | #5 | Integrado |
| Mariposa | Valeria (@valtllz) | Estructuras restantes (continuación) | #6 | Integrado |
| Fernanda_BICHOS | Maria Fernanda (@mar042599-coder) | Lista circular, diccionario, grafo | #4 | Integrado |
| Unificar-Program | Valeria (@valtllz) | Menú unificado, nodos separados, actualización a `net10.0` | Pull Request de la rama | Integrado |
| flores | — | Sin cambios propios | — | — |

---

## Documentación
- GDD: [GDD BICHOOS (Notion)](https://app.notion.com/p/GDD-BICHOOS-3d7faa899c9180e4acbfe1912771c0ea?source=copy_link)
- Video de demostración: [Video de respaldo (YouTube)](https://youtu.be/UiqyK-kDGoA?feature=shared)
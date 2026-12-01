# BICHOOS - Paquete 3

## Integrante
Fernanda

## Estructuras implementadas

### 1. Lista Circular (implementada con nodos propios)

La lista circular se utilizó para representar el ciclo de tiempo del videojuego BICHOOS.

```text
Mañana → Tarde → Noche → Madrugada → Mañana
```

Cada nodo almacena un momento del día y el último nodo apunta nuevamente al primero, permitiendo un recorrido continuo.

#### Operaciones implementadas
- Agregar momento.
- Mostrar ciclo completo.
- Buscar momento.
- Avanzar al siguiente momento.

#### Aplicación en el juego
Permite controlar el ciclo día/noche del bosque. Dependiendo del momento actual pueden aparecer distintos insectos o eventos.

---

### 2. Diccionario (Dictionary<TKey,TValue>)

Se utilizó un diccionario para almacenar los insectos del juego y su habilidad principal.

#### Ejemplo

```text
Vitalis -> Cura
Espectral -> Invisibilidad
Melífera -> Velocidad
```

#### Operaciones implementadas

- Agregar insectos.
- Mostrar insectos registrados.
- Buscar insecto por nombre.

#### Aplicación en el juego

Permite acceder rápidamente a la información de cada insecto mediante su nombre, facilitando la gestión de habilidades y características.

---

### 3. Grafo con lista de adyacencia

Se utilizó un grafo para representar las conexiones entre diferentes zonas del bosque.

#### Ejemplo

```text
Bosque Central
│
├── Pantano
├── Campo de Flores
└── Cueva
```

#### Operaciones implementadas

- Agregar zonas.
- Conectar zonas.
- Mostrar conexiones.
- Buscar una zona.

#### Aplicación en el juego

Permite representar caminos y rutas entre áreas explorables del mapa, ayudando a la navegación y diseño del mundo del juego.

---

# Tabla comparativa

| Estructura | Memoria | Tipo | Ventajas | Desventajas |
|------------|---------|-------|-----------|-------------|
| Lista Circular | Dinámica | Nodos | Permite recorridos infinitos y ciclos continuos | Recorrido secuencial |
| Diccionario | Dinámica | Colección C# | Búsqueda rápida por clave | Mayor consumo de memoria |
| Grafo | Dinámica | Colección C# | Modela conexiones complejas | Implementación más compleja |

---

# Cuándo conviene usar cada estructura

## Lista Circular

Cuando se necesitan ciclos repetitivos.

Ejemplos:
- Turnos.
- Ciclo día/noche.
- Rotación de eventos.

## Diccionario

Cuando se requiere localizar datos mediante una clave.

Ejemplos:
- Inventario.
- Habilidades.
- Enemigos.

## Grafo

Cuando existen conexiones entre múltiples elementos.

Ejemplos:
- Mapas.
- Niveles conectados.
- Rutas del jugador.

---

# Cómo ejecutar el proyecto

1. Abrir la solución en Visual Studio.
2. Compilar el proyecto.
3. Ejecutar el programa.
4. Seleccionar una opción del menú principal.
5. Probar las operaciones de cada estructura.

---

# Uso futuro en Unity

## Lista Circular

Se usaría para controlar:

- Ciclo día/noche.
- Eventos periódicos.
- Sistema de turnos.

## Diccionario

Se usaría para almacenar:

- Insectos.
- Objetos.
- Inventario.
- Habilidades.

## Grafo

Se usaría para representar:

- Conexiones entre zonas.
- Rutas de exploración.
- Navegación dentro del mapa.

---

# Conclusión

Las estructuras de datos implementadas permiten resolver diferentes necesidades del videojuego BICHOOS. La lista circular facilita los ciclos continuos del tiempo, el diccionario gestiona eficientemente la información de los insectos y el grafo modela las conexiones entre las distintas áreas del bosque.
# Bichoos-1--Naranja--EstructurasDatos
# Integrantes y estructuras asignadas

## Valeria Téllez Carmona (Rama: Abeja)

Implementó las siguientes estructuras de datos para el proyecto **BICHOOS**:

### Lista Enlazada Simple
- Agregar insecto.
- Buscar insecto.
- Mostrar insectos.
- Eliminar insecto.

### Matriz Bidimensional (2D)
- Mostrar mapa del bosque.
- Consultar casilla.
- Modificar casilla.

### Pila (Stack)
- Recolectar recurso (Push).
- Ver último recurso recolectado (Peek).
- Retirar último recurso (Pop).

Estas estructuras fueron aplicadas al juego **BICHOOS** para representar la exploración de ecosistemas, el registro de insectos encontrados y la recolección de recursos necesarios para la elaboración de la cura.

---

# Cómo ejecutar el proyecto

## Requisitos

Antes de ejecutar el programa, asegúrate de tener instalado:

- .NET SDK
- Visual Studio 2022 o Visual Studio Code

## Pasos para ejecutar

### 1. Clonar el repositorio

```bash
git clone https://github.com/valtllz/Bichoos-1--Naranja--EstructurasDatos.git
```

### 2. Acceder a la carpeta del proyecto

```bash
cd Bichoos-1--Naranja--EstructurasDatos
```

### 3. Compilar el proyecto

```bash
dotnet build
```

### 4. Ejecutar el programa

```bash
dotnet run
```

## Uso del programa

Al iniciar la aplicación se mostrará un menú interactivo que permite:

- Agregar insectos a la lista enlazada.
- Mostrar los insectos registrados.
- Buscar un insecto específico.
- Eliminar insectos del registro.
- Visualizar el mapa del bosque mediante una matriz bidimensional.
- Recolectar recursos utilizando una pila.
- Consultar o retirar el último recurso recolectado.

Estas estructuras forman parte del sistema de exploración y recolección del juego **BICHOOS**, donde Bumi debe encontrar insectos y recursos para desarrollar una cura que salve a su pueblo.

---

# Tabla comparativa de estructuras

| Estructura | Aplicación en BICHOOS | Operaciones Implementadas |
|------------|----------------------|---------------------------|
| Lista Enlazada Simple | Registro de insectos encontrados por Bumi | Agregar, Buscar, Mostrar, Eliminar |
| Matriz 2D | Representación del mapa del bosque | Mostrar mapa, Consultar casilla, Modificar casilla |
| Pila (Stack) | Administración de recursos para la cura | Push, Peek, Pop |

---

# Descripción del proyecto

**BICHOOS** es un videojuego en el que Bumi debe explorar distintos ecosistemas para recolectar insectos y recursos necesarios para crear una cura que salve a su pueblo de una misteriosa enfermedad.

Durante la aventura, el jugador deberá:

- Recolectar especies específicas de insectos.
- Encontrar insectos especiales de nivel poco común.
- Completar el registro de especies descubiertas.
- Llevar los recursos recolectados a la casa de Balu para contribuir al desarrollo de la cura.

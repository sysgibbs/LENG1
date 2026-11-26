# Guía de estudio: juego Snake en C#

Esta guía explica el código del juego **Snake de consola** para poder describirlo, justificar sus decisiones y responder preguntas del profesor. Está basada en las cuatro clases del programa: `Ventana`, `Snake`, `Comida` y `Program`.

## 1. ¿Qué hace el programa?

El juego representa una cuadrícula usando la consola. Cada elemento ocupa una coordenada `(X, Y)` y se dibuja escribiendo caracteres en una posición concreta. La cabeza, el cuerpo y la comida se diferencian por sus caracteres y colores.

La sensación de movimiento se produce borrando o sobrescribiendo caracteres en cada actualización. No hay una animación gráfica independiente: el programa cambia qué carácter aparece en cada coordenada.

### Las cuatro clases

| Clase     | Responsabilidad                                                                                             |
| --------- | ----------------------------------------------------------------------------------------------------------- |
| `Ventana` | Configura la consola, dibuja el marco, muestra el menú y presenta los mensajes de fin de partida.           |
| `Snake`   | Guarda el estado de la serpiente y controla dirección, movimiento, cuerpo, comida, colisiones y puntuación. |
| `Comida`  | Genera una posición aleatoria, evita colocar la comida en posiciones ocupadas y la dibuja.                  |
| `Program` | Crea los objetos y coordina el menú y el ciclo principal del juego.                                         |

La separación permite que cada clase se encargue de una parte concreta del programa, en vez de concentrar toda la lógica en un solo bloque.

## 2. Cómo empieza y se ejecuta

El punto de entrada es `Main()`:

1. `Iniciar()` crea y conecta los objetos.
2. `Game()` comienza el ciclo principal.
3. El primer `while (ejecucion)` mantiene abierto el programa y muestra el menú.
4. Si se pulsa **ENTER**, el programa prepara una partida y activa `jugar`.
5. El segundo `while (jugar)` actualiza la información, mueve la serpiente y comprueba si debe terminar la partida.
6. Si se pulsa **ESC** en el menú, `ejecucion` pasa a `false` y termina el ciclo principal.

Esquema del flujo:

```text
Main()
 ├─ Iniciar()
 │   ├─ Crear Ventana
 │   ├─ Crear Snake
 │   ├─ Crear Comida y asignarla a Snake
 │   └─ Crear la serpiente decorativa del menú
 └─ Game()
     └─ while (ejecucion)
         ├─ Mostrar Menu
         ├─ Leer ENTER o ESC
         └─ while (jugar)
             ├─ Mostrar puntaje
             ├─ Mover serpiente
             ├─ Comprobar si sigue viva
             └─ Thread.Sleep(100)
```

`Thread.Sleep(100)` pausa el hilo durante aproximadamente 100 milisegundos en cada ciclo. Es una forma sencilla de limitar la frecuencia de actualización; no representa un sistema de temporización preciso.

## 3. Clase `Ventana`: consola y marco

### Propiedades importantes

- `Titulo`, `Ancho` y `Altura`: configuración de la consola.
- `ColorFondo` y `ColorLetra`: colores utilizados.
- `LimiteSuperior` y `LimiteInferior`: coordenadas de las esquinas del marco.
- `Area`: cantidad de posiciones interiores disponibles para la serpiente y la comida.
- `SnakeC`: referencia a la serpiente decorativa que se mueve en el menú.

### Métodos principales

**`Ventana(...)` — constructor**

Recibe los datos de configuración, los guarda en las propiedades y llama a `Init()`.

**`Init()`**

Ajusta el tamaño de la consola, su título, el cursor y los colores. También calcula el área interior:

```csharp
Area = (LimiteInferior.X - LimiteSuperior.X - 1)
     * (LimiteInferior.Y - LimiteSuperior.Y - 1);
```

Se resta `1` en cada dimensión porque las líneas del marco no forman parte del espacio jugable.

En este programa, las esquinas se fijan en `(5, 3)` y `(59, 18)`. Por tanto, el interior tiene 53 columnas por 14 filas, es decir, **742 posiciones**.

**`DibujarMarco()`**

Usa dos bucles `for`: uno dibuja los bordes horizontalmente y otro verticalmente. Después escribe los cuatro caracteres de las esquinas para que los encuentros queden correctos.

**`Menu()`**

Calcula aproximadamente el centro del marco, escribe las opciones y, si `SnakeC` no es `null`, llama a `SnakeC.MoverMenu()`. Esa serpiente es decorativa y se mueve mientras aparece el menú.

**`Teclado(ref bool ejecucion, ref bool jugar, Snake snake)`**

Comprueba si hay una tecla disponible. ENTER pone `jugar` en `true`, limpia la consola, vuelve a dibujar el marco e inicializa la serpiente de la partida. ESC pone `ejecucion` en `false`.

La palabra clave `ref` permite que el método modifique las variables originales que recibió, no solamente copias locales.

**`GameOver(string texto)`**

Limpia la consola, dibuja el marco y muestra el texto recibido. Después espera tres segundos mediante `Thread.Sleep(3000)` y vuelve a limpiar y dibujar el marco. Este método presenta el mensaje; el cambio del estado del juego se gestiona principalmente con `Vivo` y `jugar`.

## 4. Clase `Snake`: lógica del juego

### Propiedades principales

| Propiedad                       | Significado                                                                                  |
| ------------------------------- | -------------------------------------------------------------------------------------------- |
| `Cabeza` (`Point`)              | Coordenadas actuales de la cabeza.                                                           |
| `Cuerpo` (`List<Point>`)        | Lista ordenada con las coordenadas de los segmentos del cuerpo; no incluye la cabeza actual. |
| `DireccionActual` (`Direccion`) | Dirección en la que avanza la cabeza.                                                        |
| `Vivo` (`bool`)                 | Indica si la partida debe continuar.                                                         |
| `Comiendo` (`bool`)             | Señala que la serpiente acaba de comer y debe crecer en el siguiente movimiento del cuerpo.  |
| `Puntaje`                       | Puntos de la partida actual.                                                                 |
| `PuntajeMaximo`                 | Mejor puntuación registrada durante la ejecución actual del programa.                        |
| `ComidaC`                       | Referencia al objeto `Comida`.                                                               |
| `VentanaC`                      | Referencia a la ventana que contiene los límites del juego.                                  |

`Point` representa una posición mediante las coordenadas enteras `X` e `Y`. En una consola, normalmente `X` aumenta hacia la derecha y `Y` aumenta hacia abajo.

`List<Point>` permite mantener las posiciones de los segmentos en orden y añadir o eliminar elementos.

### `Init()`

Reinicia la partida: limpia la consola, devuelve la cabeza a la posición inicial, vacía el cuerpo anterior, crea dos segmentos iniciales, pone `Vivo` en `true`, establece la dirección hacia la derecha y pone el puntaje actual en cero. Si ya existe un objeto de comida, solicita una nueva posición.

`PuntajeMaximo` no se reinicia aquí; por eso puede conservar el récord entre partidas mientras el programa siga abierto.

### `IniciarCuerpo(int partes)`

Empieza una coordenada a la izquierda de la cabeza y repite el proceso `partes` veces. En cada repetición dibuja un segmento, añade su coordenada a `Cuerpo` y mueve la coordenada temporal una posición hacia la izquierda.

### `Mover()`: un ciclo de movimiento

Este método organiza una actualización en el siguiente orden:

1. `Teclado()` comprueba si se pulsó una flecha.
2. Guarda la posición anterior de la cabeza en `posCabezaAnterior`.
3. `MoverCabeza()` calcula y dibuja la nueva posición.
4. `MoverCuerpo(posCabezaAnterior)` actualiza la lista del cuerpo.
5. `ColisionesComida()` comprueba si la cabeza alcanzó la comida.
6. `ColisionesCuerpo()` comprueba si la cabeza tocó un segmento. Si hay choque, llama a la animación de muerte y muestra `GAME OVER`.

El orden es importante: primero se mueve la cabeza y el cuerpo; después se revisa la comida y finalmente la colisión con el cuerpo.

### `MoverCabeza()`

Primero borra visualmente la posición anterior de la cabeza. Después crea una variable `nuevaCabeza` con la posición actual y usa `switch (DireccionActual)` para sumar o restar uno a `X` o `Y`:

- Derecha: `X++`.
- Izquierda: `X--`.
- Arriba: `Y--`.
- Abajo: `Y++`.

Luego asigna la nueva coordenada a `Cabeza`, llama a `ColisionesMarco()` para comprobar los límites y dibuja la cabeza en su nueva posición.

### `MoverCuerpo(Point posCabezaAnterior)`: cómo se simula el movimiento

Este es el mecanismo central del juego:

1. Dibuja un segmento en la posición donde estaba la cabeza.
2. Inserta esa coordenada al principio de `Cuerpo` con `Cuerpo.Insert(0, posCabezaAnterior)`.
3. Si `Comiendo` es `true`, lo cambia a `false` y no elimina el último segmento.
4. Si `Comiendo` es `false`, borra visualmente el último segmento y lo elimina de la lista con `RemoveAt`.

**Ejemplo:** si la cabeza está en `(8, 4)` y avanza a `(9, 4)`, la posición anterior `(8, 4)` se convierte en el primer segmento del cuerpo. La última posición del cuerpo se elimina para que la serpiente conserve su longitud.

No se desplaza cada segmento individualmente mediante una animación. La lista se actualiza con una posición nueva al principio y, normalmente, una posición menos al final. Eso crea la ilusión de movimiento.

**¿Qué ocurre al comer?** `ColisionesComida()` activa `Comiendo` después de que `MoverCuerpo()` haya corrido. Por ese orden, el crecimiento efectivo sucede en la siguiente actualización: se añade una nueva posición al cuerpo y no se elimina la última.

### `Teclado()`

Usa `Console.KeyAvailable` para comprobar si hay una tecla pendiente y `Console.ReadKey(true)` para leerla sin mostrarla en pantalla.

Antes de cambiar la dirección, verifica que no sea la dirección opuesta. Por ejemplo, si la serpiente va hacia la derecha, no permite cambiar directamente hacia la izquierda. Esto evita un giro de 180 grados en un solo movimiento.

### `ColisionesMarco()`

Comprueba si la cabeza alcanzó o sobrepasó uno de los límites. Si sale por un lado, la coloca en la posición interior del lado opuesto. En consecuencia, las paredes funcionan como portales y no como obstáculos mortales.

Para este marco, las coordenadas jugables son `X = 6..58` y `Y = 4..17`.

### `ColisionesComida()`

Compara las coordenadas de `Cabeza` y `ComidaC.Posicion`. Si coinciden:

- activa `Comiendo`;
- aumenta `Puntaje`;
- actualiza `PuntajeMaximo` si el puntaje nuevo es mayor;
- llama a `GenerarComida(this)` para colocar otra comida.

Si `GenerarComida` devuelve `false`, el código establece `Vivo = false` y muestra `JUEGO COMPLETADO`.

### `ColisionesCuerpo()`

Recorre cada coordenada de `Cuerpo` con `foreach`. Si una coordenada coincide con la de la cabeza, establece `Vivo = false` y devuelve `true`. Si termina el recorrido sin coincidencias, devuelve `false`.

### `Muerte()`

Recorre los segmentos del cuerpo, omite cualquier posición que coincida con la cabeza, dibuja el carácter `░` en los demás segmentos y hace una pausa de 120 milisegundos entre ellos. Es una animación sencilla de fin de partida.

### `Informacion(int dist1, int dist2)`

Escribe el puntaje y el récord por encima del borde superior del marco. `dist1` y `dist2` se usan como desplazamientos horizontales para ubicar los textos.

### `MoverMenu()`

Mueve la serpiente decorativa del menú mediante `MoverCabeza()` y `MoverCuerpo()`. No procesa las flechas del jugador ni comprueba comida o colisión con el cuerpo como lo hace `Mover()`.

## 5. Clase `Comida`: posición aleatoria

### Propiedades

- `Posicion` (`Point`): coordenadas en las que aparece la comida.
- `Color`: color con el que se dibuja.
- `VentanaC`: referencia a la ventana y a sus límites.

### `Dibujar()`

Establece el color, sitúa el cursor en `Posicion` y escribe el carácter `█`.

### `GenerarComida(Snake snake)`

Este método devuelve un `bool`: `true` significa que pudo colocar la comida; `false` significa que el tablero está lleno según el cálculo del programa.

El procedimiento es:

1. Calcula la longitud como `snake.Cuerpo.Count + 1`, contando la cabeza.
2. Si `VentanaC.Area - longitudSnake <= 0`, devuelve `false`: no queda espacio para otra comida.
3. Usa `Random` para generar coordenadas dentro del área interior del marco.
4. Recorre el cuerpo y comprueba que la posición nueva no coincida con un segmento ni con la cabeza.
5. Si la posición está ocupada, se llama de nuevo a `GenerarComida(snake)`; esto es **recursividad**.
6. Si la posición está libre, la guarda en `Posicion`, dibuja la comida y devuelve `true`.

La recursividad ocurre porque el método se llama a sí mismo si escoge una posición ocupada. La idea es volver a intentar con otra coordenada.

**Limitación técnica:** en un tablero muy lleno, pueden necesitarse muchos intentos recursivos. Una solución más robusta sería usar un bucle que siga generando posiciones hasta encontrar una libre, o construir una lista de posiciones disponibles y elegir una de ellas.

## 6. Clase `Program`: coordinación

Los campos estáticos `ejecucion`, `jugar`, `ventana`, `snake` y `comida` son accesibles desde los métodos estáticos de `Program`.

### `Iniciar()`

Define los límites, crea la ventana, crea la serpiente principal y la comida, y conecta las referencias entre los objetos. Después crea otra serpiente, de otro color y más larga, que sirve como decoración del menú.

### `Game()`

El `while (ejecucion)` controla la vida general de la aplicación. Dentro, muestra el menú y lee la selección. El `while (jugar)` controla una partida activa: muestra los puntos, mueve la serpiente, comprueba `Vivo` y espera un intervalo.

Cuando `Vivo` es `false`, el ciclo de partida pone `jugar` en `false` y reinicia el puntaje actual. El récord permanece en memoria porque `PuntajeMaximo` no se restablece en ese punto.

## 7. Conceptos de C# que conviene saber explicar

**Clase y objeto.** Una clase define datos y comportamientos; un objeto es una instancia concreta de esa clase. Por ejemplo, `Snake` es la clase y la variable `snake` referencia a la serpiente usada en la partida.

**Constructor.** Es el método especial que se ejecuta al crear un objeto. Recibe datos iniciales y prepara sus propiedades.

**Propiedades (`get; set;`).** Permiten consultar y asignar valores mediante una interfaz de propiedad.

**`bool`.** Solo representa `true` o `false`. Aquí controla estados como `Vivo`, `Comiendo`, `ejecucion` y `jugar`.

**`enum`.** `Direccion` define un conjunto limitado de valores con nombre. Evita representar las direcciones con números o cadenas arbitrarias.

**`Point`.** Guarda las coordenadas `X` e `Y`. Cuando se escribe `Point p = Cabeza`, se copia el valor de la coordenada; por eso el código modifica `p` y luego asigna `Cabeza = p`.

**`List<Point>`.** Es una lista de coordenadas. `Insert(0, valor)` agrega al principio, `RemoveAt(indice)` elimina un elemento, `Count` informa cuántos hay y `Clear()` elimina todos los elementos.

**`foreach`.** Recorre los elementos de una colección sin tener que manejar manualmente un índice.

**`switch`.** Selecciona una acción entre varios casos; aquí se utiliza para mover la cabeza según la dirección.

**`ref`.** Permite que un método modifique la variable original recibida como argumento. En este caso, `Ventana.Teclado` puede cambiar `ejecucion` y `jugar` en `Program`.

**`Random`.** Produce valores pseudoaleatorios; se usa para escoger las coordenadas de la comida.

**`Thread.Sleep(...)`.** Detiene temporalmente el hilo actual. Se usa para controlar la velocidad de la partida y para las pausas de las animaciones.

## 8. Preguntas probables del profesor

### ¿Por qué separaste el programa en cuatro clases?

Para separar responsabilidades: una administra la consola y el marco, otra maneja la serpiente, otra genera la comida y `Program` coordina la ejecución. Eso hace el código más organizado y facilita localizar la lógica de cada función.

### ¿Cómo se mueve la serpiente?

La cabeza cambia una coordenada según la dirección. Luego se inserta su posición anterior al inicio de la lista del cuerpo y, normalmente, se elimina el último segmento. Al cambiar las coordenadas que se dibujan, se simula el movimiento.

### ¿Por qué se usa una lista para el cuerpo?

Porque el cuerpo tiene una cantidad variable de segmentos y cada segmento ocupa una coordenada. Una lista permite añadir al inicio y quitar al final con operaciones directas.

### ¿Cómo crece al comer?

Cuando la cabeza coincide con la comida, `ColisionesComida()` activa `Comiendo`. En la siguiente actualización de `MoverCuerpo()`, se conserva el último segmento en vez de eliminarlo, por lo que la serpiente aumenta su longitud.

### ¿Cómo se evita que la comida aparezca sobre la serpiente?

Se genera una coordenada aleatoria y se compara con las posiciones del cuerpo y de la cabeza. Si está ocupada, el método intenta de nuevo mediante una llamada recursiva.

### ¿Qué es la recursividad en este código?

Es una llamada de un método a sí mismo. `GenerarComida()` vuelve a llamarse cuando la posición aleatoria está ocupada, para intentar encontrar otra. Su limitación es que demasiados intentos pueden acumular llamadas; un bucle podría ser más seguro.

### ¿Cómo funcionan las paredes?

`ColisionesMarco()` detecta si la cabeza alcanzó un límite y la coloca en el interior del lado contrario. Por eso atravesar una pared no termina la partida.

### ¿Cómo se detecta una colisión con el cuerpo?

`ColisionesCuerpo()` recorre la lista y compara cada punto con la posición de la cabeza. Si encuentra una coincidencia, devuelve `true` y establece `Vivo = false`.

### ¿Qué diferencia hay entre `ejecucion`, `jugar` y `Vivo`?

`ejecucion` determina si la aplicación sigue abierta; `jugar` indica si hay una partida activa; `Vivo` indica si la serpiente sigue viva en esa partida.

### ¿Por qué hay dos bucles `while`?

El exterior mantiene funcionando la aplicación y permite volver al menú. El interior ejecuta las actualizaciones de una partida concreta y termina cuando `jugar` pasa a `false`.

### ¿El récord se guarda para la próxima vez que abra el programa?

No. `PuntajeMaximo` permanece en memoria entre partidas de la misma ejecución, pero el programa no lo escribe en un archivo. Al cerrar la aplicación, ese valor se pierde. Para conservarlo habría que leerlo y escribirlo en un archivo, por ejemplo TXT.

### ¿Qué pasa si se ocupa todo el tablero?

`GenerarComida()` compara la longitud de la serpiente con el área disponible. Si no queda ninguna posición libre según ese cálculo, devuelve `false` y el juego muestra `JUEGO COMPLETADO`.

### ¿Qué hace `ref` en el método del teclado del menú?

Permite que el método cambie directamente las variables `ejecucion` y `jugar` que pertenecen a `Program`. Sin `ref`, los parámetros de tipo `bool` recibirían copias de los valores.

## 9. Detalles que conviene no explicar mal

1. **El récord no se guarda en TXT.** Solo se conserva en memoria mientras el programa está ejecutándose.
2. **El crecimiento ocurre en el movimiento siguiente.** `Comiendo` se activa en `ColisionesComida()`, después de que `MoverCuerpo()` ya se haya ejecutado en ese ciclo.
3. **La recursividad no es necesariamente la solución más robusta.** Puede acumular llamadas si quedan pocas posiciones libres. No afirmes que siempre encontrará una posición de inmediato.
4. **`GameOver()` muestra el mensaje, pero no controla por sí solo todo el estado del juego.** La salida del ciclo depende también de variables como `Vivo` y `jugar`.
5. **La serpiente del menú no es la serpiente de la partida.** `Iniciar()` crea dos objetos `Snake`: la principal y otra decorativa asignada a `ventana.SnakeC`.
6. **`Console.SetWindowSize()` depende del entorno de consola.** Si el tamaño solicitado no es compatible con la ventana o el terminal, puede producir problemas. Eso es una consideración de ejecución, no parte del algoritmo de Snake.
7. **`Init()` no reinicia explícitamente `Comiendo`.** Si la partida termina justo cuando `Comiendo` sigue en `true` —por ejemplo, al completar el tablero—, ese estado podría afectar al primer movimiento de la partida siguiente. Una mejora sería asignar `Comiendo = false` dentro de `Init()`.

## 10. Guion breve para presentarlo

> El programa está separado en cuatro clases. `Ventana` configura la consola y dibuja el marco y el menú. `Snake` guarda las coordenadas de la cabeza y del cuerpo, maneja la dirección, el movimiento, las colisiones y el puntaje. `Comida` genera una posición aleatoria y vuelve a intentarlo si cae sobre la serpiente. `Program` crea los objetos y coordina el menú y la partida.
>
> El movimiento se simula guardando la posición anterior de la cabeza al inicio de la lista del cuerpo y eliminando el último segmento. Cuando la serpiente come, se conserva ese último segmento en la siguiente actualización y así crece. Las flechas cambian la dirección, pero se bloquean los giros de 180 grados. Las paredes conectan con el lado opuesto; en cambio, chocar con el propio cuerpo termina la partida. El récord se mantiene durante la ejecución, pero todavía no se guarda en un archivo.

## 11. Cómo estudiar esta guía

No memorices cada método palabra por palabra. Practica explicando estas tres cosas sin mirar el documento:

1. El flujo desde `Main()` hasta una partida activa.
2. El orden de operaciones dentro de `Snake.Mover()`.
3. Cómo `Cuerpo.Insert(0, ...)`, `RemoveAt(...)` y `Comiendo` simulan el desplazamiento y el crecimiento.

Si puedes explicar esas tres partes y justificar qué responsabilidad tiene cada clase, tendrás una base sólida para responder preguntas sobre el código.

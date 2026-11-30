# DeliveryRoutes - Taller de Archivos Planos y Grafos

## Descripción

Esta aplicación fue desarrollada en C# utilizando .NET 8.

El objetivo consiste en determinar una ruta eficiente para un
domiciliario que debe recoger y entregar diferentes paquetes dentro
de una ciudad.

La ciudad se representa mediante un grafo dirigido y ponderado.

Cada ubicación es un vértice y cada calle es una arista. El peso de
la arista corresponde a la distancia de la calle en metros.

Las calles pueden ser:

- OneWay: solamente permiten desplazarse en una dirección.
- TwoWay: permiten desplazarse en ambas direcciones.

## Estructura del proyecto

La lógica principal está separada en la carpeta Backend.

- Edge.cs: representa una arista del grafo.
- Graph.cs: implementa la lista de adyacencia.
- CityFile.cs: carga y valida el archivo de la ciudad.
- Package.cs: representa un paquete.
- PackageFile.cs: carga las tareas de recogida y entrega.
- ShortestPaths.cs: implementa Dijkstra.
- Stop.cs: representa una parada.
- RoutePlanner.cs: construye y mejora la ruta.
- RoutePrinter.cs: presenta el resultado.
- Program.cs: ejecuta la aplicación.

## Algoritmo de caminos mínimos

Se utiliza el algoritmo de Dijkstra.

Dijkstra permite encontrar el camino de menor distancia desde un
punto de origen hacia los demás vértices del grafo.

Se utiliza PriorityQueue para procesar primero la ubicación cuya
distancia acumulada es menor.

No se utiliza BFS porque las calles tienen diferentes distancias.
BFS encontraría el camino con menor cantidad de aristas, pero no
necesariamente el camino con menor distancia.

## Orden de recogidas y entregas

Cada paquete tiene dos tareas:

1. Pickup.
2. Delivery.

La entrega nunca puede ocurrir antes de la recogida.

Para los casos pequeños el programa utiliza una búsqueda exacta con
poda. Esto permite comprobar el mejor resultado posible.

Para el problema de 30 paquetes no resulta práctico probar todas las
posibilidades, ya que la cantidad de órdenes válidos es extremadamente
grande.

Por esta razón se utiliza una heurística.

La estrategia es:

1. Tomar los paquetes en diferentes órdenes iniciales.
2. Insertar cada recogida y entrega en las posiciones que producen
   el menor recorrido.
3. Reubicar los paquetes para intentar disminuir nuevamente la
   distancia.
4. Repetir el procedimiento mientras existan mejoras.
5. Realizar 80 reinicios y conservar la mejor ruta encontrada.

La heurística mantiene siempre la condición de que la recogida
aparezca antes de la entrega.

## Validación

El método IsValid comprueba que:

- cada paquete se recoja una sola vez;
- cada paquete se entregue una sola vez;
- ningún paquete sea entregado antes de haber sido recogido;
- todos los paquetes terminen entregados.

Los archivos también son validados al momento de cargarse.

## Ejemplo pequeño

Para ejecutar el ejemplo pequeño:

dotnet run -- city_mini.txt packages_mini.txt A

El caso pequeño se resuelve mediante búsqueda exacta.

## Ejecución del caso principal

Para ejecutar el problema completo:

dotnet run -- city.txt packages.txt D

## Compilación

dotnet build

## Consideraciones

Pasar físicamente por una ubicación no significa que se deba ejecutar
una tarea pendiente en ese lugar.

Una tarea se ejecuta únicamente cuando esa ubicación es seleccionada
como parada.

Por este motivo las ubicaciones intermedias recorridas por Dijkstra
aparecen únicamente dentro de la línea "Camino:".

El domiciliario no tiene que regresar obligatoriamente al punto
inicial y no se considera un límite máximo de capacidad.
 ## Resultados de las pruebas

### Caso pequeño

El caso pequeño se ejecuta mediante:

dotnet run -- city_mini.txt packages_mini.txt A

La ejecución permite validar el funcionamiento del algoritmo con un
conjunto reducido de ubicaciones y paquetes.

Como resultado muestra 2.44 km

### Caso principal

El caso principal se ejecuta mediante:

dotnet run -- city.txt packages.txt D

En la ejecución realizada se obtuvo:

Todos los paquetes fueron recogidos y entregados.

Recorrido total: 31.33 km

El resultado confirma que todas las operaciones de recogida y entrega
fueron completadas por una ruta válida.

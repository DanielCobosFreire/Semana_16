Análisis de la Estructura de Datos Utilizada
Se seleccionó una lista de adyacencia para representar el grafo de vuelos. Se eligió esta estructura por las siguientes razones:

    Ventajas:

        Eficiencia de Espacio: Para grafos dispersos (como una red de vuelos, donde no hay vuelos directos entre la mayoría de los pares de ciudades posibles), una lista de adyacencia consume mucho menos espacio que una matriz de adyacencia (O(V+E) vs O(V2)).

        Eficiencia de Exploración: Permite encontrar rápidamente todos los vecinos de un nodo dado, lo cual es el paso fundamental en el bucle principal del algoritmo de Dijkstra. Solo se recorre la lista de adyacencia de cada nodo.

        Facilidad para Añadir Nuevos Nodos y Aristas: Agregar una nueva ciudad o un nuevo vuelo es una operación de tiempo constante u O(V) en el peor de los casos para añadir una ciudad si es una nueva clave en el diccionario, y constante para añadir un vuelo a la lista de vecinos de una ciudad existente.

    Desventajas:

        Eficiencia de Consulta de Aristas: Determinar si existe un vuelo directo entre dos ciudades arbitrarias puede tomar tiempo lineal O(grado(v)) en el peor de los casos, a diferencia de la matriz de adyacencia que es tiempo constante O(1). No obstante, para el algoritmo de Dijkstra, esta operación específica no es la más frecuente, sino la de explorar vecinos.

En comparación con una matriz de adyacencia, la lista de adyacencia es la opción superior para este tipo de aplicación debido a la dispersión de la red de vuelos y la naturaleza de las operaciones algorítmicas requeridas.

![Logo Caja Arequipa](https://www.cajaarequipa.pe/wp-content/uploads/2020/07/boton-1-logo.png)
# 👛 Billetera Movil Caja Arequipa

## Contexto

Bruno Cárdenas, ingeniero de software del equipo de canales digitales de la Caja Municipal de Arequipa, cierra su laptop de madrugada con el mismo problema abierto: el módulo que registra las operaciones de la billetera móvil volvió a demorar los abonos en el pico de fin de mes y la jefatura le pidió un diagnóstico para el lunes. <br>
Al revisar el Reporte del Sistema Nacional de Pagos del BCRP dimensiona el terreno que pisa: la interoperabilidad entre billeteras ya supera los 263 millones de transacciones al mes [F1]. Su módulo, montado sobre arreglos estáticos que se reordenan en cada inserción, nació para otra escala. Las transferencias inmediatas vía CCE, que ya alcanzan 34 millones mensuales [F3], duplican sus tiempos de respuesta en cada pico. <br>
El comité de tecnología le dio tres semanas: si su prototipo no demuestra que las operaciones pueden encolarse, revertirse y consultarse con estructuras dinámicas, la gerencia tercerizará el rediseño completo. Y en el área rural donde operan varias agencias solo el 23,6% de los hogares cuenta con internet [F2], así que los reintentos deben resolverse localmente, dentro del marco de interoperabilidad del Decreto Legislativo N.° 1412 [F4]. <br>
El lunes, antes de que Bruno termine de exponer el diagnóstico, el gerente de TI corta la reunión y formaliza el encargo por correo: no quiere más láminas, quiere ver funcionando un prototipo que simule el ciclo completo de una operación. La cola de llegada debe respetar el orden de arribo de esos 34 millones de transferencias inmediatas mensuales [F3] que documenta el Reporte del Sistema Nacional de Pagos del BCRP [F1]; una pila debe permitir revertir el último abono errado; un árbol de búsqueda debe responder consultas por código de operación sin recorrer todo el registro; y un grafo debe modelar las rutas de sincronización entre agencias con conectividad intermitente. El desafío que Bruno traslada a tu equipo es implementar esa solución en un lenguaje demandado por el mercado con entorno gráfico, documentar cada decisión de diseño y sostenerla ante un comité que preferiría comprar antes que construir.


## 📋 Características principales

* 🧮 Arquitectura modular y organizada por capas. 
* 👥 Control de acceso basado en roles (RBAC).
* 🗄️ Estructuras de datos construidas con nodos propios y algoritmos especializados.
* 🔒 Integridad contable y validación de reglas de negocio.
* 📄 Interfaz limpia organizada por pestañas (TabControl)

# 📁 Estructura del proyecto

```text
BilleteraDigital/
├── BilleteraDigital.csproj          # Configuración del proyecto (.NET / Windows Forms)
├── Program.cs                       # Punto de entrada (lanza FormPortalInicio)
│
├── FormPortalInicio.cs              # Pantalla de Login / Control de Acceso (Ventanilla vs. Plataforma)
├── FormPortalInicio.Designer.cs     # Diseñador del formulario de inicio
│
├── Form1.cs                         # Monitor principal con TabControl, lógica de negocio y permisos por rol
├── Form1.Designer.cs                # Diseñador de Form1
│
├── Entidades/                       # Modelos de dominio del sistema
│   ├── Operacion.cs                 # Datos de cada transacción y estado transaccional
│   ├── NodoOperacion.cs             # Nodo enlazado que encapsula una Operacion y puntero(s) al siguiente nodo
│   └── CuentaBancaria.cs            # Datos del titular, cuenta y saldo disponible
│
└── Estructuras/                     # Estructuras de datos y algoritmos
    ├── ColaTransacciones.cs         # Cola FIFO con nodos propios y control de capacidad / backpressure
    ├── PilaReversiones.cs           # Pila LIFO con nodos propios para extornos y restauración de saldo
    ├── ListaHistorial.cs            # Lista enlazada con nodos propios para bitácora de auditoría
    ├── ArbolBusquedaOperaciones.cs  # Árbol binario de búsqueda (BST) y validación de código único
    └── GrafoRedAgencias.cs          # Grafo de agencias/nodos y ruta mínima con algoritmo de Dijkstra
```


# 🖥️ Interfaz Grafica


## 1. Ingesta y Cola de Ráfagas (FIFO - First-In, First-Out)

- **Qué hace:** Recibe las transferencias provenientes de distintos canales (como Agencia Camaná o la app móvil) y las forma en estricto orden de llegada.

- **Control de picos (Backpressure):** Tiene un límite estricto de 15 transacciones en espera (Capacidad: 0 / 15). Cuando presionas Pico (20 TX), el sistema absorbe las 15 primeras en memoria y rechaza las 5 excedentes con una alerta HTTP 429, evitando que una avalancha de operaciones de fin de mes desborde la memoria RAM o congele el servidor.

## 2. Motor y Pila de Reversas (LIFO - Last-In, First-Out)

- **Qué hace:** El botón verde (Procesar Siguiente en Cola) extrae la operación más antigua de la cola, la consolida y la coloca en la cima de la Pila de Compensación (en la captura se ve OP3491 en el tope sobre OP2779).

- **Reversión atómica:** Si ocurre una caída de red o un abono errado, el botón rojo (Revertir Último Abono) extrae el elemento superior de la pila (Pop), extorna exactamente la última operación ejecutada en tiempo O(1) y deja constancia en el historial (REV-OP7252, REV-OP6020, REV-OP3569).

## 3. Índice Rápido BST (O(log n)) y Bitácora General (Lista Enlazada Simple)

- **Bitácora General:** Es una lista enlazada simple que crece dinámicamente nodo por nodo sin desperdiciar memoria contigua (a diferencia de un arreglo estático). Guarda la auditoría completa tanto de transferencias exitosas como de reversiones.

- **Índice BST:** Cada operación procesada se indexa simultáneamente en un Árbol Binario de Búsqueda ordenado por su código (OP...). Al consultar OP7252, el árbol la localizó en solo 3 pasos en lugar de recorrer secuencialmente los 6 registros de la bitácora lineal, demostrando el ahorro de rendimiento (O(log n) vs O(n)).

## 4. Grafo de Red y Sincronización Rural (Algoritmo de Dijkstra)

- **Qué hace:** Modela las agencias urbanas, rurales y nodos intermedios como vértices conectados por enlaces ponderados según su latencia en milisegundos.

- **Resiliencia en zonas rurales:** Ante intermitencias de conectividad en agencias alejadas, calcula automáticamente la ruta de menor latencia para sincronizar los datos pendientes. En la captura, determinó que el enlace óptimo desde Agencia Pedregal hacia Nodo Intermedio Yura toma 55 ms directos, evitando desvíos más lentos a través de Camaná.

# 🔐 Credenciales de acceso

El sistema cuenta con usuarios de prueba preconfigurados.

### 👤 Plataforma

### 👤 Ventanilla


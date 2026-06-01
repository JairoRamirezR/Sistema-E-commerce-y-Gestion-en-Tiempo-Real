# Sistema E-commerce con Gestión en Tiempo Real

Una plataforma web de comercio electrónico orientada al sector gastronómico y de servicios de alimentación, diseñada para automatizar el ciclo completo desde la toma de pedidos en línea hasta su preparación. El núcleo innovador del sistema radica en su módulo de gestión en tiempo real, el cual vincula de manera inmediata las órdenes realizadas por los clientes con un panel dinámico en cocina, optimizando los tiempos de respuesta, mejorando la comunicación interna y eliminando los retrasos operativos.

## Objetivos del Proyecto

- **Sincronización Inmediata en Cocina:** Automatizar el flujo de comandas digitales, logrando que cada orden confirmada por un cliente aparezca instantáneamente en la pantalla de preparación del personal de cocina.
- **Eficiencia Operativa:** Sustituir los métodos tradicionales de comunicación interna por un ecosistema digital reactivo que reduce errores humanos en la preparación de pedidos.
- **Experiencia de Usuario Fluida:** Ofrecer una interfaz intuitiva para el consumidor final junto con un back-office ágil y de alta disponibilidad para los operadores del negocio.

---

## Stack Tecnológico y Arquitectura

La plataforma fue construida utilizando un enfoque de arquitectura limpia y estructurada, garantizando la mantenibilidad, el rendimiento bajo concurrencia y la separación de responsabilidades.

### **Backend & Lógica de Negocio**
- **Lenguaje:** C# (.NET)
- **Patrón Arquitectónico:** Modelo-Vista-Controlador (MVC) / Arquitectura en Capas (Presentación, Lógica de Negocio y Acceso a Datos).
- **Comunicación en Tiempo Real:** Implementación de lógica asíncrona/reactiva dedicada a la distribución inmediata de paquetes de datos desde la transacción del cliente hacia la cola de producción en cocina.
- **Seguridad:** Autenticación y autorización basada en roles (Administrador, Personal de Cocina, Cliente) y protección de rutas comerciales.

### **Persistencia de Datos**
- **Motor de Base de Datos:** Microsoft SQL Server
- **Acceso a Datos:** Procedimientos almacenados optimizados y consultas estructuradas para mitigar la redundancia de datos y garantizar transacciones seguras y consistentes.
- **Estructura:** Modelo relacional completamente normalizado para el manejo de productos, clientes, órdenes y detalles transaccionales.

### **Frontend**
- **Vistas:** Razor Pages HTML5 y CSS3 con diseño responsivo, adaptado tanto para los clientes que ordenan desde dispositivos móviles como para las pantallas fijas utilizadas en el entorno de la cocina.
- **Interactividad Reactiva:** JavaScript dinámico (AJAX) para la actualización en tiempo real de la lista de preparación en cocina sin necesidad de recargas completas del navegador.

---

## Características Principales

### Módulo de Clientes (E-commerce Front-End)
- **Catálogo de Productos Dinámico:** Visualización estructurada del menú o catálogo de artículos disponibles para compra, clasificados por categorías.
- **Carrito de Compras Asíncrono:** Adición, modificación y gestión de productos en la intención de compra con actualización de montos en tiempo real.
- **Confirmación de Pedidos:** Flujo de checkout limpio que procesa la transacción y dispara de forma automatizada los eventos hacia el área de producción.

### Módulo de Gestión y Operaciones (Back-Office y Cocina)
- **Panel de Cocina en Tiempo Real:** Pantalla interactiva que recibe instantáneamente las nuevas órdenes de los clientes, mostrando el desglose detallado de los artículos para su inmediata preparación.
- **Control del Estado de las Órdenes:** Capacidad del personal para actualizar el flujo o estado del pedido (ej. En Preparación, Listo, Entregado).
- **Módulo Administrativo (CRUD):** Panel de control centralizado para la gestión integral del catálogo de productos, categorías y usuarios del sistema.

---

## Diseño de la Base de Datos

El motor transaccional está respaldado por un esquema relacional robusto en **SQL Server**. Las principales entidades del dominio incluyen:

- `Usuarios` / `Clientes`: Control de perfiles, credenciales de acceso y asignación de roles del sistema.
- `Productos` / `Categorias`: Registro parametrizado de los artículos ofertados con sus respectivas especificaciones.
- `Carrito` / `DetalleCarrito`: Persistencia temporal de los artículos seleccionados por el cliente antes de procesar la compra.
- `Ordenes` / `DetalleOrdenes`: Registro histórico e inmutable de las transacciones, esencial para el mapeo físico de los artículos que deben ser preparados e impresos visualmente en la lista de la cocina.

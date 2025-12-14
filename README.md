Sistema de Gestión de Inventario y Transacciones

Aplicación full-stack para la gestión de productos y transacciones de inventario, desarrollada con ASP.NET Core Web API y Angular, que permite realizar operaciones CRUD completas, paginación, filtros y registro de transacciones.

1. Requisitos

    Antes de ejecutar el proyecto en local, asegúrate de tener instalado:

    Backend
        .NET SDK 8.0 o superior
        SQL Server (LocalDB o instancia local)
        VS Code
        Git

    Frontend
        Node.js 20+
        npm 10+
        Angular CLI 17+


2. Ejecución del Backend (API) Rutas Microservicios: /Backend/ProductService  |  /Backend/TransactionService
    Clonar el repositorio
        git clone https://github.com/RobertoGarc/Prueba-Tecnica---Inventario-y-Transacciones.git
        cd backend

    Configurar la cadena de conexión (HACER ESTO PARA AMBOS MICROSERVICIOS: )
        Editar appsettings.json:
        "ConnectionStrings": {
            "DefaultConnection": "Server=localhost;Database=InventoryDb;Trusted_Connection=True;TrustServerCertificate=True;"
        }

    Importar script de Base de datos
        En SQL Server 2022 crear la base de datos "InventoryDb" tal como está en la cadena de conexión
        Importar los scripts ubicados en el archivo scriptBd.sql que está en la raíz del proyecto
    
    Ejecutar comando: dotnet run (HACER ESTO PARA AMBOS MICROSERVICIOS: )

    La API de ProductoService quedará disponible en: https://localhost:5117
        Comprobar con swagger http://localhost:5117/swagger/index.html 
    La API de TransactionService quedará disponible en: http://localhost:5233
        Comprobar con swagger http://localhost:5233/swagger/index.html  


3. Ejecución del Frontend (Angular)
    Ir al proyecto frontend
    cd frontend

    Instalar dependencias
    npm install

     Ejecutar la aplicación
    ng serve

    La aplicación estará disponible en:
    http://localhost:4200


4. Funcionalidades Implementadas
    Productos
        Listado dinámico con paginación
        ![Listado de productos](capturas-evidencia/listado-de-productos.png)
        ![Listado de productos](capturas-evidencia/listado-de-productos2.png)

        Creación de productos
    ![Creacion de productos](capturas-evidencia/creacion-de-productos.png)
        ![Creacion de productos](capturas-evidencia/creacion-de-productos2.png)


        Edición de productos
    ![Edición de productos](capturas-evidencia/edicion-de-productos.png)
        ![Edición de productos](capturas-evidencia/edicion-de-productos2.png)

        Eliminación de productos
    ![Eliminación de productos](capturas-evidencia/eliminacion-de-productos.png)
        ![Eliminación de productos](capturas-evidencia/eliminacion-de-productos2.png)


    Transacciones

        Registro de compras y ventas con seleccion en lista desplegable de productos, y suma o resta del stock si es compra o venta

    ![Transacciones](capturas-evidencia/transacciones.png)
        ![Transacciones](capturas-evidencia/transacciones2.png)
        ![Transacciones](capturas-evidencia/transacciones3.png)



Consideraciones Técnicas

    La API implementa paginación y filtros mediante parámetros query.

    Angular consume la API usando HttpClient.

    Se utiliza arquitectura standalone components.

    El manejo de errores HTTP se realiza a nivel de servicio.


Autor

    Roberto Daniel
    Evaluación técnica – Full Stack Developer


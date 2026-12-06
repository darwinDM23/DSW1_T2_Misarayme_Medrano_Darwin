CREATE DATABASE BDVEHICULOS2026;
GO

USE BDVEHICULOS2026;
GO

CREATE TABLE Vehiculos
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Placa VARCHAR(10) NOT NULL,
    Marca VARCHAR(60) NOT NULL,
    Modelo VARCHAR(60) NOT NULL,
    Anio INT NOT NULL,
    Precio DECIMAL(10,2) NOT NULL,
    Estado VARCHAR(20) NOT NULL
);
GO


-- para probar listado, búsqueda y reserva

        INSERT INTO Vehiculos (Placa, Marca, Modelo, Anio, Precio, Estado) VALUES
        ('ABC-123', 'Toyota', 'Corolla', 2024, 150.00, 'Disponible'),
        ('XYZ-789', 'Hyundai', 'Tucson', 2023, 210.50, 'Disponible'),
        ('MNO-456', 'Kia', 'Sportage', 2025, 230.00, 'Mantenimiento');

GO


-- Para listar todos los vehículos

            CREATE OR ALTER PROCEDURE usp_ListarVehiculos
            AS
            BEGIN
                SELECT Id, Placa, Marca, Modelo, Anio, Precio, Estado
                FROM Vehiculos
                ORDER BY Id DESC;
            END
            GO


-- Para Registrar un nuevo vehículo

CREATE OR ALTER PROCEDURE usp_RegistrarVehiculo
    @Placa VARCHAR(10),
    @Marca VARCHAR(60),
    @Modelo VARCHAR(60),
    @Anio INT,
    @Precio DECIMAL(10,2),
    @Estado VARCHAR(20)
AS
BEGIN
    INSERT INTO Vehiculos (Placa, Marca, Modelo, Anio, Precio, Estado)
    VALUES (@Placa, @Marca, @Modelo, @Anio, @Precio, @Estado);
END
GO


-- Para Actualizar un vehículo

        CREATE OR ALTER PROCEDURE usp_ActualizarVehiculo
            @Id INT,
            @Placa VARCHAR(10),
            @Marca VARCHAR(60),
            @Modelo VARCHAR(60),
            @Anio INT,
            @Precio DECIMAL(10,2),
            @Estado VARCHAR(20)
            AS
            BEGIN
                UPDATE Vehiculos
                SET Placa = @Placa,
                    Marca = @Marca,
                    Modelo = @Modelo,
                    Anio = @Anio,
                    Precio = @Precio,
                    Estado = @Estado
                WHERE Id = @Id;
            END
            GO


-- Para Eliminar un vehículo por Id

        CREATE OR ALTER PROCEDURE usp_EliminarVehiculo
            @Id INT
        AS
        BEGIN
            DELETE FROM Vehiculos WHERE Id = @Id;
        END
        GO


-- para buscar vehículos por Marca y/o Modelo 

           CREATE OR ALTER PROCEDURE usp_BuscarVehiculos
           @Marca VARCHAR(60) = '',
            @Modelo VARCHAR(60) = ''
            AS
            BEGIN
                SELECT Id, Placa, Marca, Modelo, Anio, Precio, Estado
                FROM Vehiculos
                WHERE (@Marca = '' OR Marca LIKE '%' + @Marca + '%')
                  AND (@Modelo = '' OR Modelo LIKE '%' + @Modelo + '%')
                ORDER BY Id DESC;
            END
            GO


-- para obtener detalle de vehículo por Id 

    CREATE OR ALTER PROCEDURE usp_ObtenerVehiculoPorId
        @Id INT
    AS
    BEGIN
        SELECT Id, Placa, Marca, Modelo, Anio, Precio, Estado
        FROM Vehiculos
        WHERE Id = @Id;
    END
    GO
USE VAP_NetCoreApp;
GO

CREATE TABLE Usuarios (
    Id_Usuario INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Nombre VARCHAR(50),
    Edad INT
);
GO

CREATE PROCEDURE sp_obtener_usuarios
AS
BEGIN
    SELECT Id_Usuario, Nombre, Edad FROM Usuarios;
END;
GO

CREATE PROCEDURE sp_obtener_usuario_por_id
    @Id_Usuario INT
AS
BEGIN
    SELECT Id_Usuario, Nombre, Edad FROM Usuarios WHERE Id_Usuario = @Id_Usuario;
END;
GO

CREATE PROCEDURE sp_insertar_usuario
    @Nombre VARCHAR(50),
    @Edad INT
AS
BEGIN
    INSERT INTO Usuarios (Nombre, Edad) 
    VALUES (@Nombre, @Edad);
END;
GO

CREATE PROCEDURE sp_actualizar_usuario
    @Id_Usuario INT,
    @Nombre VARCHAR(50),
    @Edad INT
AS
BEGIN
    UPDATE Usuarios 
    SET Nombre = @Nombre, 
        Edad = @Edad 
    WHERE Id_Usuario = @Id_Usuario;
END;
GO

CREATE PROCEDURE sp_eliminar_usuario
    @Id_Usuario INT
AS
BEGIN
    DELETE FROM Usuarios 
    WHERE Id_Usuario = @Id_Usuario;
END;
GO

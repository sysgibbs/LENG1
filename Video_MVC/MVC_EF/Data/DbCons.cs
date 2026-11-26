using Microsoft.EntityFrameworkCore;
using MVC_EF.Models;

namespace MVC_EF.Data
{
    public class DbCons : DbContext
    {
        public DbCons (DbContextOptions <DbCons> options ): base (options)
        {

        }

        public DbSet<Usuario> Usuarios {get; set;} = null!;
        protected override void OnModelCreating(ModelBuilder builder)
        {

            builder.Entity<Usuario>().ToTable("Usuarios");
            builder.Entity<Usuario>().HasKey(u => u.Id_Usuario);
            builder.Entity<Usuario>().Property(u => u.Id_Usuario).HasColumnName("Id_Usuario");
            builder.Entity<Usuario>().Property(u => u.Nombre).HasColumnName("Nombre");
            builder.Entity<Usuario>().Property(u => u.Edad).HasColumnName("Edad");



    }

    public List<Usuario> ObtenerUsuarios()
    {
        return Usuarios.FromSqlRaw("EXEC sp_obtener_usuarios").ToList();
    }

    public Usuario? ObtenerUsuarioId(int id)
    {
        return Usuarios
        .FromSql($"EXEC sp_obtener_usuario_por_id @Id_Usuario = {id}")
        .AsEnumerable()
        .FirstOrDefault();
    }

    public int InsertarUsuario(string? nombre, int edad)
    {
        return Database.ExecuteSql(
            $"EXEC sp_insertar_usuario @Nombre = {nombre}, @Edad = {edad}"
        );
    }

    public int ActualizarUsuario(int id, string? nombre, int edad)
    {
        return Database.ExecuteSql(
            $"EXEC sp_actualizar_usuario @ID_Usuario = {id}, @Nombre = {nombre}, @Edad = {edad} "
        );
    }

    public int EliminarUsuario(int id){

        return Database.ExecuteSql(
            $"EXEC sp_eliminar_usuario @Id_Usuario = {id}"
        );
    }
}
}

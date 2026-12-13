namespace InventarioAutopartes.Models
{
    public class Usuario
    {
        public int UsuarioId { get; set; }
        public string Nombres { get; set; } = "";
        public string Apellidos { get; set; } = "";
        public string NombreUsuario { get; set; } = "";
        public int RolId { get; set; }
        public string Rol { get; set; } = "";
        public bool Activo { get; set; }

        public string NombreCompleto => $"{Nombres} {Apellidos}";
    }
}

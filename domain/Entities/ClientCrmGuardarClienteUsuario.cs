namespace domain.Entities;
public class ClientCrmGuardarClienteUsuario
{
    public int? UsuarioId_Actual { get; set; }
    public int? UsuarioId { get; set; }
    public int? ClienteId { get; set; }
    public int? PostventaId { get; set; }
    public int? BtnPostventa { get; set; } 
    public int? BtnComercial { get; set; }
    public string? UsuarioSession { get; set; }
}

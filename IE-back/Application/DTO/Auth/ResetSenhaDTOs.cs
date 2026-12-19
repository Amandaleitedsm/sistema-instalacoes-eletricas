namespace Application.DTO.Auth
{
    public record EsqueciSenhaDTO(string Email);
    public record ValidarCodigoDTO(string Email, string Codigo);
    public record RedefinirSenhaDTO(string Email, string Codigo, string NovaSenha);
}
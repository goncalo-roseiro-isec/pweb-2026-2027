namespace RCLAPI.DTOs;

// Uma referência curta a outro recurso: só o id e o nome.
// Igual à classe com o mesmo nome na RESTfulAPI (ficha 6): o JSON que a API manda
// tem de caber nestas classes, campo a campo.
// No JSON: { "id": 1, "nome": "Fruta Fresca" }.
public class ReferenciaDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
}

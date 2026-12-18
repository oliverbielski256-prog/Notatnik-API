using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace NotesApi.Dtos;

public class CredentialsDto
{
    [Required(AllowEmptyStrings = false)]
    [EmailAddress]
    [MaxLength(256)]
    [JsonPropertyName("email")]
    public string? Email { get; set; }

    [Required(AllowEmptyStrings = false)]
    [MinLength(6)]
    [JsonPropertyName("password")]
    public string? Password { get; set; }
}

public class NoteInputDto
{
    [Required(AllowEmptyStrings = false)]
    [JsonPropertyName("content")]
    public string? Content { get; set; }
}

public class NoteDto
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("content")]
    public string Content { get; set; } = string.Empty;
}

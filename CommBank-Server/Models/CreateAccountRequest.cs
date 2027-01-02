using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace CommBank.Models;

public class CreateAccountRequest
{
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public AccountType AccountType { get; set; }
}
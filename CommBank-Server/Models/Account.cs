
using MongoDB.Bson;
using System.Text.Json.Serialization;
using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations;

namespace CommBank.Models;

public class Account
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [Required(ErrorMessage = "Account number is required.")]
    [Range(1, long.MaxValue, ErrorMessage = "Account number must be positive.")]
    public long? Number { get; set; }

    [Required(ErrorMessage = "Account name is required.")]
    [StringLength(100, MinimumLength = 2)]
    public string? Name { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Balance cannot be negative.")]
    public double Balance { get; set; } = 0;

    [EnumDataType(typeof(AccountType))]
    [JsonConverter(typeof(JsonStringEnumConverter))]
    [BsonRepresentation(BsonType.String)]
    public AccountType AccountType { get; set; }

    [BsonRepresentation(BsonType.ObjectId)]
    public List<string>? TransactionIds { get; set; }
}

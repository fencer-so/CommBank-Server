using System.ComponentModel.DataAnnotations;

namespace CommBank.Models;

interface IUpdatedIcon
{
    string Icon { get; set; }
}

public class UpdatedIcon : IUpdatedIcon
{
    public UpdatedIcon(string icon)
    {
        Icon = icon;
    }

    [Required(ErrorMessage = "Icon is required.")]
    [StringLength(100)]
    public string Icon { get; set; }
}
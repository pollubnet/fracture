using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Fracture.Server.Modules.Chomies.Models;
using Fracture.Server.Modules.Items.Models;

namespace Fracture.Server.Modules.Users.Models;

public class User
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    public required string Username { get; set; }

    /// <summary>
    /// Pozycja gracza w formacie "X,Y"
    /// </summary>
    public string? PlayerPosition { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [InverseProperty(nameof(Item.CreatedBy))]
    [JsonIgnore]
    public virtual ICollection<Item> Items { get; set; } = null!;

    [JsonIgnore]
    public virtual ICollection<Egg> Eggs { get; set; } = [];

    [InverseProperty(nameof(ItemDropped.User))]
    [JsonIgnore]
    public virtual ICollection<ItemDropped> ItemDrops { get; set; } = null!;
}

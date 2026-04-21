using System.ComponentModel.DataAnnotations;

namespace s32866_apbd_c5.Models;

public class Room
{
    private static int counter = 0;
    
    public int Id { get; }
    [Required]
    public string Name { get; set; }
    [Required]
    public int BuildingCode { get; set; }
    public int Floor { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "Capacity musi być większe od zera.")]
    public int Capacity { get; set; }
    public bool HasProjector { get; set; }
    public bool IsActive { get; set; }

    public Room(string name, int buildingCode, int floor, int capacity, bool hasProjector, bool isActive)
    {
        counter++;
        
        Id = counter;
        Name = name;
        BuildingCode = buildingCode;
        Floor = floor;
        Capacity = capacity;
        HasProjector = hasProjector;
        IsActive = isActive;
    }
}
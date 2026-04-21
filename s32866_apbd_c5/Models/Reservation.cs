using System.ComponentModel.DataAnnotations;

namespace s32866_apbd_c5.Models;

public class Reservation
{
    private static int counter = 0;
    
    public int Id { get; }
    public int RoomId { set; get; }
    [Required]
    public string OrganizerName { set; get; }
    [Required]
    public string Topic { set; get; }
    public DateOnly Date { set; get; }
    public TimeOnly StartTime { set; get; }
    public TimeOnly EndTime { set; get; }
    [Required]
    public string Status { set; get; }

    public Reservation(int roomId, string organizerName, string topic, DateOnly date, TimeOnly startTime,
        TimeOnly endTime, string status)
    {
        counter++;

        Id = counter;
        RoomId = roomId;
        OrganizerName = organizerName;
        Topic = topic;
        Date = date;
        StartTime = startTime;
        EndTime = endTime;
        Status = status;
    }
}
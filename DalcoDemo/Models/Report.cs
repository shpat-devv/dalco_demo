namespace DalcoDemo.Models;

public class Report
{
    public int Id { get; set; }
    
    public required string Message { get; set; }
    public required string Difficulties { get; set; }
    public required int Userid { get; set; }
    public required int TaskId { get; set; }
    public required int ProjectId { get; set; }
}
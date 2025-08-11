
using TaskManager.Communication.Enum;

namespace TaskManager.Communication.Requests;
public class RequestTaskJson
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Priority PriotityType { get; set; }
    public DateTime LimitDate { get; set; }
    public Status StatusType { get; set; }

}

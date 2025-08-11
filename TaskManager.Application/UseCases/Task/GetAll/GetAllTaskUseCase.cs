using TaskManager.Communication.Responses;

namespace TaskManager.Application.UseCases.Task.GetAll;
public class GetAllTaskUseCase
{
    public ResponseAllTaskJson Execute()
    {
        return new ResponseAllTaskJson()
        {
            Tasks = new List<ResponseTaskJson>
            {
                new ResponseTaskJson
                {
                    Id = 1,
                    Name = "Estudar programação",
                    Description = "Assistir curso da RockeSeat",
                    LimitDate = new DateTime(year:2025, month:8, day:31)
                }
               
            }
        };
    }
}

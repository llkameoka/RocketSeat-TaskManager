using TaskManager.Communication.Responses;

namespace TaskManager.Application.UseCases.Task.GetById;
public class GetByIdTaskUseCase
{
    public ResponseTaskJson Execute(int id)
    {
        return new ResponseTaskJson 
        { 
            Id = 1,
            Name = "test",
            Description = "test",
            LimitDate = new DateTime(year: 2024, month:8, day:18)
        
        };
    }
}

using TaskManager.Communication.Requests;
using TaskManager.Communication.Responses;

namespace TaskManager.Application.UseCases.Task.Register;
public class RegisterTaskUseCase
{
    public ResponseTaskJson Execute(RequestTaskJson request)
    {
        return new ResponseTaskJson 
        { 
            Id = 1, 
            Name = request.Name, 
            Description = request.Description,
            LimitDate = request.LimitDate,
        };
    }
}

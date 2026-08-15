using Grpc.Core;

namespace CalculatorServer.Services;

public class CalculatorService : Calculator.CalculatorBase
{
    public override Task<AddReply> Add(AddRequest request, ServerCallContext context)
    {
        double result = request.Num1 + request.Num2;
        return Task.FromResult(new AddReply { Result = result });
    }
}
namespace WarrantyCare.Application.Products;

public sealed record ProcedureResult<T>(int StatusCode, string Message, T? Data)
{
    public bool IsSuccess => StatusCode is >= 200 and < 300;
}

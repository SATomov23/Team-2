using SchoolLibrary.Data.Repositories;

namespace SchoolLibrary.Services;

public sealed class OperationResult
{
    public bool Success { get; }
    public string Message { get; }
    public int? Id { get; }
    public DateTime? DueDate { get; }

    private OperationResult(bool success, string message, int? id = null, DateTime? dueDate = null)
    {
        Success = success;
        Message = message;
        Id = id;
        DueDate = dueDate;
    }

    public static OperationResult Ok(string message = "", int? id = null, DateTime? dueDate = null) =>
        new(true, message, id, dueDate);

    public static OperationResult Fail(string message) => new(false, message);
}

internal static class RepositoryOperations
{
    // Validate before mutating tracked entities. The database assigns IDs during SaveChanges.
    public static OperationResult WriteResult(this ILibraryRepository repository,
        Func<OperationResult> operation, Func<int?>? savedId = null)
    {
        OperationResult? result = null;
        repository.Write(() => result = operation());
        if (result == null)
            return OperationResult.Fail("Операцията не беше изпълнена.");

        return result.Success && savedId != null
            ? OperationResult.Ok(result.Message, savedId(), result.DueDate)
            : result;
    }
}

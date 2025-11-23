namespace MinimalCQRS.Commands;

// Command with no return (fire-and-forget)
public interface ICommand
{
}

// Command that returns a result (e.g., new ID)
public interface ICommand<TResult>
{
}
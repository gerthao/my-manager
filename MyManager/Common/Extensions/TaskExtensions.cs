namespace MyManager.Common.Extensions;

public static class TaskExtensions
{
    extension<T, TA>(Task<T> task) where T : TA where TA : class
    {
        public async Task<TA> As() => await task;
    }

    extension<T>(T value)
    {
        public Task<T> ToTask() => Task.FromResult(value);
    }

    extension(Task task)
    {
        public async Task<Unit> ToUnitTask()
        {
            await task;

            return Unit.Default;
        }
    }

    extension<TResult>(Action<TResult> action)
    {
        public Func<TResult, Unit> ToUnitFunc() =>
            result =>
            {
                action(result);
                return Unit.Default;
            };
    }

    extension(Action action)
    {
        public Func<Unit, Unit> ToUnitFunc() =>
            _ =>
            {
                action();
                return Unit.Default;
            };
    }
}

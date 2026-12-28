namespace Sandbox.Infrastructure.ConsoleInfrastructure
{
    public class WorkerInfo
    {
        public WorkerGroup Group { get; }
        public string Name { get; }
        public string Description { get; }

        public WorkerInfo(WorkerGroup group, string name, string description)
        {
            if (!Enum.IsDefined(group))
                throw new ArgumentOutOfRangeException(nameof(group));

            Group = group;
            Name = name;
            Description = description;
        }
    }

    public interface IMenuWorker : IWorker
    {
        static abstract WorkerInfo Info { get; }
    }
}

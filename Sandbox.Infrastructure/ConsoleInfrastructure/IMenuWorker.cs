namespace Sandbox.Infrastructure.ConsoleInfrastructure
{
    public class WorkerInfo
    {
        public string Group { get; }
        public string Name { get; }
        public string Description { get; }

        public WorkerInfo(string group, string name, string description)
        {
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

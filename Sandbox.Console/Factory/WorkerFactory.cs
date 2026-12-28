using Sandbox.Application.Services;
using Sandbox.Application.SmallTools;
using Sandbox.Infrastructure.ConsoleInfrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace Sandbox.Console.Factory
{
    public class WorkerRegistration : WorkerInfo
    {
        public Func<IWorker> CreateWorker { get; }

        public WorkerRegistration(string group, string name, string description, Func<IWorker> createWorker)
            : base(group, name, description)
        {
            CreateWorker = createWorker;
        }
    }

    public class WorkerFactory
    {
        private readonly Dictionary<WorkType, WorkerRegistration> _workers = new Dictionary<WorkType, WorkerRegistration>();
        private readonly IServiceProvider _services;

        public IReadOnlyDictionary<WorkType, WorkerRegistration> Workers => _workers;

        public WorkerFactory(IServiceProvider services)
        {
            _services = services;
            RegisterSmallTools<Lean.LeanSimulationWorker>(WorkType.LeanSimulation);
            RegisterSmallTools<DefaultMonteCarloSimulation>(WorkType.DefaultMonteCarloSimulation);
            RegisterSmallTools<MonteCarloSimulation>(WorkType.MonteCarloSimulation);
            RegisterSmallTools<RetracementCalculator>(WorkType.RetracementCalculator);
            RegisterSmallTools<CircuitFormulas>(WorkType.CircuitFormulas);
            RegisterSmallTools<StockImportService>(WorkType.StockImport);
            RegisterSmallTools<StockUpdateService>(WorkType.StockUpdate);
        }

        public void RegisterSmallTools<TWorker>(WorkType workType)
            where TWorker : class, IMenuWorker
        {
            var info = TWorker.Info;
            AddWorker(workType, info.Group, info.Name, info.Description, () => _services.GetRequiredService<TWorker>());
        }

        public void AddWorker(WorkType key, string group, string name, string description, Func<IWorker> value)
        {
            ArgumentNullException.ThrowIfNull(value);
            ArgumentException.ThrowIfNullOrWhiteSpace(group);
            ArgumentException.ThrowIfNullOrWhiteSpace(name);
            ArgumentException.ThrowIfNullOrWhiteSpace(description);
            _workers[key] = new WorkerRegistration(group, name, description, value);
        }
    }
}

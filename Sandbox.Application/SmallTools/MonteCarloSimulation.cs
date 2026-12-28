using Sandbox.Domain.Calculations;
using Sandbox.Infrastructure.ConsoleInfrastructure;
using Sandbox.Infrastructure.Persistence;

namespace Sandbox.Application.SmallTools
{
    /// <summary>逐项输入自定义模拟参数。</summary>
    public class MonteCarloSimulation : MonteCarloSimulationBase, IMenuWorker
    {
        public static WorkerInfo Info { get; } = new WorkerInfo(
            WorkerGroup.SmallTools, "蒙特卡罗模拟", "通过大量随机采样重复模拟可能结果，用于估计概率分布、风险和不确定性。");

        public MonteCarloSimulation(QuantResearchDbContext db, StockMonteCarloSimulator simulator)
            : base(db, simulator)
        {
        }

        protected override bool UsePreset => false;
    }
}

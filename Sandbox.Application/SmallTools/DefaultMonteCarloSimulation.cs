using Sandbox.Domain.Calculations;
using Sandbox.Infrastructure.ConsoleInfrastructure;
using Sandbox.Infrastructure.Persistence;

namespace Sandbox.Application.SmallTools
{
    /// <summary>使用固定交易参数，询问股票、持仓成本价和模拟起始股价。</summary>
    public class DefaultMonteCarloSimulation : MonteCarloSimulationBase, IMenuWorker
    {
        public static WorkerInfo Info { get; } = new WorkerInfo(
            WorkerGroup.SmallTools, "蒙特卡罗模拟（默认参数）", "选择股票、输入持仓成本价与模拟起始股价，使用预设的 30 天止损补仓策略。");

        public DefaultMonteCarloSimulation(QuantResearchDbContext db, StockMonteCarloSimulator simulator)
            : base(db, simulator)
        {
        }

        protected override bool UsePreset => true;
    }
}

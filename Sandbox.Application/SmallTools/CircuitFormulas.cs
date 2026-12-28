using Sandbox.Infrastructure.ConsoleInfrastructure;

namespace Sandbox.Application.SmallTools
{
    public class CircuitFormulas : IMenuWorker
    {
        public static WorkerInfo Info { get; } = new WorkerInfo(
            WorkerGroup.SmallTools, "电路公式", "计算电路中的电压、电流和功率等参数。");

        public void Run()
        {
        }

        public Task RunAsync()
        {
            Run();
            return Task.CompletedTask;
        }

        // 欧姆定律：电压
        public double Voltage(double current, double resistance)
            => current * resistance;

        // 欧姆定律：电流
        public double Current(double voltage, double resistance)
            => voltage / resistance;

        // 欧姆定律：电阻
        public double Resistance(double voltage, double current)
            => voltage / current;

        // 电功率
        public double Power(double voltage, double current)
            => voltage * current;

        // 分压定律
        public double VoltageDivider(double voltage, double r1, double r2)
            => voltage * r2 / (r1 + r2);
    }
}

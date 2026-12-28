using Sandbox.Infrastructure.ConsoleInfrastructure;

namespace Sandbox.Console.Factory
{
    public static class WorkerMenu
    {
        public static WorkType? Select(WorkerFactory factory)
        {
            System.Console.WriteLine("HelperConsole 辅助工具");
            System.Console.WriteLine("选择一个任务执行，完成后返回菜单。需要的名称或路径会在选择后提示输入。");
            System.Console.WriteLine("参数后面的 [内容] 是默认值，直接回车即可使用。输入 0 或 q 退出。");

            var menuTypes = factory.Workers.Keys.OrderBy(type => (int)type)
                .GroupBy(type => factory.Workers[type].Group)
                .SelectMany(group => group).ToArray();
            WorkerGroup? currentGroup = null;
            for (int index = 0; index < menuTypes.Length; index++)
            {
                var type = menuTypes[index];
                var item = factory.Workers[type];
                if (currentGroup != item.Group)
                {
                    currentGroup = item.Group;
                    System.Console.WriteLine($"\n【{GetGroupName(item.Group)}】");
                }
                System.Console.WriteLine($"  {index + 1,2}. {item.Name} — {item.Description}");
            }

            while (true)
            {
                System.Console.Write("\n请输入任务编号（0 退出）: ");
                var input = System.Console.ReadLine()?.Trim();
                if (input == null || input == "0" || string.Equals(input, "q", StringComparison.OrdinalIgnoreCase))
                    return null;
                if (int.TryParse(input, out var number) && number >= 1 && number <= menuTypes.Length)
                    return menuTypes[number - 1];
                System.Console.WriteLine("编号无效，请输入菜单中的任务编号。");
            }
        }

        private static string GetGroupName(WorkerGroup group)
        {
            return group switch
            {
                WorkerGroup.SmallTools => "小工具",
                WorkerGroup.Data => "数据",
                WorkerGroup.Lean => "Lean",
                _ => group.ToString()
            };
        }
    }
}

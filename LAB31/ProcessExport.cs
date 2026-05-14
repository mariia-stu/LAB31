using System.Collections.Generic;
using System.IO;
using System.Text;

namespace LAB31
{
    public static class ProcessExport
    {
        public static void SaveToFile(string fileName, List<ProcessInfo> processes, ProcessService service)
        {
            StringBuilder text = new StringBuilder();

            text.AppendLine("СПИСОК ЗАПУЩЕНИХ ПРОЦЕСІВ");
            text.AppendLine();

            text.AppendLine("Id\tНазва\tПам'ять\tВіртуальна пам'ять\tПотоки\tЧас запуску");

            foreach (ProcessInfo process in processes)
            {
                text.Append(process.Id);
                text.Append("\t");
                text.Append(process.Name);
                text.Append("\t");
                text.Append(service.FormatSize(process.Memory));
                text.Append("\t");
                text.Append(service.FormatSize(process.VirtualMemory));
                text.Append("\t");
                text.Append(process.ThreadCount);
                text.Append("\t");
                text.AppendLine(process.StartTime);
            }

            File.WriteAllText(fileName, text.ToString(), Encoding.UTF8);
        }
    }
}
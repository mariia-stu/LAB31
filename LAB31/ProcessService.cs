using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace LAB31
{
    public class ProcessInfo
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string MachineName { get; set; }
        public long Memory { get; set; }
        public long VirtualMemory { get; set; }
        public int ThreadCount { get; set; }
        public string StartTime { get; set; }
    }

    public class ProcessService
    {
        public List<ProcessInfo> GetProcesses()
        {
            List<ProcessInfo> result = new List<ProcessInfo>();

            Process[] processes = Process.GetProcesses();

            foreach (Process process in processes)
            {
                ProcessInfo info = new ProcessInfo();

                info.Id = process.Id;
                info.Name = process.ProcessName;
                info.MachineName = process.MachineName;
                info.Memory = SafeMemory(process);
                info.VirtualMemory = SafeVirtualMemory(process);
                info.ThreadCount = SafeThreadCount(process);
                info.StartTime = SafeStartTime(process);

                result.Add(info);
            }

            result.Sort((a, b) => string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase));

            return result;
        }

        public string GetMainInfo(int processId)
        {
            Process process = Process.GetProcessById(processId);
            StringBuilder text = new StringBuilder();

            text.AppendLine("ОСНОВНА ІНФОРМАЦІЯ ПРО ПРОЦЕС");
            text.AppendLine();
            text.AppendLine("Id: " + process.Id);
            text.AppendLine("Назва процесу: " + process.ProcessName);
            text.AppendLine("Ім'я комп'ютера: " + process.MachineName);
            text.AppendLine("Дескриптор: " + SafeValue(() => process.Handle.ToString(), "немає доступу"));
            text.AppendLine("Час запуску: " + SafeValue(() => process.StartTime.ToString(), "немає доступу"));
            text.AppendLine("Кількість потоків: " + SafeValue(() => process.Threads.Count.ToString(), "немає доступу"));
            text.AppendLine("Виділена пам'ять: " + FormatSize(SafeMemory(process)));
            text.AppendLine("Віртуальна пам'ять: " + FormatSize(SafeVirtualMemory(process)));
            text.AppendLine("Основний модуль: " + SafeValue(() => process.MainModule.FileName, "немає доступу"));

            return text.ToString();
        }

        public string GetThreadsInfo(int processId)
        {
            Process process = Process.GetProcessById(processId);
            StringBuilder text = new StringBuilder();

            text.AppendLine("ПОТОКИ ПРОЦЕСУ");
            text.AppendLine();

            try
            {
                foreach (ProcessThread thread in process.Threads)
                {
                    text.AppendLine("Thread Id: " + thread.Id);
                    text.AppendLine("Поточний пріоритет: " + SafeValue(() => thread.CurrentPriority.ToString(), "немає доступу"));
                    text.AppendLine("Рівень пріоритету: " + SafeValue(() => thread.PriorityLevel.ToString(), "немає доступу"));
                    text.AppendLine("Стан: " + SafeValue(() => thread.ThreadState.ToString(), "немає доступу"));
                    text.AppendLine("Час запуску: " + SafeValue(() => thread.StartTime.ToString(), "немає доступу"));
                    text.AppendLine();
                }
            }
            catch (Exception ex)
            {
                text.AppendLine("Не вдалося отримати інформацію про потоки.");
                text.AppendLine("Причина: " + ex.Message);
            }

            return text.ToString();
        }

        public string GetModulesInfo(int processId)
        {
            Process process = Process.GetProcessById(processId);
            StringBuilder text = new StringBuilder();

            text.AppendLine("МОДУЛІ ПРОЦЕСУ");
            text.AppendLine();

            try
            {
                foreach (ProcessModule module in process.Modules)
                {
                    text.AppendLine("Назва модуля: " + module.ModuleName);
                    text.AppendLine("Файл: " + module.FileName);
                    text.AppendLine("BaseAddress: " + module.BaseAddress);
                    text.AppendLine("EntryPointAddress: " + module.EntryPointAddress);
                    text.AppendLine("Розмір у пам'яті: " + FormatSize(module.ModuleMemorySize));
                    text.AppendLine();
                }
            }
            catch (Exception ex)
            {
                text.AppendLine("Не вдалося отримати інформацію про модулі.");
                text.AppendLine("Причина: " + ex.Message);
                text.AppendLine();
                text.AppendLine("Для деяких системних процесів Windows може забороняти перегляд модулів.");
            }

            return text.ToString();
        }

        public void KillProcess(int processId)
        {
            Process process = Process.GetProcessById(processId);

            if (process.Id == Process.GetCurrentProcess().Id)
                throw new Exception("Не можна завершити поточний процес програми.");

            process.Kill();
        }

        public void CloseMainWindow(int processId)
        {
            Process process = Process.GetProcessById(processId);

            if (process.Id == Process.GetCurrentProcess().Id)
                throw new Exception("Не можна закрити поточний процес програми.");

            if (!process.CloseMainWindow())
                throw new Exception("У процесу немає головного вікна або його не вдалося закрити.");
        }

        private long SafeMemory(Process process)
        {
            try
            {
                return process.WorkingSet64;
            }
            catch
            {
                return 0;
            }
        }

        private long SafeVirtualMemory(Process process)
        {
            try
            {
                return process.VirtualMemorySize64;
            }
            catch
            {
                return 0;
            }
        }

        private int SafeThreadCount(Process process)
        {
            try
            {
                return process.Threads.Count;
            }
            catch
            {
                return 0;
            }
        }

        private string SafeStartTime(Process process)
        {
            try
            {
                return process.StartTime.ToString();
            }
            catch
            {
                return "немає доступу";
            }
        }

        private string SafeValue(Func<string> action, string errorText)
        {
            try
            {
                return action();
            }
            catch
            {
                return errorText;
            }
        }

        public string FormatSize(long bytes)
        {
            double size = bytes;
            string[] units = { "Б", "КБ", "МБ", "ГБ" };
            int index = 0;

            while (size >= 1024 && index < units.Length - 1)
            {
                size /= 1024;
                index++;
            }

            return size.ToString("0.##") + " " + units[index];
        }
    }
}
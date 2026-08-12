using System;
using System.Reflection;

namespace NetInfoApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("==================================================");
            Console.WriteLine("   THÔNG TIN MÔI TRƯỜNG THỰC THI (NETINFOAPP)");
            Console.WriteLine("==================================================");

            // 1. Dùng System.Environment & System.Reflection lấy thông tin Runtime & Project
            Assembly assembly = Assembly.GetExecutingAssembly(); // System.Reflection
            Console.WriteLine($"1. Tên Project: {assembly.GetName().Name}");
            Console.WriteLine($"   Phiên bản CLR/Runtime    : {Environment.Version}");

            // 2. Tên máy tính và tên người dùng đăng nhập hệ thống (System.Environment)
            Console.WriteLine($"2. Tên máy tính             : {Environment.MachineName}");
            Console.WriteLine($"   Tên người dùng           : {Environment.UserName}");

            // 3. Hệ điều hành và kiến trúc CPU 64-bit / 32-bit (System.Environment)
            Console.WriteLine($"3. Hệ điều hành             : {Environment.OSVersion}");
            Console.WriteLine($"   Kiến trúc CPU OS         : {(Environment.Is64BitOperatingSystem ? "64-bit" : "32-bit")}");

            // 4. Dung lượng bộ nhớ RAM đang được Garbage Collector quản lý (System.GC)
            long ramMemoryBytes = GC.GetTotalMemory(forceFullCollection: false);
            double ramMemoryMB = ramMemoryBytes / (1024.0 * 1024.0);
            Console.WriteLine($"4. Dung lượng bộ nhớ GC     : {ramMemoryBytes:N0} bytes (~{ramMemoryMB:F2} MB)");

            Console.WriteLine("==================================================");
            Console.WriteLine("Nhấn phím bất kỳ để thoát...");
            Console.ReadKey();
        }
    }
}
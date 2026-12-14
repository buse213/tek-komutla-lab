using System.Diagnostics;

namespace Lab.Cli;

// docker komutlarını çalıştırıp sonucunu döndüren yardımcı sınıf
public static class DockerCli
{
    public static (int ExitCode, string Output, string Error) Run(params string[] args)
    {
        var psi = new ProcessStartInfo("docker")
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        foreach (var arg in args)
            psi.ArgumentList.Add(arg);

        using var process = Process.Start(psi)
            ?? throw new InvalidOperationException("docker başlatılamadı.");

        // stderr'i ayrı okuyoruz ki büyük çıktılarda program kilitlenmesin
        var hataGorevi = process.StandardError.ReadToEndAsync();
        string cikti = process.StandardOutput.ReadToEnd();
        string hata = hataGorevi.Result;
        process.WaitForExit();

        return (process.ExitCode, cikti.Trim(), hata.Trim());
    }

    // Docker Desktop açık ve çalışıyor mu?
    public static bool IsRunning()
    {
        try
        {
            return Run("info").ExitCode == 0;
        }
        catch
        {
            return false; // docker hiç kurulu değilse buraya düşer
        }
    }
}
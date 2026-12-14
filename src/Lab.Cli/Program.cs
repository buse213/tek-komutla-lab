// Tek Komutla Laboratuvar - komut satırı giriş noktası
using Lab.Cli;
using Lab.Cli.Models;

if (args.Length == 0)
{
    YardimGoster();
    return 1;
}

string komut = args[0].ToLower();

try
{
    switch (komut)
    {
        case "up":
            {
                var lab = TarifYukle(args);
                if (lab == null || !DockerHazirMi()) return 1;
                LabRunner.Up(lab);
                break;
            }

        case "down":
            {
                var lab = TarifYukle(args);
                if (lab == null || !DockerHazirMi()) return 1;
                LabRunner.Down(lab);
                break;
            }

        case "reset":
            {
                var lab = TarifYukle(args);
                if (lab == null || !DockerHazirMi()) return 1;
                LabRunner.Reset(lab);
                break;
            }

        case "status":
            {
                var lab = TarifYukle(args);
                if (lab == null || !DockerHazirMi()) return 1;
                LabRunner.Status(lab);
                break;
            }

        case "validate":
            {
                var lab = TarifYukle(args);
                if (lab == null) return 1;

                Console.WriteLine($"Lab: {lab.Name}");
                Console.WriteLine($"Ağlar: {string.Join(", ", lab.Networks.Select(n => n.Name))}");
                Console.WriteLine("Makineler:");
                foreach (var m in lab.Machines)
                    Console.WriteLine($"  - {m.Name} ({m.Image}) ağlar: [{string.Join(", ", m.Networks)}] portlar: [{string.Join(", ", m.Ports)}]");
                Console.WriteLine("Tarif geçerli.");
                break;
            }

        case "help":
            YardimGoster();
            break;

        default:
            Console.WriteLine($"Bilinmeyen komut: {komut}");
            YardimGoster();
            return 1;
    }
}
catch (Exception ex)
{
    Console.WriteLine($"Hata: {ex.Message}");
    return 1;
}

return 0;

// YAML dosyasını okur ve doğrular; sorun varsa ekrana yazıp null döner
static LabDefinition? TarifYukle(string[] args)
{
    if (args.Length < 2)
    {
        Console.WriteLine($"Kullanım: lab {args[0]} <dosya.yaml>");
        return null;
    }

    var lab = LabLoader.Load(args[1]);
    var hatalar = LabLoader.Validate(lab);

    if (hatalar.Count > 0)
    {
        Console.WriteLine("Lab tarifinde hatalar var:");
        foreach (var hata in hatalar)
            Console.WriteLine($"  - {hata}");
        return null;
    }

    return lab;
}

static bool DockerHazirMi()
{
    if (DockerCli.IsRunning())
        return true;

    Console.WriteLine("Docker çalışmıyor. Docker Desktop'ı açıp 'Engine running' yazısını bekle.");
    return false;
}

static void YardimGoster()
{
    Console.WriteLine("Kullanım: lab <komut> <dosya.yaml>");
    Console.WriteLine();
    Console.WriteLine("Komutlar:");
    Console.WriteLine("  up        Lab'ı kurar");
    Console.WriteLine("  down      Lab'ı tamamen kaldırır");
    Console.WriteLine("  reset     Lab'ı temiz hâline döndürür");
    Console.WriteLine("  status    Makinelerin durumunu gösterir");
    Console.WriteLine("  validate  Lab tarifini (YAML) kontrol eder");
    Console.WriteLine("  help      Bu yardımı gösterir");
}
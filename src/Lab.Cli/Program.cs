// Tek Komutla Laboratuvar - komut satırı giriş noktası
using Lab.Cli;

if (args.Length == 0)
{
    YardimGoster();
    return 1;
}

string komut = args[0].ToLower();

switch (komut)
{
    case "up":
        Console.WriteLine("Lab kuruluyor... (henüz hazır değil)");
        break;

    case "down":
        Console.WriteLine("Lab kaldırılıyor... (henüz hazır değil)");
        break;

    case "reset":
        Console.WriteLine("Lab temiz hâline döndürülüyor... (henüz hazır değil)");
        break;

    case "status":
        Console.WriteLine("Lab durumu gösteriliyor... (henüz hazır değil)");
        break;

    case "validate":
        if (args.Length < 2)
        {
            Console.WriteLine("Kullanım: lab validate <dosya.yaml>");
            return 1;
        }

        try
        {
            var lab = LabLoader.Load(args[1]);
            var hatalar = LabLoader.Validate(lab);

            if (hatalar.Count > 0)
            {
                Console.WriteLine("Lab tarifinde hatalar var:");
                foreach (var hata in hatalar)
                    Console.WriteLine($"  - {hata}");
                return 1;
            }

            Console.WriteLine($"Lab: {lab.Name}");
            Console.WriteLine($"Ağlar: {string.Join(", ", lab.Networks.Select(n => n.Name))}");
            Console.WriteLine("Makineler:");
            foreach (var m in lab.Machines)
                Console.WriteLine($"  - {m.Name} ({m.Image}) ağlar: [{string.Join(", ", m.Networks)}] portlar: [{string.Join(", ", m.Ports)}]");

            Console.WriteLine("Tarif geçerli.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Hata: {ex.Message}");
            return 1;
        }
        break;

    case "help":
        YardimGoster();
        break;

    default:
        Console.WriteLine($"Bilinmeyen komut: {komut}");
        YardimGoster();
        return 1;
}

return 0;

static void YardimGoster()
{
    Console.WriteLine("Kullanım: lab <komut> [dosya.yaml]");
    Console.WriteLine();
    Console.WriteLine("Komutlar:");
    Console.WriteLine("  up        Lab'ı kurar");
    Console.WriteLine("  down      Lab'ı tamamen kaldırır");
    Console.WriteLine("  reset     Lab'ı temiz hâline döndürür");
    Console.WriteLine("  status    Makinelerin durumunu gösterir");
    Console.WriteLine("  validate  Lab tarifini (YAML) kontrol eder");
    Console.WriteLine("  help      Bu yardımı gösterir");
}
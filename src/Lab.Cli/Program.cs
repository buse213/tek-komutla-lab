// Tek Komutla Laboratuvar - komut satırı giriş noktası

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
    Console.WriteLine("Kullanım: lab <komut>");
    Console.WriteLine();
    Console.WriteLine("Komutlar:");
    Console.WriteLine("  up      Lab'ı kurar");
    Console.WriteLine("  down    Lab'ı tamamen kaldırır");
    Console.WriteLine("  reset   Lab'ı temiz hâline döndürür");
    Console.WriteLine("  status  Makinelerin durumunu gösterir");
    Console.WriteLine("  help    Bu yardımı gösterir");
}
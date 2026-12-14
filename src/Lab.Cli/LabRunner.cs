using Lab.Cli.Models;

namespace Lab.Cli;

// Lab'ı Docker üzerinde kuran ve kaldıran sınıf
public static class LabRunner
{
    // Docker'daki isimler: <lab>-<ağ> ve <lab>-<makine>
    static string AgAdi(LabDefinition lab, string ag) => $"{lab.Name}-{ag}";
    static string MakineAdi(LabDefinition lab, MachineDefinition m) => $"{lab.Name}-{m.Name}";

    // Her şeye bu etiketi koyuyoruz, silerken sadece kendi oluşturduklarımızı buluyoruz
    static string Etiket(LabDefinition lab) => $"lab={lab.Name}";

    public static void Up(LabDefinition lab)
    {
        Console.WriteLine($"'{lab.Name}' kuruluyor...");

        // 1) Ağlar
        foreach (var ag in lab.Networks)
        {
            string ad = AgAdi(lab, ag.Name);

            if (DockerCli.Run("network", "inspect", ad).ExitCode == 0)
            {
                Console.WriteLine($"  [ağ] {ad} zaten var");
                continue;
            }

            Calistir("network", "create", "--label", Etiket(lab), ad);
            Console.WriteLine($"  [ağ] {ad} oluşturuldu");
        }

        // 2) Makineler
        foreach (var m in lab.Machines)
        {
            string ad = MakineAdi(lab, m);

            if (DockerCli.Run("container", "inspect", ad).ExitCode == 0)
            {
                Console.WriteLine($"  [makine] {ad} zaten var");
                continue;
            }

            if (DockerCli.Run("image", "inspect", m.Image).ExitCode != 0)
            {
                Console.WriteLine($"  [imaj] {m.Image} indiriliyor (biraz sürebilir)...");
                Calistir("pull", m.Image);
            }

            // -d: arka planda, -i -t: kabuk imajları (kali gibi) hemen kapanmasın
            var komut = new List<string>
            {
                "run", "-d", "-i", "-t",
                "--name", ad,
                "--hostname", m.Name,
                "--label", Etiket(lab)
            };

            foreach (var port in m.Ports)
            {
                komut.Add("-p");
                komut.Add(port);
            }

            // İlk ağa run sırasında bağlan; diğer makineler bu makineye kısa adıyla ulaşsın
            if (m.Networks.Count > 0)
            {
                komut.Add("--network");
                komut.Add(AgAdi(lab, m.Networks[0]));
                komut.Add("--network-alias");
                komut.Add(m.Name);
            }

            komut.Add(m.Image);
            Calistir(komut.ToArray());

            // Birden fazla ağ varsa diğerlerine sonradan bağla
            foreach (var ag in m.Networks.Skip(1))
                Calistir("network", "connect", "--alias", m.Name, AgAdi(lab, ag), ad);

            Console.WriteLine($"  [makine] {ad} çalışıyor");
        }

        Console.WriteLine("Lab hazır.");
    }

    public static void Down(LabDefinition lab)
    {
        Console.WriteLine($"'{lab.Name}' kaldırılıyor...");

        // Önce makineler (ağ, üzerinde makine varken silinemez)
        var makineler = Satirlar(Calistir("ps", "-aq", "--filter", $"label={Etiket(lab)}"));
        foreach (var id in makineler)
            Calistir("rm", "-f", id);
        Console.WriteLine($"  {makineler.Count} makine silindi");

        var aglar = Satirlar(Calistir("network", "ls", "-q", "--filter", $"label={Etiket(lab)}"));
        foreach (var id in aglar)
            Calistir("network", "rm", id);
        Console.WriteLine($"  {aglar.Count} ağ silindi");

        Console.WriteLine("Lab kaldırıldı.");
    }

    // Komutu çalıştırır, başarısız olursa hata fırlatır
    static string Calistir(params string[] args)
    {
        var (kod, cikti, hata) = DockerCli.Run(args);
        if (kod != 0)
            throw new Exception($"docker {string.Join(' ', args)} başarısız: {hata}");
        return cikti;
    }

    static List<string> Satirlar(string metin) =>
        metin.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
}
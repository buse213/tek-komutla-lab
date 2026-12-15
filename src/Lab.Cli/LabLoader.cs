using System.Text.RegularExpressions;
using Lab.Cli.Models;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace Lab.Cli;

public static class LabLoader
{
    // Docker isimleri için güvenli karakterler: harf, rakam, - _ .
    // İlk karakter harf ya da rakam olmalı
    static readonly Regex GecerliAd = new("^[a-zA-Z0-9][a-zA-Z0-9_.-]*$");

    // YAML dosyasını okuyup LabDefinition nesnesine çevirir
    public static LabDefinition Load(string path)
    {
        if (!File.Exists(path))
            throw new FileNotFoundException($"Dosya bulunamadı: {path}");

        string yaml = File.ReadAllText(path);

        var deserializer = new DeserializerBuilder()
            .WithNamingConvention(CamelCaseNamingConvention.Instance)
            .Build();

        var lab = deserializer.Deserialize<LabDefinition>(yaml) ?? new LabDefinition();

        // YAML'da liste boş bırakılırsa null gelebilir, boş listeye çevir
        lab.Networks ??= new();
        lab.Machines ??= new();
        foreach (var m in lab.Machines)
        {
            m.Networks ??= new();
            m.Ports ??= new();
        }

        return lab;
    }

    // Tarifteki mantık hatalarını bulur, hata yoksa boş liste döner
    public static List<string> Validate(LabDefinition lab)
    {
        var hatalar = new List<string>();

        if (string.IsNullOrWhiteSpace(lab.Name))
            hatalar.Add("Lab'ın bir adı (name) olmalı.");
        else
            AdKontrol(lab.Name, "Lab", hatalar);

        if (lab.Machines.Count == 0)
            hatalar.Add("En az bir makine (machines) tanımlanmalı.");

        foreach (var ag in lab.Networks)
        {
            if (string.IsNullOrWhiteSpace(ag.Name))
                hatalar.Add("Adı (name) olmayan bir ağ var.");
            else
                AdKontrol(ag.Name, "Ağ", hatalar);
        }

        var agAdlari = lab.Networks.Select(n => n.Name).ToHashSet();
        var makineAdlari = new HashSet<string>();

        foreach (var m in lab.Machines)
        {
            if (string.IsNullOrWhiteSpace(m.Name))
            {
                hatalar.Add("Adı (name) olmayan bir makine var.");
                continue;
            }

            AdKontrol(m.Name, "Makine", hatalar);

            if (!makineAdlari.Add(m.Name))
                hatalar.Add($"'{m.Name}' adı birden fazla makinede kullanılmış.");

            if (string.IsNullOrWhiteSpace(m.Image))
                hatalar.Add($"'{m.Name}' makinesinin imajı (image) yok.");

            foreach (var ag in m.Networks)
            {
                if (!agAdlari.Contains(ag))
                    hatalar.Add($"'{m.Name}' makinesi tanımsız '{ag}' ağına bağlanmak istiyor.");
            }

            foreach (var port in m.Ports)
            {
                var parca = port.Split(':');
                if (parca.Length != 2 || !int.TryParse(parca[0], out _) || !int.TryParse(parca[1], out _))
                    hatalar.Add($"'{m.Name}' makinesinde geçersiz port: '{port}' (örnek: \"8080:80\")");
            }
        }

        return hatalar;
    }

    // Adda Docker'ın kabul etmeyeceği karakter (boşluk, Türkçe harf vb.) var mı?
    static void AdKontrol(string ad, string tur, List<string> hatalar)
    {
        if (!GecerliAd.IsMatch(ad))
            hatalar.Add($"{tur} adı '{ad}' geçersiz: sadece İngilizce harf, rakam, '-', '_' ve '.' kullanılabilir.");
    }
}
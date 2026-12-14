using Lab.Cli.Models;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace Lab.Cli;

public static class LabLoader
{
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

        if (lab.Machines.Count == 0)
            hatalar.Add("En az bir makine (machines) tanımlanmalı.");

        var agAdlari = lab.Networks.Select(n => n.Name).ToHashSet();
        var makineAdlari = new HashSet<string>();

        foreach (var m in lab.Machines)
        {
            if (string.IsNullOrWhiteSpace(m.Name))
            {
                hatalar.Add("Adı (name) olmayan bir makine var.");
                continue;
            }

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
}
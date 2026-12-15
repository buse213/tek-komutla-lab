using Lab.Cli;
using Lab.Cli.Models;
using Xunit;

namespace Lab.Tests;

public class LabLoaderTests
{
    // Testler için geçerli, küçük bir lab tarifi
    static LabDefinition OrnekLab() => new()
    {
        Name = "test-lab",
        Networks = { new NetworkDefinition { Name = "dmz" } },
        Machines =
        {
            new MachineDefinition { Name = "a", Image = "nginx:alpine", Networks = { "dmz" }, Ports = { "8080:80" } },
            new MachineDefinition { Name = "b", Image = "redis:alpine", Networks = { "dmz" } }
        }
    };

    [Fact]
    public void Load_GecerliYaml_DogruOkunur()
    {
        string yol = Path.GetTempFileName();
        try
        {
            File.WriteAllText(yol, """
                name: deneme
                networks:
                  - name: dmz
                machines:
                  - name: web
                    image: nginx:alpine
                    networks: [dmz]
                    ports: ["8080:80"]
                """);

            var lab = LabLoader.Load(yol);

            Assert.Equal("deneme", lab.Name);
            Assert.Single(lab.Networks);
            Assert.Single(lab.Machines);
            Assert.Equal("nginx:alpine", lab.Machines[0].Image);
            Assert.Equal("8080:80", lab.Machines[0].Ports[0]);
        }
        finally
        {
            File.Delete(yol); // geçici dosyayı temizle
        }
    }

    [Fact]
    public void Load_DosyaYoksa_HataFirlatir()
    {
        Assert.Throws<FileNotFoundException>(() => LabLoader.Load("olmayan-dosya.yaml"));
    }

    [Fact]
    public void Validate_GecerliTarif_HataYok()
    {
        Assert.Empty(LabLoader.Validate(OrnekLab()));
    }

    [Fact]
    public void Validate_TanimsizAg_HataVerir()
    {
        var lab = OrnekLab();
        lab.Machines[0].Networks = new() { "xyz" };

        var hatalar = LabLoader.Validate(lab);

        Assert.Contains(hatalar, h => h.Contains("xyz"));
    }

    [Fact]
    public void Validate_AyniMakineAdi_HataVerir()
    {
        var lab = OrnekLab();
        lab.Machines[1].Name = "a";

        var hatalar = LabLoader.Validate(lab);

        Assert.Contains(hatalar, h => h.Contains("birden fazla"));
    }

    [Fact]
    public void Validate_GecersizPort_HataVerir()
    {
        var lab = OrnekLab();
        lab.Machines[0].Ports = new() { "abc" };

        var hatalar = LabLoader.Validate(lab);

        Assert.Contains(hatalar, h => h.Contains("geçersiz port"));
    }

    [Fact]
    public void Validate_MakineYoksa_HataVerir()
    {
        var lab = OrnekLab();
        lab.Machines.Clear();

        var hatalar = LabLoader.Validate(lab);

        Assert.Contains(hatalar, h => h.Contains("En az bir makine"));
    }

    // Docker'ın kabul etmeyeceği adlar yakalanmalı
    [Theory]
    [InlineData("web lab")]     // boşluk
    [InlineData("saldırgan")]   // Türkçe karakter
    [InlineData("-abc")]        // tire ile başlıyor
    public void Validate_GecersizMakineAdi_HataVerir(string ad)
    {
        var lab = OrnekLab();
        lab.Machines[0].Name = ad;

        var hatalar = LabLoader.Validate(lab);

        Assert.Contains(hatalar, h => h.Contains("geçersiz") && h.Contains(ad));
    }

    // Repodaki hazır lab'ların hepsi geçerli olmalı
    [Theory]
    [InlineData("web-lab.yaml")]
    [InlineData("network-lab.yaml")]
    public void HazirLablar_Gecerli(string dosya)
    {
        var lab = LabLoader.Load(Path.Combine(LabsKlasoru(), dosya));
        Assert.Empty(LabLoader.Validate(lab));
    }

    // Test nereden çalışırsa çalışsın, yukarı çıkarak repo kökündeki labs klasörünü bulur
    static string LabsKlasoru()
    {
        var klasor = new DirectoryInfo(AppContext.BaseDirectory);
        while (klasor != null && !Directory.Exists(Path.Combine(klasor.FullName, "labs")))
            klasor = klasor.Parent;

        if (klasor == null)
            throw new DirectoryNotFoundException("labs klasörü bulunamadı");

        return Path.Combine(klasor.FullName, "labs");
    }
}
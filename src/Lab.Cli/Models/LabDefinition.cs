namespace Lab.Cli.Models;

// Lab tarifinin tamamı (YAML dosyasının karşılığı)
public class LabDefinition
{
    public string Name { get; set; } = "";
    public List<NetworkDefinition> Networks { get; set; } = new();
    public List<MachineDefinition> Machines { get; set; } = new();
}

// Lab içindeki bir ağ
public class NetworkDefinition
{
    public string Name { get; set; } = "";
}

// Lab içindeki bir makine (container)
public class MachineDefinition
{
    public string Name { get; set; } = "";
    public string Image { get; set; } = "";
    public List<string> Networks { get; set; } = new();
    public List<string> Ports { get; set; } = new();
}
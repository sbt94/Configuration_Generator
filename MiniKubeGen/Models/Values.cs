namespace MiniKubeGen.Models;

public class AppConfig
{
    public string AppName { get; set; }
    public EnvironmentConfig Config { get; set; }
}

public class EnvironmentConfig
{
    public string EnvironmentName { get; set; }
    public int ReplicaCount { get; set; }
    public string ImageTag { get; set; }
    public string LogLevel { get; set; }
    public string ApiUrl { get; set; }
}
    

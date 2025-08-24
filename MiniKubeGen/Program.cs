using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

// ייבוא המודלים שיצרנו
using MiniKubeGen.Models;
using MiniKubeGen.Models.Kube;

// --- התחלת התוכנית ---

// 1. קריאת שם הסביבה מהפרמטרים שהועברו לתוכנית
if (args.Length == 0)
{
    Console.WriteLine("Error: Please provide an environment name (e.g., stg or prd).");
    return; // יציאה מהתוכנית אם אין פרמטר
}
string env = args[0]; // הפרמטר הראשון הוא שם הסביבה

Console.WriteLine($"Generating manifests for environment: {env}...");

// 2. בניית נתיב לקובץ הקונפיגורציה וקריאה שלו
string configFile = Path.Combine("inputs", $"values.{env}.json");
if (!File.Exists(configFile))
{
    Console.WriteLine($"Error: Configuration file not found at '{configFile}'");
    return;
}
string jsonContent = File.ReadAllText(configFile);

// 3. המרת ה-JSON לאובייקט C# (Deserialization)
// כאן אנחנו משתמשים במודלים שהגדרנו ב-Values.cs
var appConfig = JsonSerializer.Deserialize<AppConfig>(jsonContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

// --- בניית האובייקטים של קוברנטיס בזיכרון ---

// 4. בניית אובייקט ה-ConfigMap
var configMap = new ConfigMap
{
    Metadata = new Metadata
    {
        Name = $"{appConfig.AppName}-config",
        Labels = new Dictionary<string, string> { { "app", appConfig.AppName } }
    },
    Data = new Dictionary<string, string>
    {
        { "LOG_LEVEL", appConfig.Config.LogLevel },
        { "API_URL", appConfig.Config.ApiUrl },
        { "ENVIRONMENT", appConfig.Config.EnvironmentName }
    }
};

// 5. בניית אובייקט ה-Deployment
var deployment = new Deployment
{
    Metadata = new Metadata
    {
        Name = $"{appConfig.AppName}-deployment",
        Labels = new Dictionary<string, string> { { "app", appConfig.AppName } }
    },
    Spec = new DeploymentSpec
    {
        Replicas = appConfig.Config.ReplicaCount,
        Selector = new Selector
        {
            MatchLabels = new Dictionary<string, string> { { "app", appConfig.AppName } }
        },
        Template = new PodTemplate
        {
            Metadata = new Metadata
            {
                Labels = new Dictionary<string, string> { { "app", appConfig.AppName } }
            },
            Spec = new PodSpec
            {
                Containers = new List<Container>
                {
                    new Container
                    {
                        Name = $"{appConfig.AppName}-container",
                        Image = $"my-repo/{appConfig.AppName}:{appConfig.Config.ImageTag}"
                    }
                }
            }
        }
    }
};

// --- המרת האובייקטים ל-YAML וכתיבה לקבצים ---

// 6. הגדרת ה-Serializer של YamlDotNet
var serializer = new SerializerBuilder()
    .WithNamingConvention(CamelCaseNamingConvention.Instance) // כדי שהפלט יהיה camelCase כמו ב-YAML סטנדרטי
    .Build();

// 7. המרת האובייקטים לטקסט YAML
string configMapYaml = serializer.Serialize(configMap);
string deploymentYaml = serializer.Serialize(deployment);

// 8. כתיבת הטקסט לקבצים בתיקיית הפלט
string outputDir = "output";
Directory.CreateDirectory(outputDir); // יצירת התיקייה אם היא לא קיימת

File.WriteAllText(Path.Combine(outputDir, "configmap.yaml"), configMapYaml);
File.WriteAllText(Path.Combine(outputDir, "deployment.yaml"), deploymentYaml);

Console.WriteLine("Manifests generated successfully in 'output' directory!");
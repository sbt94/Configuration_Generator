using System.Collections.Generic;
using YamlDotNet.Serialization;

namespace MiniKubeGen.Models.Kube;

public class ConfigMap
{
    public string ApiVersion { get; set; } = "v1";
    public string Kind { get; set; } = "ConfigMap";
    public Metadata Metadata { get; set; }
    public Dictionary<string, string> Data { get; set; }
}

public class Deployment
{
    public string ApiVersion { get; set; } = "apps/v1";
    public string Kind { get; set; } = "Deployment";
    public Metadata Metadata { get; set; }
    public DeploymentSpec Spec { get; set; }
}

public class Metadata
{
    public string Name { get; set; }
    public Dictionary<string, string> Labels { get; set; }
}

public class DeploymentSpec
{
    public int Replicas { get; set; }
    public Selector Selector { get; set; }
    public PodTemplate Template { get; set; }
}

public class Selector
{
    public Dictionary<string, string> MatchLabels { get; set; }
}

public class PodTemplate
{
    public Metadata Metadata { get; set; }
    public PodSpec Spec { get; set; }
}

public class PodSpec
{
    public List<Container> Containers { get; set; }
}

public class Container
{
    public string Name { get; set; }
    public string Image { get; set; }
}
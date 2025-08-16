public class ChatRequest
{
    public Content[] contents { get; set; }
    public GenerationConfig generationConfig { get; set; }
}

public class Content
{
    public Part[] parts { get; set; }
}

public class Part
{
    public string text { get; set; }
}

public class GenerationConfig
{
    public double temperature { get; set; }
    public int candidateCount { get; set; }
    public int maxOutputTokens { get; set; }
}
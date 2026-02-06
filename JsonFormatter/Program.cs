using System.Text.Json;

if (args.Length == 0)
{
    Console.Error.WriteLine("Error: No file path provided.");
    Console.Error.WriteLine("Usage: JsonFormatter <path-to-json-file>");
    return 1;
}

string inputPath = args[0];

if (!File.Exists(inputPath))
{
    Console.Error.WriteLine($"Error: File not found: {inputPath}");
    return 1;
}

string directory = Path.GetDirectoryName(inputPath) ?? string.Empty;
string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(inputPath);
string extension = Path.GetExtension(inputPath);
string outputPath = Path.Combine(directory, $"{fileNameWithoutExtension}.formatted{extension}");

try
{
    Console.WriteLine($"Formatting: {inputPath}");

    using FileStream inputStream = File.OpenRead(inputPath);
    using FileStream outputStream = File.Create(outputPath);
    using JsonDocument document = JsonDocument.Parse(inputStream);
    using Utf8JsonWriter writer = new(outputStream, new JsonWriterOptions { Indented = true });

    document.RootElement.WriteTo(writer);

    Console.WriteLine("Formatting complete!");
    Console.WriteLine($"Saved to {outputPath}");
    return 0;
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    if (File.Exists(outputPath)) File.Delete(outputPath);
    return 1;
}
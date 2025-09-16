public class Documento
{
    public string Solicitante { get; set; } = string.Empty;
    public string Demandado { get; set; } = string.Empty;
    public string Fundamentos { get; set; } = string.Empty;
    public string Peticiones { get; set; } = string.Empty;

    public void Mostrar()
    {
        Console.WriteLine("==== DOCUMENTO LEGAL ====");
        Console.WriteLine($"Solicitante: {Solicitante}");
        Console.WriteLine($"Demandado: {Demandado}");
        Console.WriteLine($"Fundamentos: {Fundamentos}");
        Console.WriteLine($"Peticiones: {Peticiones}");
    }
}
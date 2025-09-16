class Program
{
    static void Main()
    {
        Console.WriteLine("CHATBOT ASESOR LEGAL - PATRÓN BUILDER");

        // Primer ejemplo - Tu código original
        IDocumentoBuilder builder = new TutelaBuilder();
        DirectorDocumento director = new DirectorDocumento();

        Documento tutela = director.ConstruirDocumento(builder,
            solicitante: "Juan Pérez",
            demandado: "EPS SURA",
            fundamentos: "Se vulnera el derecho fundamental a la salud",
            peticiones: "Se ordene la entrega inmediata del medicamento");

        tutela.Mostrar();

        Console.WriteLine("\nSEGUNDO EJEMPLO\n");


        IDocumentoBuilder builder2 = new TutelaBuilder();
        
        Documento tutela2 = director.ConstruirDocumento(builder2,
            solicitante: "María García López",
            demandado: "Colegio San José",
            fundamentos: "Se vulnera el derecho fundamental a la educación",
            peticiones: "Se ordene permitir el acceso a clases presenciales");

        tutela2.Mostrar();
    }
}
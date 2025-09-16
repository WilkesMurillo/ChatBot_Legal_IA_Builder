public class TutelaBuilder : IDocumentoBuilder
{
    private Documento _documento = new Documento();

    public void AgregarDatosSolicitante(string nombre)
    {
        _documento.Solicitante = nombre;
    }

    public void AgregarDatosDemandado(string nombre)
    {
        _documento.Demandado = nombre;
    }

    public void AgregarFundamentosLegales(string fundamentos)
    {
        _documento.Fundamentos = fundamentos + " (Fundamento especial para TUTELA)";
    }

    public void AgregarPeticiones(string peticiones)
    {
        _documento.Peticiones = peticiones;
    }

    public Documento ObtenerDocumento()
    {
        return _documento;
    }
}
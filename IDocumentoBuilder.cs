public interface IDocumentoBuilder
{
    void AgregarDatosSolicitante(string nombre);
    void AgregarDatosDemandado(string nombre);
    void AgregarFundamentosLegales(string fundamentos);
    void AgregarPeticiones(string peticiones);
    Documento ObtenerDocumento();
}
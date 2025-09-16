public class DirectorDocumento
{
    public Documento ConstruirDocumento(IDocumentoBuilder builder,
                                        string solicitante,
                                        string demandado,
                                        string fundamentos,
                                        string peticiones)
    {
        builder.AgregarDatosSolicitante(solicitante);
        builder.AgregarDatosDemandado(demandado);
        builder.AgregarFundamentosLegales(fundamentos);
        builder.AgregarPeticiones(peticiones);
        return builder.ObtenerDocumento();
    }
}
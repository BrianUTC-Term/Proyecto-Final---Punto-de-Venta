namespace WinFormsApp1.Formularios
{
    public partial class FrmEstadisticas
    {
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            AgreganBotonFacturas();
            AjusteVentana.Aplican(this);
        }
    }
}

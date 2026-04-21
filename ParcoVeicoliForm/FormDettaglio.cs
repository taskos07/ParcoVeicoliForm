public partial class AutoForm : Form
{
    public Auto NuovaAuto { get; private set; }

    public AutoForm()
    {
        InitializeComponent();
    }

    private void btnConferma_Click(object sender, EventArgs e)
    {
        NuovaAuto = new Auto(
            (int)nudPorte.Value,
            (Tipo)cmbTipo.SelectedItem
        );

        DialogResult = DialogResult.OK;
        Close();
    }
}
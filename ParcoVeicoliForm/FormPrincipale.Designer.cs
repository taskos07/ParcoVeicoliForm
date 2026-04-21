partial class MainForm
{
    private System.Windows.Forms.DataGridView dgvAuto;
    private System.Windows.Forms.Button btnAggiungi;
    private System.Windows.Forms.Button btnSalva;
    private System.Windows.Forms.Button btnCarica;

    private void InitializeComponent()
    {
        dgvAuto = new DataGridView();
        btnAggiungi = new Button();
        btnSalva = new Button();
        btnCarica = new Button();

        dgvAuto.Dock = DockStyle.Top;
        dgvAuto.Height = 200;

        btnAggiungi.Text = "Aggiungi Nuova";
        btnSalva.Text = "Salva CSV";
        btnCarica.Text = "Carica CSV";

        btnAggiungi.Top = 210;
        btnSalva.Top = 210;
        btnCarica.Top = 210;

        btnSalva.Left = 120;
        btnCarica.Left = 240;

        btnAggiungi.Click += btnAggiungi_Click;
        btnSalva.Click += btnSalva_Click;
        btnCarica.Click += btnCarica_Click;

        Controls.Add(dgvAuto);
        Controls.Add(btnAggiungi);
        Controls.Add(btnSalva);
        Controls.Add(btnCarica);
    }
}
public partial class MainForm : Form
{
    private List<Auto> lista = new List<Auto>();

    public MainForm()
    {
        InitializeComponent();
        Aggiorna();
    }

    private void Aggiorna()
    {
        dgvAuto.DataSource = null;
        dgvAuto.DataSource = lista;
    }

    private void btnAggiungi_Click(object sender, EventArgs e)
    {
        AutoForm f = new AutoForm();

        if (f.ShowDialog() == DialogResult.OK)
        {
            lista.Add(f.NuovaAuto);
            Aggiorna();
        }
    }

    private void btnSalva_Click(object sender, EventArgs e)
    {
        using StreamWriter sw = new StreamWriter("auto.csv");

        foreach (var a in lista)
            sw.WriteLine($"{a}");
    }

    private void btnCarica_Click(object sender, EventArgs e)
    {
        if (!File.Exists("auto.csv")) return;

        lista.Clear();

        foreach (var r in File.ReadAllLines("auto.csv"))
        {
            var p = r.Split(';');
            lista.Add(new Auto(int.Parse(p[0]), Enum.Parse<Tipo>(p[1])));
        }

        Aggiorna();
    }
}
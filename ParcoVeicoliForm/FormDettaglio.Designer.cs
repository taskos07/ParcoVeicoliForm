partial class AutoForm
{
    private System.ComponentModel.IContainer components = null;

    private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
    private System.Windows.Forms.NumericUpDown nudPorte;
    private System.Windows.Forms.ComboBox cmbTipo;
    private System.Windows.Forms.Button btnConferma;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        tableLayoutPanel1 = new TableLayoutPanel();
        nudPorte = new NumericUpDown();
        cmbTipo = new ComboBox();
        btnConferma = new Button();

        tableLayoutPanel1.ColumnCount = 2;
        tableLayoutPanel1.RowCount = 3;
        tableLayoutPanel1.Dock = DockStyle.Fill;

        tableLayoutPanel1.Controls.Add(new Label() { Text = "Porte:" }, 0, 0);
        tableLayoutPanel1.Controls.Add(nudPorte, 1, 0);

        tableLayoutPanel1.Controls.Add(new Label() { Text = "Alimentazione:" }, 0, 1);
        tableLayoutPanel1.Controls.Add(cmbTipo, 1, 1);

        tableLayoutPanel1.Controls.Add(btnConferma, 1, 2);

        nudPorte.Minimum = 2;
        nudPorte.Maximum = 5;

        cmbTipo.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbTipo.DataSource = Enum.GetValues(typeof(Tipo));

        btnConferma.Text = "Conferma";
        btnConferma.Click += btnConferma_Click;

        Controls.Add(tableLayoutPanel1);
    }
}
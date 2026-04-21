public class Officina
{
    private string nome;
    private string indirizzo;
    public List<Veicolo> veicoli;

    public Officina()
    {
        this.nome = "";
        this.indirizzo = "";
        this.veicoli = new List<Veicolo>();
    }

    public Officina(string nome, string indirizzo, List<Veicolo> veicoli)
    {
        this.nome = nome;
        this.indirizzo = indirizzo;
        this.veicoli = veicoli;
    }
        
}
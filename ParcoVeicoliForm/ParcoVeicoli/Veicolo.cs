public class Veicolo
{
    private string targa;
    private string marca;
    private string modello;
    private float prezzoBase;
    private int km;
    
    public  Veicolo()
    {
        this.targa = "";
        this.marca = "";
        this.modello = "";
        this.prezzoBase = 0;
        this.km = 0;
    }

    public Veicolo(string targa, string marca, string modello, float prezzoBase, int km)
    {
        this.targa = targa;
        this.marca = marca;
        this.modello = modello;
        this.prezzoBase = prezzoBase;
        this.km = km;
    }

    public bool ProvaScontoCalcolo(float percentuale, out float prezzoFinale)
    {
        prezzoFinale = percentuale > 0 && percentuale < 20 ? prezzoBase * percentuale / 100 : prezzoBase;
        return percentuale > 0 && percentuale < 20;
    }

    public int AggiornaChilometraggio(ref int kmAttuali, int kmPercorsi)
    {
        return kmAttuali +=  kmPercorsi;
    }
}
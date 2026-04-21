public enum Tipo
{
    Benzina,Diesel, Elettrico
}
public class Auto
{
    public int Porte { get; set; }
    public Tipo Alimentazione { get; set; }

    public Auto()
    {
        Porte = 0;
        Alimentazione = Tipo.Benzina;
    }

    public Auto(int porte, Tipo alimentazione)
    {
        this.Porte = porte;
        this.Alimentazione = alimentazione;
    }
    
    
}
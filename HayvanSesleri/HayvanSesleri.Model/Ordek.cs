namespace HayvanSesleri.Model;

public class Ordek : Hayvan
{
    public override string Tur => "Ördek";
    public Ordek(string ad) : base(ad) { }
    public override string SesCikar() => "Vak vak!";
}

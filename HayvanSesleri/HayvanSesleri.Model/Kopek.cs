namespace HayvanSesleri.Model;

public class Kopek : Hayvan
{
    public override string Tur => "Köpek";
    public Kopek(string ad) : base(ad) { }
    public override string SesCikar() => "Hav hav!";
}

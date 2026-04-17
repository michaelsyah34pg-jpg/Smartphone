ISmartPhone hpBudi = new Iphone();

Fotografer fotografer = new Fotografer();
fotografer.Kerja(hpBudi);

hpBudi = new samsung();
fotografer.Kerja(hpBudi);

interface ISmartPhone
{
    public void AmbilFoto();

}

class Iphone : ISmartPhone
{
    public void AmbilFoto()
    {
        Console.WriteLine("Mengaktifkan sensor kamera premium...*cekrek!*");
    }
}

class samsung : ISmartPhone
{
    public void AmbilFoto()
    {
        Console.WriteLine("Mengaktifkan fitur Beauty...*cekrek!*");
    }
}
class Fotografer
{
    public void Kerja(ISmartPhone hp)
    {
        hp.AmbilFoto();
    }
}
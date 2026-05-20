using System.Runtime.CompilerServices;

abstract class PesananKopi
{
    private string namaPelanggan {  get; set; }
    private int nomorAntrian {  get; set; }
    private string menuKopi { get; set; }

    public PesananKopi(string namaPelanggan, int nomorAntrian, string menuKopi)
    {
        this.namaPelanggan = namaPelanggan;
        this.nomorAntrian = nomorAntrian;
        this.menuKopi = menuKopi;
    }
    public void tampilInfo()
    {
        Console.WriteLine("Nama :" + namaPelanggan + "No :" + nomorAntrian + "Menu :" + menuKopi);
    }

    //public void totalharga()
    //{
    //    Console.WriteLine("total harganya segini :");
    //}
}


class PesananDineIn : PesananKopi
{

    public int hargaPerCub { get; set; }
    public int jumlahCup {  get; set; }

    public PesananDineIn(string namaPelanggan, string menuKopi, int nomorAntrian, int hargaPerCup, int jumlahCup)
    {
        this.hargaPerCub += hargaPerCup;
        this.jumlahCup += jumlahCup;
    }

    public void tampilInfo()
    {
        Console.WriteLine("Nama :" + namaPelanggan + "No :" + nomorAntrian + "Menu :" + menuKopi);
        Console.WriteLine("Total :" ,hargaPerCub * jumlahCup );
    }

    public void totalharga()
    {
        Console.WriteLine("total harganya segini :");
    }
}

class PesanTakeAway : PesananKopi
{
    public int hargaPerCub { get; set; }
    public int biayaKemasan { get; set; }
    public int jumlahCup { get; set; }


    public PesanTakeAway(string namaPelanggan, string menuKopi, int nomorAntrian, int hargaPerCub, int hargaKemasan, int jumlahCup)
    {
        this.hargaPerCub = hargaPerCub;
        this.biayaKemasan = hargaKemasan;
        this.jumlahCup = jumlahCup;
    }

    public void tampilInfo()
    {
        Console.WriteLine("Nama :" + namaPelanggan + "No :" + nomorAntrian + "Menu :" + menuKopi);
        Console.WriteLine("Total :", (hargaPerCub * jumlahCup) + biayaKemasan);
    }

    public override void totalharga()
    {
        Console.WriteLine();
        Console.WriteLine();
    }
}

public class program
{
    static void Main(string[] args)
    {
        PesananDineIn dinein1 = new PesananDineIn("Jaki", "V60", "09", 6000, );
        PesanTakeAway takeaway1 = new PesanTakeAway("Jaki", "V60", "08", 8000, );

        Console.WriteLine()
    }
        
}
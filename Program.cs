using System.Xml;
using static System.Runtime.InteropServices.JavaScript.JSType;

string pilihan, ulang;
decimal hasil;

decimal konversiSuhu(decimal celcius)
{
    return 1.8m * celcius + 32;
}

decimal konversiJarak(decimal kilometer)
{
    return kilometer* 0.62m;
}

decimal konversiMataUang(decimal idr,decimal rate = 16000)
{
    return idr / rate;
}

while (true)
{
    Console.Clear();
    Console.WriteLine("Smart unit converter");
    Console.WriteLine("[1] konversi celcius - fahrenheit");
    Console.WriteLine("[2] konversi kilometer - miles");
    Console.WriteLine("[3] konversi IDR - USD");
    Console.WriteLine("[4] Exit");
    Console.Write("Pilihan anda:");
    pilihan = Console.ReadLine();

    if (pilihan == "1")
    {
        Console.Write("Masukkan suhu Celcius: ");
        decimal celcius = decimal.Parse(Console.ReadLine());

        hasil = konversiSuhu(celcius);
        Console.WriteLine($" Hasil: {hasil} F");
        
    }
    else if (pilihan == "2")
    {
        Console.Write("Masukkan kilometer: ");
        decimal kilometer = decimal.Parse(Console.ReadLine());

        hasil = konversiJarak(kilometer);
        Console.WriteLine($"Hasil: {hasil} KM");
     
    }
    else if (pilihan == "3")
    {
        Console.Write("Masukkan nilai Idr nya: ");
        decimal idr = decimal.Parse(Console.ReadLine());

        Console.Write("Nilai rate saat ini Rp 16000. Tekan 'Y' jika ingin mengubah rate: ");
        pilihan = Console.ReadLine();

        if (pilihan.ToUpper() == "Y") 
        {
            Console.Write("rate yang diinginkan: Rp ");
            decimal rate = decimal.Parse(Console.ReadLine());   

            hasil = konversiMataUang(idr, rate);
        }
        else 
        {
            hasil = konversiMataUang(idr);
        }
        Console.WriteLine($"Hasil : {hasil} USD");
       
    }
    else if (pilihan == "4") 
    {
        break;
    }
    else
    {
        Console.WriteLine("Pilihan invalid");
        
    }
    Console.ReadLine();
}


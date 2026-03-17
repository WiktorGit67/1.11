using System;
using System.Collections.Generic;

class KlientSklepu
{
    // Pola
    public string imie;
    public string nazwisko;
    public string adres;
    public string numerTelefonu;
    public string email;
    public DateTime dataUrodzenia;

    public List<string> historiaZakupow;
    public List<string> ulubioneProdukty;
    private double saldoKonta;

    // Konstruktor
    public KlientSklepu(string imie, string nazwisko, string adres, string numerTelefonu, string email, DateTime dataUrodzenia, double saldoPoczatkowe)
    {
        this.imie = imie;
        this.nazwisko = nazwisko;
        this.adres = adres;
        this.numerTelefonu = numerTelefonu;
        this.email = email;
        this.dataUrodzenia = dataUrodzenia;

        historiaZakupow = new List<string>();
        ulubioneProdukty = new List<string>();
        saldoKonta = saldoPoczatkowe;
    }

    // Metody

    public void ZlozZamowienie(string produkt, double cena)
    {
        if (saldoKonta >= cena)
        {
            saldoKonta -= cena;
            historiaZakupow.Add(produkt);
            Console.WriteLine("Zamowienie zlozone: " + produkt + ". Pozostale saldo: " + saldoKonta + " zl.");
        }
        else
        {
            Console.WriteLine("Niewystarczajace srodki na koncie.");
        }
    }

    public void ZmienDane(string nowyAdres = null, string nowyNumer = null, string nowyEmail = null)
    {
        if (nowyAdres != null) adres = nowyAdres;
        if (nowyNumer != null) numerTelefonu = nowyNumer;
        if (nowyEmail != null) email = nowyEmail;

        Console.WriteLine("Dane klienta zostaly zaktualizowane.");
    }

    public void SprawdzSaldo()
    {
        Console.WriteLine("Saldo konta: " + saldoKonta + " zl.");
    }

    public void DodajDoUlubionych(string produkt)
    {
        ulubioneProdukty.Add(produkt);
        Console.WriteLine("Produkt dodany do ulubionych: " + produkt);
    }
}
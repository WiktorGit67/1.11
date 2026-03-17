class Program
{
    static void Main(string[] args)
    {
        KlientSklepu klient1 = new KlientSklepu(
            "Jan",
            "Kowalski",
            "ul. Kwiatowa 10, Warszawa",
            "123456789",
            "jan.kowalski@example.com",
            new DateTime(1990, 5, 20),
            500.0
        );

        klient1.SprawdzSaldo();
        klient1.ZlozZamowienie("Laptop", 300.0);
        klient1.DodajDoUlubionych("Smartfon");
        klient1.ZmienDane(nowyAdres: "ul. Sloneczna 5, Warszawa");
        klient1.SprawdzSaldo();
    }
}
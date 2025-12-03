using System;
using System.Collections.Generic;

namespace KuantumAmbari
{
    // Custom Exception
    public class KuantumCokusuException : Exception
    {
        public KuantumCokusuException(string id) : base($"Nesne patladı: {id}") { }
    }

    // Interface for critical items
    public interface IKritik
    {
        void AcilDurumSogutmasi();
    }

    // Abstract base class
    public abstract class KuantumNesnesi
    {
        public string ID { get; private set; }

        private double stabilite;
        public double Stabilite
        {
            get => stabilite;
            protected set
            {
                if (value > 100) stabilite = 100;
                else if (value < 0) stabilite = value; // allow check for exception by caller
                else stabilite = value;
            }
        }

        private int tehlikeSeviyesi;
        public int TehlikeSeviyesi
        {
            get => tehlikeSeviyesi;
            private set
            {
                if (value < 1) tehlikeSeviyesi = 1;
                else if (value > 10) tehlikeSeviyesi = 10;
                else tehlikeSeviyesi = value;
            }
        }

        protected KuantumNesnesi(string id, double stabilite, int tehlike)
        {
            ID = id;
            Stabilite = Math.Max(0, Math.Min(100, stabilite));
            TehlikeSeviyesi = tehlike;
        }

        public abstract void AnalizEt();

        public string DurumBilgisi()
        {
            return $"{ID} - Stabilite: {Stabilite:0.##}%";
        }

        protected void CheckCollapse()
        {
            if (Stabilite <= 0)
                throw new KuantumCokusuException(ID);
        }
    }

    // VeriPaketi
    public class VeriPaketi : KuantumNesnesi
    {
        public VeriPaketi(string id, double stabilite) : base(id, stabilite, 1) { }

        public override void AnalizEt()
        {
            Stabilite -= 5;
            Console.WriteLine("Veri içeriği okundu.");
            CheckCollapse();
        }
    }

    // KaranlikMadde
    public class KaranlikMadde : KuantumNesnesi, IKritik
    {
        public KaranlikMadde(string id, double stabilite, int tehlike) : base(id, stabilite, tehlike) { }

        public override void AnalizEt()
        {
            Stabilite -= 15;
            Console.WriteLine("Karanlık madde analiz edildi.");
            CheckCollapse();
        }

        public void AcilDurumSogutmasi()
        {
            Stabilite = Math.Min(100, Stabilite + 50);
            Console.WriteLine("Acil durum soğutması uygulandı.");
        }
    }

    // AntiMadde
    public class AntiMadde : KuantumNesnesi, IKritik
    {
        public AntiMadde(string id, double stabilite, int tehlike) : base(id, stabilite, tehlike) { }

        public override void AnalizEt()
        {
            Stabilite -= 25;
            Console.WriteLine("Evrenin dokusu titriyor...");
            CheckCollapse();
        }

        public void AcilDurumSogutmasi()
        {
            Stabilite = Math.Min(100, Stabilite + 50);
            Console.WriteLine("Acil durum soğutması uygulandı.");
        }
    }

    class Program
    {
        static Random rnd = new Random();

        static KuantumNesnesi RastgeleUret()
        {
            int tip = rnd.Next(3);
            string id = Guid.NewGuid().ToString().Split('-')[0].ToUpper();
            switch (tip)
            {
                case 0:
                    return new VeriPaketi(id, rnd.Next(30, 101));
                case 1:
                    return new KaranlikMadde(id, rnd.Next(20, 91), rnd.Next(5, 9));
                default:
                    return new AntiMadde(id, rnd.Next(10, 81), rnd.Next(8, 10));
            }
        }

        static void Main(string[] args)
        {
            var env = new List<KuantumNesnesi>();

            try
            {
                while (true)
                {
                    Console.WriteLine("\nKUANTUM AMBARI KONTROL PANELİ");
                    Console.WriteLine("1. Yeni Nesne Ekle");
                    Console.WriteLine("2. Tüm Envanteri Listele");
                    Console.WriteLine("3. Nesneyi Analiz Et (ID ile)");
                    Console.WriteLine("4. Acil Durum Soğutması Yap (IKritik olanlar için)");
                    Console.WriteLine("5. Çıkış");
                    Console.Write("Seçiminiz: ");
                    var sec = Console.ReadLine();

                    if (sec == "1")
                    {
                        var nesne = RastgeleUret();
                        env.Add(nesne);
                        Console.WriteLine($"Eklendi: {nesne.DurumBilgisi()}");
                    }
                    else if (sec == "2")
                    {
                        Console.WriteLine("Envanter:");
                        foreach (var n in env)
                            Console.WriteLine(n.DurumBilgisi());
                    }
                    else if (sec == "3")
                    {
                        Console.Write("Analiz edilecek ID: ");
                        var id = Console.ReadLine();
                        var nes = env.Find(x => x.ID.Equals(id, StringComparison.OrdinalIgnoreCase));
                        if (nes == null) Console.WriteLine("Bulunamadı.");
                        else nes.AnalizEt();
                    }
                    else if (sec == "4")
                    {
                        Console.Write("Soğutulacak ID: ");
                        var id = Console.ReadLine();
                        var nes = env.Find(x => x.ID.Equals(id, StringComparison.OrdinalIgnoreCase));
                        if (nes == null) Console.WriteLine("Bulunamadı.");
                        else if (nes is IKritik kritik)
                            kritik.AcilDurumSogutmasi();
                        else
                            Console.WriteLine("Bu nesne soğutulamaz!");
                    }
                    else if (sec == "5")
                    {
                        Console.WriteLine("Çıkılıyor...");
                        break;
                    }
                    else Console.WriteLine("Geçersiz seçim.");
                }
            }
            catch (KuantumCokusuException ex)
            {
                Console.WriteLine("\n\nSİSTEM ÇÖKTÜ! TAHLİYE BAŞLATILIYOR...");
                Console.WriteLine(ex.Message);
            }
        }
    }
}


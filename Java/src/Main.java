import java.util.*;

public class Main {
    public static void main(String[] args) {
        Scanner scanner = new Scanner(System.in);
        List<KuantumNesnesi> envanter = new ArrayList<>();
        Random random = new Random();

        while(true) {
            System.out.println("\nKUANTUM AMBARI KONTROL PANELİ");
            System.out.println("1. Yeni Nesne Ekle");
            System.out.println("2. Tüm Envanteri Listele");
            System.out.println("3. Nesneyi Analiz Et");
            System.out.println("4. Acil Durum Soğutması Yap");
            System.out.println("5. Çıkış");
            System.out.print("Seçiminiz: ");

            int secim = scanner.nextInt();
            scanner.nextLine(); // Enter temizleme

            try {
                if(secim == 1) {
                    int tip = random.nextInt(3);
                    String id = "Nesne" + (envanter.size() + 1);
                    if(tip == 0) envanter.add(new VeriPaketi(id));
                    else if(tip == 1) envanter.add(new KaranlikMadde(id));
                    else envanter.add(new AntiMadde(id));
                    System.out.println(id + " eklendi!");
                }
                else if(secim == 2) {
                    for(KuantumNesnesi nesne : envanter) {
                        System.out.println(nesne.durumBilgisi());
                    }
                }
                else if(secim == 3) {
                    System.out.print("Analiz edilecek nesne ID: ");
                    String id = scanner.nextLine();
                    KuantumNesnesi secilen = null;
                    for(KuantumNesnesi nesne : envanter) {
                        if(nesne.getId().equals(id)) secilen = nesne;
                    }
                    if(secilen != null) secilen.analizEt();
                    else System.out.println("Nesne bulunamadı!");
                }
                else if(secim == 4) {
                    System.out.print("Soğutma yapılacak nesne ID: ");
                    String id = scanner.nextLine();
                    KuantumNesnesi secilen = null;
                    for(KuantumNesnesi nesne : envanter) {
                        if(nesne.getId().equals(id)) secilen = nesne;
                    }
                    if(secilen != null) {
                        if(secilen instanceof IKritik) {
                            ((IKritik) secilen).acilDurumSogutmasi();
                        } else {
                            System.out.println("Bu nesne soğutulamaz!");
                        }
                    } else System.out.println("Nesne bulunamadı!");
                }
                else if(secim == 5) {
                    System.out.println("Programdan çıkılıyor...");
                    break;
                }
            } catch(KuantumCokusuException e) {
                System.out.println(e.getMessage());
                break; // Game Over
            }
        }

        scanner.close();
    }
}

// Abstract class
abstract class KuantumNesnesi {
    private String id;
    private double stabilite;
    private int tehlikeSeviyesi;

    public KuantumNesnesi(String id, double stabilite, int tehlikeSeviyesi) {
        this.id = id;
        setStabilite(stabilite);
        this.tehlikeSeviyesi = tehlikeSeviyesi;
    }

    public String getId() { return id; }
    public double getStabilite() { return stabilite; }
    public int getTehlikeSeviyesi() { return tehlikeSeviyesi; }

    public void setStabilite(double stabilite) {
        if(stabilite > 100) this.stabilite = 100;
        else if(stabilite < 0) this.stabilite = 0;
        else this.stabilite = stabilite;
    }

    public abstract void analizEt() throws KuantumCokusuException;

    public String durumBilgisi() {
        return "ID: " + id + ", Stabilite: " + stabilite;
    }
}

// Interface
interface IKritik {
    void acilDurumSogutmasi();
}

// Exception
class KuantumCokusuException extends Exception {
    public KuantumCokusuException(String id) {
        super("SİSTEM ÇÖKTÜ! TAHLİYE BAŞLATILIYOR... Patlayan nesne ID: " + id);
    }
}

// Concrete classes
class VeriPaketi extends KuantumNesnesi {
    public VeriPaketi(String id) { super(id, 100, 1); }

    @Override
    public void analizEt() throws KuantumCokusuException {
        setStabilite(getStabilite() - 5);
        System.out.println("Veri içeriği okundu.");
        if(getStabilite() <= 0) throw new KuantumCokusuException(getId());
    }
}

class KaranlikMadde extends KuantumNesnesi implements IKritik {
    public KaranlikMadde(String id) { super(id, 100, 7); }

    @Override
    public void analizEt() throws KuantumCokusuException {
        setStabilite(getStabilite() - 15);
        System.out.println("Karanlık madde analiz edildi!");
        if(getStabilite() <= 0) throw new KuantumCokusuException(getId());
    }

    @Override
    public void acilDurumSogutmasi() {
        setStabilite(getStabilite() + 50);
        System.out.println("Acil durum soğutması yapıldı!");
    }
}

class AntiMadde extends KuantumNesnesi implements IKritik {
    public AntiMadde(String id) { super(id, 100, 10); }

    @Override
    public void analizEt() throws KuantumCokusuException {
        setStabilite(getStabilite() - 25);
        System.out.println("Evrenin dokusu titriyor...");
        if(getStabilite() <= 0) throw new KuantumCokusuException(getId());
    }

    @Override
    public void acilDurumSogutmasi() {
        setStabilite(getStabilite() + 50);
        System.out.println("Acil durum soğutması yapıldı!");
    }
}

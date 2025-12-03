import uuid
import random
from abc import ABC, abstractmethod

class KuantumCokusuException(Exception):
    def __init__(self, id):
        super().__init__(f"Nesne çöktü: {id}")

class IKritik(ABC):
    @abstractmethod
    def acil_durum_sogutmasi(self):
        pass

class KuantumNesnesi(ABC):
    def __init__(self):
        self.ID = None
        self._stabilite = 100.0
        self.tehlike_seviyesi = 1

    @property
    def stabilite(self):
        return self._stabilite

    @stabilite.setter
    def stabilite(self, v):
        if v < 0:
            self._stabilite = 0
        elif v > 100:
            self._stabilite = 100
        else:
            self._stabilite = v

    @abstractmethod
    def analiz_et(self):
        pass

    def durum_bilgisi(self):
        return f"{self.ID} | Stabilite: {self.stabilite}"

class VeriPaketi(KuantumNesnesi):
    def analiz_et(self):
        self.stabilite -= 5
        print("Veri içeriği okundu.")

class KaranlikMadde(KuantumNesnesi, IKritik):
    def analiz_et(self):
        self.stabilite -= 15
        print("Karanlık madde analiz edildi.")

    def acil_durum_sogutmasi(self):
        self.stabilite += 50

class AntiMadde(KuantumNesnesi, IKritik):
    def analiz_et(self):
        self.stabilite -= 25
        print("Evrenin dokusu titriyor...")

    def acil_durum_sogutmasi(self):
        self.stabilite += 50

def yeni_nesne_uret():
    tip = random.choice([0,1,2])
    if tip == 0:
        n = VeriPaketi(); n.tehlike_seviyesi = 1
    elif tip == 1:
        n = KaranlikMadde(); n.tehlike_seviyesi = 6
    else:
        n = AntiMadde(); n.tehlike_seviyesi = 10
    n.ID = str(uuid.uuid4())[:6]
    n.stabilite = 100
    return n

def main():
    envanter = []
    while True:
        try:
            print("\n--- KUANTUM AMBARI KONTROL PANELİ ---")
            print("1) Yeni Nesne Ekle")
            print("2) Tüm Envanteri Listele")
            print("3) Nesneyi Analiz Et (ID ile)")
            print("4) Acil Durum Soğutması Yap (IKritik için)")
            print("5) Çıkış")
            secim = input("Seçiminiz: ").strip()

            if secim == "1":
                n = yeni_nesne_uret()
                envanter.append(n)
                print(f"{n.ID} eklendi. Tip: {type(n).__name__}")

            elif secim == "2":
                print("\n--- ENVANTER DURUM RAPORU ---")
                for n in envanter:
                    print(f"{n.durum_bilgisi()} | Tip: {type(n).__name__}")

            elif secim == "3":
                idg = input("Analiz edilecek ID'yi girin: ").strip()
                found = None
                for n in envanter:
                    if n.ID == idg:
                        found = n; break
                if not found:
                    print("ID bulunamadı."); continue

                found.analiz_et()
                if found.stabilite <= 0:
                    raise KuantumCokusuException(found.ID)

            elif secim == "4":
                idg = input("Soğutulacak ID'yi girin: ").strip()
                found = None
                for n in envanter:
                    if n.ID == idg:
                        found = n; break
                if not found:
                    print("ID bulunamadı."); continue

                if isinstance(found, IKritik):
                    found.acil_durum_sogutmasi()
                    print("Soğutma uygulandı.")
                else:
                    print("Bu nesne soğutulamaz!")

            elif secim == "5":
                break

            else:
                print("Geçersiz seçim.")

        except KuantumCokusuException as e:
            print("\n\nSİSTEM ÇÖKTÜ! TAHLİYE BAŞLATILIYOR...")
            print(e)
            return

        except Exception as e:
            print("Hata:", e)

if __name__ == "__main__":
    main()

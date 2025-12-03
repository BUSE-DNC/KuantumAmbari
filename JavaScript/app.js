const readline = require('readline');

class KuantumCokusuException extends Error {
    constructor(id) {
        super(`Nesne patladı: ${id}`);
        this.name = "KuantumCokusuException";
    }
}

class IKritik { // marker-ish; instances implement method
    AcilDurumSogutmasi() { throw "NotImplemented"; }
}

class KuantumNesnesi {
    constructor(id, stabilite, tehlike) {
        this.ID = id;
        this._stabilite = Math.max(0, Math.min(100, stabilite));
        this._tehlike = Math.max(1, Math.min(10, tehlike));
    }
    get Stabilite() { return this._stabilite; }
    set Stabilite(v) {
        this._stabilite = (v > 100 ? 100 : v);
    }
    AnalizEt() { throw "Abstract"; }
    DurumBilgisi() {
        return `${this.ID} - Stabilite: ${this.Stabilite.toFixed(2)}%`;
    }
    _checkCollapse() {
        if (this.Stabilite <= 0) throw new KuantumCokusuException(this.ID);
    }
}

class VeriPaketi extends KuantumNesnesi {
    AnalizEt() {
        this.Stabilite -= 5;
        console.log("Veri içeriği okundu.");
        this._checkCollapse();
    }
}

class KaranlikMadde extends KuantumNesnesi {
    AnalizEt() {
        this.Stabilite -= 15;
        console.log("Karanlık madde analiz edildi.");
        this._checkCollapse();
    }
    AcilDurumSogutmasi() {
        this.Stabilite = Math.min(100, this.Stabilite + 50);
        console.log("Acil durum soğutması uygulandı.");
    }
}

class AntiMadde extends KuantumNesnesi {
    AnalizEt() {
        this.Stabilite -= 25;
        console.log("Evrenin dokusu titriyor...");
        this._checkCollapse();
    }
    AcilDurumSogutmasi() {
        this.Stabilite = Math.min(100, this.Stabilite + 50);
        console.log("Acil durum soğutması uygulandı.");
    }
}

const rl = readline.createInterface({ input: process.stdin, output: process.stdout });
const env = [];
function ask(q) { return new Promise(res => rl.question(q, ans => res(ans))); }

function rastgeleUret() {
    const id = Math.random().toString(36).slice(2,10).toUpperCase();
    const t = Math.floor(Math.random()*3);
    if (t === 0) return new VeriPaketi(id, 30 + Math.random()*70, 1);
    if (t === 1) return new KaranlikMadde(id, 20 + Math.random()*70, 5 + Math.floor(Math.random()*5));
    return new AntiMadde(id, 10 + Math.random()*70, 8 + Math.floor(Math.random()*3));
}

(async function main(){
    try {
        while (true) {
            console.log("\nKUANTUM AMBARI KONTROL PANELİ");
            console.log("1. Yeni Nesne Ekle");
            console.log("2. Tüm Envanteri Listele");
            console.log("3. Nesneyi Analiz Et (ID ile)");
            console.log("4. Acil Durum Soğutması Yap (IKritik olanlar için)");
            console.log("5. Çıkış");
            let sec = (await ask("Seçiminiz: ")).trim();
            if (sec === "1") {
                const n = rastgeleUret();
                env.push(n);
                console.log("Eklendi:", n.DurumBilgisi());
            } else if (sec === "2") {
                console.log("Envanter:");
                env.forEach(n => console.log(n.DurumBilgisi()));
            } else if (sec === "3") {
                let id = (await ask("Analiz edilecek ID: ")).trim();
                let found = env.find(x => x.ID.toLowerCase()===id.toLowerCase());
                if (!found) console.log("Bulunamadı.");
                else found.AnalizEt();
            } else if (sec === "4") {
                let id = (await ask("Soğutulacak ID: ")).trim();
                let found = env.find(x => x.ID.toLowerCase()===id.toLowerCase());
                if (!found) console.log("Bulunamadı.");
                else if (typeof found.AcilDurumSogutmasi === 'function') found.AcilDurumSogutmasi();
                else console.log("Bu nesne soğutulamaz!");
            } else if (sec === "5") {
                console.log("Çıkılıyor...");
                break;
            } else console.log("Geçersiz seçim.");
        }
    } catch (e) {
        if (e.name === "KuantumCokusuException" || e instanceof Error && e.message && e.message.startsWith("Nesne patladı")) {
            console.log("\n\nSİSTEM ÇÖKTÜ! TAHLİYE BAŞLATILIYOR...");
            console.log(e.message || e);
        } else {
            console.error("Beklenmeyen hata:", e);
        }
    } finally {
        rl.close();
    }
})();

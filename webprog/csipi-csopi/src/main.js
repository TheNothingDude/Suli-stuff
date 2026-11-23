class Eszkoz {
  gyarto;
  _ar;
  constructor(gyarto, _ar) {
    this._ar = _ar;
    this.gyarto = gyarto;
  }
  get Ar() {
    return this._ar;
  }
  set Ar(ar) {
    if (ar <= 0 || typeof ar != "number") {
      console.log("nem jo az ugy");
      return;
    }
    this._ar = ar;
  }
  leiras() {
    return `${this.gyarto} : ${this._ar}`;
  }
}

class Laptop extends Eszkoz {
  ramGb;
  constructor(gyarto, ar, ramGb) {
    super(gyarto, ar);
    this.ramGb = ramGb;
  }
  leiras() {
    return `${super.leiras()}, ${this.ramGb}`;
  }
}

class JegyKalkulator {
  static pontSzazalek(elert, max) {
    return Number(((elert / max) * 100).toFixed(1));
  }
  static szazalekToJegy(szazalek) {
    switch (true) {
      case szazalek >= 80:
        return 5;
      case szazalek >= 60:
        return 4;
      case szazalek >= 50:
        return 3;
      case szazalek >= 40:
        return 2;
      default:
        return 1;
    }
  }
  static atlag(points) {
    if (!Array.isArray(points) || points.length == 0) return;
    return points.reduce((acc, current) => acc + current, 0) / points.length;
  }
}

const l1 = new Laptop("Asus", 150000, 32);
console.log(l1.leiras());

console.log(JegyKalkulator.pontSzazalek(57, 110));
console.log(
  JegyKalkulator.szazalekToJegy(JegyKalkulator.pontSzazalek(57, 110)),
);
const button = document.getElementById("mentesGomb");
button.addEventListener("click", () => {
  const inp_nev = document.getElementById("nev");
  const inp_evfoly = document.getElementById("evfolyam");
  const inp_pont = document.getElementById("pont");
  const inp_category = document.getElementById("kategoria");
  const eredmeny = document.getElementById("eredmeny");

  if (inp_nev.value.trim() === "" && inp_category.value.trim() === "") {
    eredmeny.textContent = "bad inp";
    return;
  }

  inp_evfoly.value = Number(inp_evfoly.value);
  inp_pont.value = Number(inp_pont.value);

  eredmeny.textContent = `${inp_nev.value}, ${inp_evfoly.value}, ${inp_pont.value}, ${inp_category.value}`;
});

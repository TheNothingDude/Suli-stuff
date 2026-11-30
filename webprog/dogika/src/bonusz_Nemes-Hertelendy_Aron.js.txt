// 1. Elvárt kimenet: "ÁFA-s ár: 12700 Ft" (jelenleg ReferenceError-t dob)

class ArSegito {
  static afasAr(netto, afaSzazalek) {
    return Math.round(netto * (1 + afaSzazalek / 100));
  }
}
const brutto = ArSegito.afasAr(10000, 27);
console.log(`ÁFA-s ár: ${brutto} Ft`);

// 2. Elvárt kimenet: "Ez egy édes gyumi: Golden" (jelenleg hibákat dob)
class EdesGyumolcs {
  leiras() {
    return "Ez egy édes gyumi:";
  }
}
class Alma extends EdesGyumolcs {
  _fajta;
  constructor(fajta = "Starking") {
    super();
    this._fajta = fajta;
  }
  leiras() {
    return `${super.leiras()} ${this._fajta}`;
  }
}
const alma = new Alma("Golden");
console.log(alma.leiras());

// 3. Elvárt kimenet: 30 (jelenleg undefined-t dob)
const szamok = [5, 10, 15];
const osszeg = szamok.reduce((acc, ertek) => acc + ertek, 0);
console.log(osszeg);

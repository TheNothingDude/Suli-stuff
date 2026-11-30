class Product {
  _ar;
  _nev;
  constructor(nev, ar) {
    if (nev == "" || ar || 0 || typeof ar != "number") {
      throw new Error("nem helyes adatok");
    }
    this._ar = ar;
    this._nev = nev;
  }
  get Ar() {
    return this._ar;
  }
}

class AkciosTermek extends Product {
  kedvezmenySzazalek;
  constructor(nev, ar, kedvezmenySzazalek) {
    super(nev, ar);
    if (kedvezmenySzazalek > 80 || kedvezmenySzazalek < 0) {
      throw new Error("too small or too big kedvezmeny");
    }
    this.kedvezmenySzazalek = kedvezmenySzazalek;
  }
  akciosAr() {
    return this._ar * (1.0 - this.kedvezmenySzazalek / 100);
  }
  leiras() {
    return `${this._nev}: eredeti ar: ${this.Ar}, akcios: ${this.akciosAr()}`;
  }
}

try {
  const akcios = new AkciosTermek("alma", 150, 20);
  console.log(akcios.leiras());
} catch (error) {
  console.log(`${error.message}`);
}

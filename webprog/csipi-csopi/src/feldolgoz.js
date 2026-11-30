const apiRendelesValasz = {
  ok: true,
  payload: {
    ugyfel: "Nagy Péter",
    penznem: "HUF",
    tetelek: [
      { nev: "Mechanikus billentyűzet", ar: 28000, db: 1 },
      { nev: "USB-C kábel", ar: 3500, db: 2 },
    ],
  },
};

class RendelesFeldolgozo {
  _ok;
  _ugyfel;
  _penznem;
  _tetelek;
  constructor({ ok, payload: { ugyfel, penznem, tetelek } }) {
    this._ok = ok;
    this._penznem = penznem;
    this._ugyfel = ugyfel;
    this._tetelek = tetelek;
  }

  vegosszeg() {
    return this._tetelek.reduce((acc, { ar, db }) => acc + ar * db, 0);
  }
  osszegzo() {
    return `${this._ugyfel}: ${this._penznem}, ${this._tetelek.map(({ nev, db }) => nev + " " + db + "db").join(", ")} vegosszeg ${this.vegosszeg()} Ft`;
  }
}

const rendelo = new RendelesFeldolgozo(apiRendelesValasz);
console.log(rendelo.vegosszeg());
console.log(rendelo.osszegzo());

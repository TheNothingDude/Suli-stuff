const mintaRendelesApi = {
  ok: true,
  raktarKod: "BP-01",
  tetelek: [
    { nev: "Egér", egysegAr: 8500, keszletDb: 12 },
    { nev: "Monitor", egysegAr: 64000, keszletDb: 4 },
    { nev: "Webkamera", egysegAr: 18000, keszletDb: 0 },
  ],
};

class RendelesKezelo {
  _ok;
  _raktarKod;
  _tetelek;
  constructor({ ok, raktarKod, tetelek }) {
    if (!ok || raktarKod == "" || tetelek.length == 0) {
      throw new Error("bad api");
    }
    this._ok = ok;
    this._raktarKod = raktarKod;
    this._tetelek = tetelek;
  }

  keszletenLevo() {
    return this._tetelek.filter(({ keszletDb }) => keszletDb > 0);
  }

  magasErteku() {
    return this._tetelek.filter(({ egysegAr }) => egysegAr > 15000);
  }

  format() {
    return this._tetelek.map(({ nev, egysegAr }) => `${nev} (${egysegAr})`);
  }

  keszletertek() {
    return this._tetelek.reduce(
      (acc, { egysegAr, keszletDb }) => acc + egysegAr * keszletDb,
      0,
    );
  }
}

try {
  const r = new RendelesKezelo(mintaRendelesApi);
  console.log(r.format());
  console.log(r.keszletenLevo());
  console.log(r.keszletertek());
  console.log(r.magasErteku());
} catch (error) {
  console.log(error.message);
}

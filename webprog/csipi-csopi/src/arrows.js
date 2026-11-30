const apiCsomagValasz = {
  ok: true,
  data: {
    futarszolgalat: "GyorsFutár",
    csomagok: [
      { azon: "CS-101", sulyKg: 2.5, ar: 4500, expressz: true },
      { azon: "CS-102", sulyKg: 8.0, ar: 7200, expressz: false },
      { azon: "CS-103", sulyKg: 1.2, ar: 3900, expressz: true },
    ],
  },
};

class CsomagKezelo {
  _csomagok;
  _futarszolg;
  _ok;
  constructor({ ok, data: { futarszolgalat, csomagok } }) {
    if (
      ok != true ||
      typeof futarszolgalat != "string" ||
      futarszolgalat.trim() === "" ||
      csomagok == null
    ) {
      throw new Error("not the right types");
    }
    this._ok = ok;
    this._futarszolg = futarszolgalat;
    this._csomagok = csomagok;
  }
  collectExpress = () => {
    return this._csomagok.filter(({ expressz }) => expressz);
  };
  getValue = (id) => {
    return this._csomagok.find(({ azon }) => azon === id).ar;
  };
  getSum = () => {
    return this._csomagok.reduce((acc, { ar }) => acc + ar, 0);
  };

  getData() {
    return `${this.collectExpress()}, ${this.getSum()}, ${this.getValue("CS-102")}`;
  }
}

const cs = new CsomagKezelo(apiCsomagValasz);
console.log(cs.getValue("CS-101"));
console.log(cs.collectExpress());
console.log(cs.getData());

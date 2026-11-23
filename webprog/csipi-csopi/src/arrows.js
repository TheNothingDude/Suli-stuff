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
  constructor({ ok, data: { futarszolgalat, csomagok } }) {
    if (
      ok != true ||
      typeof futarszolgalat != "string" ||
      futarszolgalat.trim() === "" ||
      csomagok == null
    ) {
      throw new Error("not the right types");
    }
  }
  collectExpress = () => {
    csomagok.filter(({ expressz }) => expressz);
  };
}

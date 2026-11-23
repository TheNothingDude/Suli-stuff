const apiValasz = {
  status: 200,
  data: {
    sportolo: "Kovács Anna",
    tavKm: 12.5,
    idoPerc: 65,
    helyszin: { varos: "Budapest" },
  },
};

const {
  data: { sportolo },
} = apiValasz;

function atlagTempo({
  data: {
    sportolo,
    tavKm,
    idoPerc,
    helyszin: { varos = "Unknown" },
  },
}) {
  return `${sportolo} (${varos}): ${(tavKm / idoPerc).toFixed(2)} perc/km`;
}

console.log(atlagTempo(apiValasz));

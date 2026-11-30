class KlubtagUdvozlo {
  #becenev;
  #kor;
  #udvozloDoboz;
  #nevSpan;
  #korSpan;
  constructor(gombId) {
    this.#udvozloDoboz = document.getElementById("udvozloDoboz");
    this.#nevSpan = document.getElementById("nevSpan");
    this.#korSpan = document.getElementById("korSpan");
    let button = document.getElementById(gombId);
    button.addEventListener("click", this.doStuff);
  }

  doStuff = () => {
    if (
      document.getElementById("becenev").value == "" ||
      document.getElementById("kor").innerText > 0 ||
      document.getElementById("kor").innerText < 121
    ) {
      console.log("rossz bemenet");
      return;
    }
    this.#becenev = document.getElementById("becenev").value;
    this.#kor = document.getElementById("kor").value;
    this.#udvozloDoboz.style.display = "block";
    this.#nevSpan.innerText = this.#becenev;
    this.#korSpan.innerText = this.#kor;
  };
}

const klub = new KlubtagUdvozlo("belepesGomb");

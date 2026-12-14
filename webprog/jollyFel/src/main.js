const allando = document.getElementById("allando");
const allandoBut = document.getElementById("allandoBut");
const munka = document.getElementById("munka");
const munkaBut = document.getElementById("munkaBut");

allandoBut.addEventListener("click", () => {
  localStorage.setItem("base", allando.value);
});
munkaBut.addEventListener("click", () => {
  sessionStorage.setItem("base", munka.value);
});

document.addEventListener("DOMContentLoaded", () => {
  const savedLocal = localStorage.getItem("base");
  const savedSession = sessionStorage.getItem("base");

  if (savedLocal !== null) {
    allando.value = savedLocal;
  }

  if (savedSession !== null) {
    munka.value = savedSession;
  }
});

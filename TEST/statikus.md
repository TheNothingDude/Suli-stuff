<table>
    <tr>
        <th>szempont</th>
        <th>Statikus</th>
        <th>Dinamikus</th>
    </tr>
    <tr>
        <th>Kod futtatasa</th>
        <td>Nem futtatjuk a kodot</td>
        <td>igen futtattjuk a kodod</td>
    </tr>
    <tr>
        <th>Mit vizsgal</th>
        <td>dokumentumokat, tervet, folyamatot</td>
        <td>Mukodesi kozbeni viselkedest, kimenetet</td>
    </tr>
    <tr>
        <th>Eszkozok</th>
        <td>Code review, specifikacio-atvizsgalas</td>
        <td>PHPUnit,Playwright/Selenium</td>
    </tr>
    <tr>
        <th>Tipikus hibak</th>
        <td>Ellentmodno kovetelmeny, rossz valtozonev, holt kod, eliras</td>
        <td>rossz szamitas, 500-as hiba, adatbazis-hiba, UI-elcsuszas</td>
    </tr>
</table>

# Miket vizsgalunk a statikus tesztelesnel
- dokumentumok, specifikacio
- forraskod - statikus kodelemzes
- kodvizsgalat - review
# ISTQB felulvizsgalati tipusok
- informacio felulvizsgalati
- atvizsgalat => megbeszeles 
- technikai felulvizsgalat => szekertok
- inspekcio => definial szempontok
  

# Dinamikus teszteles
- ### Tesztszintjei
  1. Unit
  2. Integralt
  3. redszerteszt
  4. atveteli teszt
  5. atveteli teszt
  6. teszt tipusa
  7. funkcionalis
  8. nem-functionalis
- ### Teszt tipusai:
  1. funkcionalis
  2. nem functionalis
  3. fekete doboz
  4. feherdoboz
  5. valtozashoz tartozo
     - ellenorzo
     - regresszios  

<table>
    <tr>
        <th>Szempont</th>
        <th>funkcionalis teszt</th>
        <th>Nem-funkcinalis</th>
    </tr>
    <tr>
        <td>Alapkerdes</td>
        <td>Mit csinal a rendszer</td>
        <td>Hogyan / milyen jol csinalja</td>
    </tr>
    <tr>
        <td>Mihez viszonyit?</td>
        <td>Kovetkezmenyhez, uzleti logikahoz, specifikaciohoz</td>
        <td>Minosegi elvarasokhoz, SLA-hoz, szabvanyokhoz, felhasnalo elmenyhez</td>
    </tr>
    <tr>
        <td>Pelda hiba</td>
        <td>rossz koedvezmenyt szamol ki a kupon</td>
        <td> 100 felhasznalonal mar 8s a betoltes vagy rossz a kontraszt</td>
    </tr>
    <tr>
        <td>Kategoria</td>
        <td>teszttipus</td>
        <td>teszttipus</td>
    </tr>
</table>
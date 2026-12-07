10.1.1
ADD = man untagger de to øverste integers på stakken, plusser dem sammen, og tagger resultatet.
Derefter decrementer man stack pointeren med 1, så den peger på resultatet og ikke ADD-instruktionen.
CSTI = stack pointer inkrementeres, så konstanten kan blive pushet til toppen af stacken. 
NIL = stack pointer inkrementeres, NILVALUE sættes på toppen af stacken.
	Forskellen på CSTI0 og NILVALUE er, at 0 er en numerisk værdi, men NIL repræsenterer fraværet
	af en værdi.
IFZERO = først tjekker vi om det øverste på stacken er en int, hvis det er tilfældet 	 tjekker vi efterfølgende om det er nul. Hvis det er nul går man til den næste 	 instruktion på program counteren. Hvis det ikke er nul springer man den over.
CONS =	Vi allokerer noget plads. Bagefter sætter man første instruktion til at være
	den næst-øverste i stacken. Så sætter man næste instruktion til at være
	den øverste i stacken. vi sætter p øverst på stacken og decrementer stack 	pointeren.
CAR = Først tjekker vi om listen er tom. Hvis ikke, returneres det første element. Hvis
      ja, printes en fejlbesked.
SETCAR = vi henter den næst-øverste værdi i stacken, og sætter en pointer til toppen. 	 herefter indsættes værdien i p.

Opgave 10.1.ii
Length: først laver vi et right-shift på 2 på header, hvilket fjerner de
        to color bits (gg). Herefter isolerer vi alle n'erne ved at lave
        en bitwise and med 0x003FFFFFFFFFFFFF.

Color:  Denne laver en bitwise and operation med 3 (11 i binær). Det vil
        sige at alle t og alle n bits bliver 0 mens de sidste to bits (gg) 
        er uforandrede.

Paint:  Denne laver først en bitwise and operation med 0xFFFFFFFFFFFFFFFC.
        Det sidste C sørger for at de sidste 2 bits i headeren bliver 0.
        Det fjerner altså den eksisterende farve. Herefter indsættes den 
        nye farve med er bitwise or operation.


Opgave 10.1.iii
Collect() funktionen vil blive kaldt i en situation, hvor man forsøger at 
allokere noget memory, men fejler, da der ikke er nok ledig.


Opgave 10.2
vi har implementeret en mark() og en markPhase(), som kan findes på linje 506-541 i filen microvm.c.
Vi har desværre ikke færdiggjort sweepfasen, men det vi har er p linje 543-560. 




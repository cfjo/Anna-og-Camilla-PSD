Opgave 4.5
Vi tilføjede tokens og regler for "&&" ig "||" i FunPar.fsy og FunLex.fsi. Vi har sat kommentarer, alle de steder, hvor vi har ændret noget.

Opgave 5.7
TypedFun.fs: Vi tilføjede TypL til typ (l 40), og gjorde så typetjekkeren kan håndtere lister (l.135 - 146)

Opgave 6.1
Resultatet af det tredje program er som forventet: den indre x er ikke en del af closuren for add.

Det sidste program returnerer en funktion, der er en closure. Det er fordi at den indre funktion tager to argumenter, og vi kalder add med ét.

Opgave 6.2
Inde i Absyn.fs tilføjede vi "fun" til typen. Inde i higherFun.fs i value typen (ca. linje 33) tilføjede vi en "Clos". I eval funktionen (ca. linje 70-71), tilføjede vi et match case på "fun" som returner en "Clos".

Opgvae 6.3
I funLex.fsl tilføjede vi ketword "fun" (ca. linje 33), og vi gjorde så den kunne parse en pil "->" (ca. linje 59).
inde i funPar.fsy tilføjede vi token "LAMDA" (ca. linje 19) og en "FUN" token (ca. linje 14). Vi tilføjede en produktionsregel for pilen (ca. linje 54). og en regel for selve lambdaen (ca. linje 62).


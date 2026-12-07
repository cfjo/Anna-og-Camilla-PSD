Opgave 6.4
Vores træ er i mappen som billede. Vi kunne ikke regne ud hvordan man lukkede det.

Det andet træ har vi ikke.

Opgave 6.5
let f x = 1 in f f end 
evaluerer til "int"

inferType (fromString "let f g = g g in f end");;
evaluerer til type error; circularity
fordi man erklærer to funktioner, hvor den ene (g) så tager sig selv som argument

let f x =
let g y = y
in g false end
in f 42 end
evaluerer til "bool"

let f x =
let g y = if true then y else x
in g false end
in f true end
evaluerer til "bool"

let f x =
let g y = if true then y else x
in g false end
in f true end
evaluerer til "bool"


Opgave 6.5 (2)
let f x =
let g y = if true then y else x
in g false end
in f end
evaluerer til "(bool -> bool)"

let f x = 
if x = 67 then 1 else 2
in f end 
evaluerer til "(int -> int)"


let f x = 
let g y =
	if x = 67 then 1 else
	if y = 67 then 1 else 3
in g end
in f end 
evaluerer til "(int -> (int -> int))"


let f x = 
let g y = x
in g end
in f end 
evaluerer til "('h -> ('g -> 'h))"

let f x = 
let g y = y
in g end
in f end 
evaluerer til "('g -> ('h -> 'h))"

idk : (’a -> ’b) -> (’b -> ’c) -> (’a -> ’c)

let f x = 
	let g y = g y 
	in g 1 end 
in f end
evaluerer til "('j -> 'k)"

let f x = f x in f 1 end
evaluerer til " 'f "


Opgave 7.1

  Prog
    [Fundec 																 <----Declaration
       (None, "main", [(TypI, "n")],
        Block																 <----- Statement
          [Stmt																 <------Statement
             (While 														 <------Statement
                (Prim2 (">", Access (AccVar "n"), CstI 0), 					 <------Expression
                 Block 														 <------Statement
                   [Stmt (Expr (Prim1 ("printi", Access (AccVar "n")))); 	 <------Statement
                    Stmt 													 <------Statement
                      (Expr  												 <------Statement
                         (Assign 											 <------Expression
                            (AccVar "n", 									 <------Access
                             Prim2 ("-", Access (AccVar "n"), CstI 1))))])); <------Expression
           Stmt (Expr (Prim1 ("println", CstI 10)))])] 						 <------Statement

Opgave 7.2
arrsum: findes i filen opg721 i CEx mappen.
squares: findes i filen opg722 i CEx mappen.
histogram: findes i files opg723 i CEx mappen.

Opgave 7.3
I stedet for a tilføje en for loop i Absyn, valgte vi definere et for loop ved af en en Block med en while inde i, som beskrevet i bogen.
Vi tilføjede til linje 103 og 110 i filen CPar.fsy. Vi tilgøjede en "FOR" token på linje 17 i sammen fil. Inde i CLex.fsl tilføjede vi keywordet "for" på linje 31, samt et semikolon tegn på linje 76.  

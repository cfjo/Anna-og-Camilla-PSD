3.6 
Vores besvarelse kan findes helt i bunden af Expr.fs

3.7
På linje 22-24 i ExprLex.fsl har vi tilføjet nøgleordene if, then og else
Vi har også udvidet expr typen i Absyn.
Linje 14 og 38 i ExprPar.fsy: vi har tilføjet tokens if, then og else og tilføjet dem
som en regel

4.2
De 4 funktioner, i rækkefølge:

let sum n = if n=0 then n else n + sum (n-1) in sum 1000 end

let power n = if (n = 0) then 1 else (3 * power (n-1)) in power 8 end

let power11 n =
     if (n = 0) then 1 else (3 * power11 (n-1)) in
        let sum n = 
            if n = 0 then 1 else power11 n + sum(n-1) in sum 11 
        end
end

let powerful m =
    let power n = if (n = 0) then 1 else (n * power (n-1)) in power 8 end
in
    let sum k =
        if k = 0 then 0 else powerful k + sum (k-1) in sum 10 end
end

4.3/4.4
Vi redigerede typen i Absyn.fs, til at have en liste af argumenter, i stedet for bare et.
Vi tilføjede reglerne Args og ParamList til FunPar.fsy og tilføjede dem som typer i toppen
Det gjorde vi, således at vores LetFun kunne tage en liste af argumenter.

I Fun.fs linje 58-73, ændrede vi eval-funktionen, så den kunne evaluere flere argumenter.

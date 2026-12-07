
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

let rec sum n =
    match n with
    | 0 -> n
    | n -> n + sum n-1

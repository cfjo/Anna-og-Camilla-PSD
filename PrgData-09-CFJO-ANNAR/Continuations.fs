let rec lenc xs c =
    match xs with
    | [] -> c 0
    | x::xs -> lenc xs (fun r -> c (r + 1))

lenc [2; 5; 7] id
lenc [2; 5; 7] (printf "The answer is ’% d’ \n")
lenc [2;5;7] (fun v -> 2*v)


let rec leni xs acc = 
    match xs with
    | [] -> acc + 0
    | x::xs -> leni xs (acc + 1)
leni [2; 5; 7] 0


let rec revc xs c = 
    match xs with
    |[] -> c []
    | x::xs  -> revc xs (fun r -> c (r @ [x]))
revc [2;5;7] id
revc [2;5;7] (fun v -> v @ v)

let rec revi xs acc = 
    match xs with
    | [] -> acc @ []
    | x::xs -> revi xs ([x] @ acc)
revi [2;5;7] []

let rec prodc xs k =
    match xs with
    | 0 :: xr -> 0
    | [] -> k 1
    | x::xr -> prodc xr (fun r -> k(x * r))
prodc [1;0;2;3] id
prodc [2; 5; 7] (printf "The answer is ’% d’ \n")
prodc [2;5;7] (fun v -> 2*v)

let rec prodi xs acc =
    match xs with
    | [] -> acc * 1
    | 0::xr -> 0
    | x::xr -> prodi xr acc * x

prodi [1;2;0;4] 1
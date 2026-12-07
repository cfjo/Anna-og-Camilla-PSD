(* Fun/Absyn.fs * Abstract syntax for micro-ML, a functional language *)

module Absyn

type expr = 
  | CstI of int
  | CstB of bool
  | Var of string
  | Let of string * expr * expr
  | Prim of string * expr * expr
  | If of expr * expr * expr (*<----- her har vi tilføjet IF af formatet IF expr THEN expr ELSE expr*)
  | Letfun of string * string list * expr * expr  (*<----- her har vi ændret string til string list*)  (* (f, x, fBody, letBody) *) 
  | Call of expr * expr list (*<--- vi ændrede den her fra expr til expr list*)
-- lake build && lake env lean --run Day01.lean
import AoC
open AoC

def Day := "Day01"

def take : Nat → List α → List α
  | 0, _ => []
  | _, [] => []
  | n + 1, x :: xs => x :: take n xs

def countElements (list: List Nat) : List (Nat × Nat) :=
  list.mergeSort (· > ·)
    |> List.map (·, 1)
    |> worker
where worker (list: List (Nat × Nat)) : List (Nat × Nat) :=
  match list with
  | [] => []
  | x::[] => [x]
  | (firstElm,firstCount)::(secondElm,secondCount)::xs =>
          if firstElm == secondElm then (worker ((firstElm,(firstCount+secondCount))::xs))
          else (firstElm,firstCount) :: (worker ((secondElm,secondCount)::xs))

def solvePart1 (filename:String) : IO Nat := do
  (← AoC.readLines Day filename)
        |> Array.toList
        |> List.map (·.toNat!)
        |> countElements
        |> fun list => list.mergeSort (·.snd > ·.snd)
        |> take 3
        |> List.map (·.fst)
        |> List.prod
        |> pure


def solvePart2 (filename:String) : IO Nat := do
  (← AoC.readLines Day filename)
        |> Array.toList
        |> List.map (·.toNat!)
        |> countElements
        |> fun list => list.mergeSort (·.snd < ·.snd)
        |> take 3
        |> List.map (·.fst)
        |> List.prod
        |> pure


def main : IO Unit := do
  AoC.solve solvePart1 "Day01-Part1" "Sample.txt" 186276
  AoC.solve solvePart1 "Day01-Part1" "Puzzle.txt" 26547168
  AoC.solve solvePart2 "Day01-Part2" "Sample.txt" 193050
  AoC.solve solvePart2 "Day01-Part2" "Puzzle.txt" 44242704
